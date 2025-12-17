using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ADBConnect.Models;

namespace ADBConnect.Services
{
    public class ADBService
    {
        private readonly string _adbPath;
        private readonly LogService _logService;
        private string? _connectedDeviceId;

        public ADBService(string adbPath, LogService logService)
        {
            _adbPath = adbPath;
            _logService = logService;
        }

        public bool IsConnected => !string.IsNullOrEmpty(_connectedDeviceId);

        // התחברות למכשיר
        public async Task<(bool success, string message)> ConnectToDevice(string ipAddress, int port = 5555)
        {
            try
            {
                _logService.Info($"מנסה להתחבר למכשיר: {ipAddress}:{port}");
                
                var result = await ExecuteADBCommand($"connect {ipAddress}:{port}");
                
                if (result.Contains("connected") || result.Contains("already connected"))
                {
                    _connectedDeviceId = $"{ipAddress}:{port}";
                    _logService.Info($"התחברות הצליחה: {_connectedDeviceId}");
                    return (true, "התחברות הצליחה!");
                }
                else if (result.Contains("unable to connect") || result.Contains("cannot connect"))
                {
                    _logService.Error($"כישלון בהתחברות: {result}");
                    return (false, "לא הצלחתי להתחבר. בדוק:\n• האם המכשיר מחובר לרשת?\n• האם USB Debugging מופעל?\n• האם ה-IP נכון?");
                }
                else
                {
                    _logService.Warn($"תשובה לא צפויה: {result}");
                    return (false, $"תשובה לא צפויה: {result}");
                }
            }
            catch (Exception ex)
            {
                _logService.Error($"שגיאה בהתחברות: {ex.Message}");
                return (false, $"שגיאה: {ex.Message}");
            }
        }

        // ניתוק מהמכשיר
        public async Task<bool> DisconnectFromDevice()
        {
            try
            {
                if (string.IsNullOrEmpty(_connectedDeviceId))
                    return true;

                _logService.Info($"מנתק מהמכשיר: {_connectedDeviceId}");
                await ExecuteADBCommand($"disconnect {_connectedDeviceId}");
                _connectedDeviceId = null;
                return true;
            }
            catch (Exception ex)
            {
                _logService.Error($"שגיאה בניתוק: {ex.Message}");
                return false;
            }
        }

        // קבלת רשימת אפליקציות מותקנות
        public async Task<List<AndroidApp>> GetInstalledApps(bool includeSystemApps = false)
        {
            try
            {
                _logService.Info("מושך רשימת אפליקציות...");
                
                var apps = new List<AndroidApp>();
                var packagesOutput = await ExecuteADBCommand(includeSystemApps 
                    ? "shell pm list packages" 
                    : "shell pm list packages -3");

                var packages = packagesOutput
                    .Split('\n')
                    .Where(line => line.StartsWith("package:"))
                    .Select(line => line.Replace("package:", "").Trim())
                    .Where(p => !string.IsNullOrEmpty(p))
                    .ToList();

                _logService.Info($"נמצאו {packages.Count} אפליקציות");

                // קבלת פרטים לכל אפליקציה
                foreach (var packageName in packages)
                {
                    try
                    {
                        var app = await GetAppDetails(packageName);
                        if (app != null)
                        {
                            apps.Add(app);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logService.Warn($"לא הצלחתי לקבל פרטים על {packageName}: {ex.Message}");
                    }
                }

                return apps.OrderBy(a => a.Label).ToList();
            }
            catch (Exception ex)
            {
                _logService.Error($"שגיאה בקבלת רשימת אפליקציות: {ex.Message}");
                throw;
            }
        }

        // קבלת פרטי אפליקציה ספציפית
        public async Task<AndroidApp?> GetAppDetails(string packageName)
        {
            try
            {
                var dumpsysOutput = await ExecuteADBCommand($"shell dumpsys package {packageName}");
                
                var app = new AndroidApp
                {
                    PackageName = packageName,
                    Label = GetFriendlyName(packageName) // שם ידידותי כברירת מחדל
                };

                // ניסיון לקבל את שם האפליקציה האמיתי
                try
                {
                    var labelOutput = await ExecuteADBCommand($"shell pm dump {packageName} | grep -m1 \"labelRes\"");
                    if (!string.IsNullOrEmpty(labelOutput))
                    {
                        var labelResMatch = Regex.Match(labelOutput, @"labelRes=0x([0-9a-fA-F]+)");
                        if (labelResMatch.Success)
                        {
                            var resId = labelResMatch.Groups[1].Value;
                            var labelCmd = await ExecuteADBCommand($"shell dumpsys package {packageName} | grep -A1 applicationInfo");
                            if (!string.IsNullOrEmpty(labelCmd))
                            {
                                app.Label = GetFriendlyName(packageName);
                            }
                        }
                    }
                }
                catch
                {
                    // אם נכשל, נשאר עם השם הידידותי
                }

                // קבלת גרסה
                var versionMatch = Regex.Match(dumpsysOutput, @"versionName=(.+?)(\s|$)");
                if (versionMatch.Success)
                    app.Version = versionMatch.Groups[1].Value.Trim();

                var versionCodeMatch = Regex.Match(dumpsysOutput, @"versionCode=(\d+)");
                if (versionCodeMatch.Success)
                    app.VersionCode = versionCodeMatch.Groups[1].Value;

                // קבלת נתיב APK
                var pathMatch = Regex.Match(dumpsysOutput, @"codePath=(.+?)(\s|$)");
                if (pathMatch.Success)
                    app.ApkPath = pathMatch.Groups[1].Value.Trim();

                // בדיקה אם זו אפליקציית מערכת
                app.IsSystemApp = app.ApkPath.Contains("/system/") || app.ApkPath.Contains("/vendor/");

                // קבלת גודל הקובץ
                if (!string.IsNullOrEmpty(app.ApkPath))
                {
                    try
                    {
                        var sizeOutput = await ExecuteADBCommand($"shell stat -c %s \"{app.ApkPath}\"");
                        if (long.TryParse(sizeOutput.Trim(), out long size))
                        {
                            app.SizeInBytes = size;
                        }
                    }
                    catch { }
                }

                return app;
            }
            catch (Exception ex)
            {
                _logService.Warn($"שגיאה בקבלת פרטי אפליקציה {packageName}: {ex.Message}");
                return null;
            }
        }

        // התקנת אפליקציה
        public async Task<(bool success, string message)> InstallApp(string apkPath, bool allowDowngrade = false, bool grantPermissions = true)
        {
            try
            {
                if (!File.Exists(apkPath))
                {
                    return (false, "קובץ APK לא נמצא");
                }

                _logService.Info($"מתקין אפליקציה: {Path.GetFileName(apkPath)}");

                var flags = "-r"; // Replace existing
                if (allowDowngrade) flags += " -d";
                if (grantPermissions) flags += " -g";

                var result = await ExecuteADBCommand($"install {flags} \"{apkPath}\"", timeout: 120000);

                if (result.Contains("Success"))
                {
                    _logService.Info($"התקנה הצליחה: {Path.GetFileName(apkPath)}");
                    return (true, "האפליקציה הותקנה בהצלחה!");
                }
                else if (result.Contains("INSTALL_FAILED"))
                {
                    var errorMsg = ParseInstallError(result);
                    _logService.Error($"התקנה נכשלה: {errorMsg}");
                    return (false, errorMsg);
                }
                else
                {
                    _logService.Error($"התקנה נכשלה: {result}");
                    return (false, $"התקנה נכשלה: {result}");
                }
            }
            catch (Exception ex)
            {
                _logService.Error($"שגיאה בהתקנה: {ex.Message}");
                return (false, $"שגיאה: {ex.Message}");
            }
        }

        // הסרת אפליקציה
        public async Task<(bool success, string message)> UninstallApp(string packageName, bool keepData = false)
        {
            try
            {
                _logService.Info($"מסיר אפליקציה: {packageName}");

                var flags = keepData ? "-k" : "";
                var result = await ExecuteADBCommand($"uninstall {flags} {packageName}");

                if (result.Contains("Success"))
                {
                    _logService.Info($"הסרה הצליחה: {packageName}");
                    return (true, "האפליקציה הוסרה בהצלחה!");
                }
                else
                {
                    _logService.Error($"הסרה נכשלה: {result}");
                    return (false, $"הסרה נכשלה: {result}");
                }
            }
            catch (Exception ex)
            {
                _logService.Error($"שגיאה בהסרה: {ex.Message}");
                return (false, $"שגיאה: {ex.Message}");
            }
        }

        // הסרת מספר אפליקציות
        public async Task<Dictionary<string, (bool success, string message)>> UninstallMultipleApps(
            List<string> packageNames, 
            bool keepData = false,
            IProgress<(int current, int total, string packageName)>? progress = null)
        {
            var results = new Dictionary<string, (bool success, string message)>();
            
            for (int i = 0; i < packageNames.Count; i++)
            {
                var packageName = packageNames[i];
                progress?.Report((i + 1, packageNames.Count, packageName));
                
                var result = await UninstallApp(packageName, keepData);
                results[packageName] = result;
                
                await Task.Delay(500); // המתנה קצרה בין הסרות
            }

            return results;
        }

        // קבלת מידע על המכשיר
        public async Task<DeviceInfo> GetDeviceInfo()
        {
            try
            {
                _logService.Info("מושך מידע על המכשיר...");

                var deviceInfo = new DeviceInfo
                {
                    DeviceId = _connectedDeviceId ?? ""
                };

                // קבלת דגם
                deviceInfo.Model = (await ExecuteADBCommand("shell getprop ro.product.model")).Trim();
                deviceInfo.Manufacturer = (await ExecuteADBCommand("shell getprop ro.product.manufacturer")).Trim();
                
                // גרסת אנדרואיד
                deviceInfo.AndroidVersion = (await ExecuteADBCommand("shell getprop ro.build.version.release")).Trim();
                deviceInfo.ApiLevel = (await ExecuteADBCommand("shell getprop ro.build.version.sdk")).Trim();

                // סוללה
                var batteryOutput = await ExecuteADBCommand("shell dumpsys battery");
                var batteryMatch = Regex.Match(batteryOutput, @"level:\s*(\d+)");
                if (batteryMatch.Success)
                    deviceInfo.BatteryLevel = int.Parse(batteryMatch.Groups[1].Value);
                
                deviceInfo.IsCharging = batteryOutput.Contains("status: 2") || batteryOutput.Contains("AC powered: true");

                // אחסון
                var storageOutput = await ExecuteADBCommand("shell df /data");
                var storageMatch = Regex.Match(storageOutput, @"(\d+)\s+(\d+)\s+(\d+)");
                if (storageMatch.Success)
                {
                    deviceInfo.TotalStorage = long.Parse(storageMatch.Groups[1].Value) * 1024;
                    deviceInfo.FreeStorage = long.Parse(storageMatch.Groups[3].Value) * 1024;
                }

                // זיכרון RAM
                var memOutput = await ExecuteADBCommand("shell cat /proc/meminfo");
                var totalMemMatch = Regex.Match(memOutput, @"MemTotal:\s*(\d+)");
                var freeMemMatch = Regex.Match(memOutput, @"MemAvailable:\s*(\d+)");
                if (totalMemMatch.Success)
                    deviceInfo.TotalRam = long.Parse(totalMemMatch.Groups[1].Value) * 1024;
                if (freeMemMatch.Success)
                    deviceInfo.FreeRam = long.Parse(freeMemMatch.Groups[1].Value) * 1024;

                // IP Address
                deviceInfo.IpAddress = _connectedDeviceId?.Split(':')[0] ?? "";

                // רזולוציה
                var wmOutput = await ExecuteADBCommand("shell wm size");
                var wmMatch = Regex.Match(wmOutput, @"Physical size:\s*(\d+x\d+)");
                if (wmMatch.Success)
                    deviceInfo.Resolution = wmMatch.Groups[1].Value;

                // CPU
                deviceInfo.CpuArchitecture = (await ExecuteADBCommand("shell getprop ro.product.cpu.abi")).Trim();

                return deviceInfo;
            }
            catch (Exception ex)
            {
                _logService.Error($"שגיאה בקבלת מידע על המכשיר: {ex.Message}");
                throw;
            }
        }

        // הרצת פקודת ADB
        private async Task<string> ExecuteADBCommand(string arguments, int timeout = 30000)
        {
            return await Task.Run(() =>
            {
                try
                {
                    // אם יש מכשיר מחובר וזו לא פקודת connect/disconnect, הוסף -s <device>
                    var finalArguments = arguments;
                    if (!string.IsNullOrEmpty(_connectedDeviceId) && 
                        !arguments.StartsWith("connect") && 
                        !arguments.StartsWith("disconnect"))
                    {
                        finalArguments = $"-s {_connectedDeviceId} {arguments}";
                    }

                    var startInfo = new ProcessStartInfo
                    {
                        FileName = _adbPath,
                        Arguments = finalArguments,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true,
                        StandardOutputEncoding = System.Text.Encoding.UTF8
                    };

                    using var process = new Process { StartInfo = startInfo };
                    process.Start();

                    var output = process.StandardOutput.ReadToEnd();
                    var error = process.StandardError.ReadToEnd();

                    if (!process.WaitForExit(timeout))
                    {
                        process.Kill();
                        throw new TimeoutException($"פקודת ADB חרגה מזמן המתנה: {finalArguments}");
                    }

                    return string.IsNullOrEmpty(error) ? output : error;
                }
                catch (Exception ex)
                {
                    throw new Exception($"שגיאה בהרצת ADB: {ex.Message}");
                }
            });
        }

        // פענוח שגיאות התקנה
        private string ParseInstallError(string error)
        {
            if (error.Contains("INSTALL_FAILED_ALREADY_EXISTS"))
                return "האפליקציה כבר מותקנת. נסה להסיר אותה קודם.";
            
            if (error.Contains("INSTALL_FAILED_INSUFFICIENT_STORAGE"))
                return "אין מספיק מקום באחסון המכשיר.";
            
            if (error.Contains("INSTALL_FAILED_OLDER_SDK"))
                return "האפליקציה דורשת גרסת אנדרואיד חדשה יותר.";
            
            if (error.Contains("INSTALL_FAILED_INVALID_APK"))
                return "קובץ APK לא תקין או פגום.";
            
            if (error.Contains("INSTALL_FAILED_VERSION_DOWNGRADE"))
                return "לא ניתן להתקין גרסה ישנה יותר (אלא אם תאפשר Downgrade).";

            return $"שגיאת התקנה: {error}";
        }

        // בדיקה אם ADB זמין
        public bool IsADBAvailable()
        {
            try
            {
                return File.Exists(_adbPath);
            }
            catch
            {
                return false;
            }
        }

        // המרת package name לשם ידידותי
        private string GetFriendlyName(string packageName)
        {
            if (string.IsNullOrEmpty(packageName))
                return packageName;

            // חילוץ החלק האחרון של ה-package
            var parts = packageName.Split('.');
            if (parts.Length > 0)
            {
                var lastPart = parts[parts.Length - 1];
                // הפיכת האות הראשונה לגדולה
                if (!string.IsNullOrEmpty(lastPart))
                {
                    return char.ToUpper(lastPart[0]) + lastPart.Substring(1);
                }
            }
            
            return packageName;
        }
    }
}

