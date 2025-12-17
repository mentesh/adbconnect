using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using ADBConnect.Helpers;
using ADBConnect.Models;
using ADBConnect.Services;

namespace ADBConnect.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ADBService _adbService;
        private readonly ConfigService _configService;
        private readonly NotificationService _notificationService;
        private readonly LogService _logService;

        private string _deviceIp = "";
        private bool _isConnected;
        private bool _isBusy;
        private string _statusMessage = "מוכן";
        private int _progressPercentage;
        private DeviceInfo? _currentDevice;
        private string _searchText = "";
        private bool _showSystemApps;

        public MainViewModel()
        {
            // Initialize services
            _logService = new LogService();
            _configService = new ConfigService();
            _notificationService = new NotificationService();
            
            var settings = _configService.LoadSettings();
            _adbService = new ADBService(settings.AdbPath, _logService);

            // Initialize collections
            InstalledApps = new ObservableCollection<AndroidApp>();
            FilteredApps = new ObservableCollection<AndroidApp>();
            RecentConnections = new ObservableCollection<ConnectionProfile>(settings.RecentConnections);

            // Initialize commands
            ConnectCommand = new RelayCommand(async () => await ConnectAsync(), () => !IsBusy && !string.IsNullOrEmpty(DeviceIp));
            DisconnectCommand = new RelayCommand(async () => await DisconnectAsync(), () => IsConnected && !IsBusy);
            RefreshAppsCommand = new RelayCommand(async () => await RefreshAppsAsync(), () => IsConnected && !IsBusy);
            InstallAppCommand = new RelayCommand(async () => await InstallAppAsync(), () => IsConnected && !IsBusy);
            InstallMultipleCommand = new RelayCommand(async () => await InstallMultipleAppsAsync(), () => IsConnected && !IsBusy);
            UninstallSelectedCommand = new RelayCommand(async () => await UninstallSelectedAsync(), () => IsConnected && !IsBusy && SelectedApps.Any());
            SelectAllCommand = new RelayCommand(() => SelectAll());
            DeselectAllCommand = new RelayCommand(() => DeselectAll());
            RefreshDeviceInfoCommand = new RelayCommand(async () => await RefreshDeviceInfoAsync(), () => IsConnected && !IsBusy);

            // Check if ADB is available
            if (!_adbService.IsADBAvailable())
            {
                StatusMessage = "⚠️ ADB לא נמצא! הנח קבצי ADB בתיקיית Assets/adb/";
                _notificationService.ShowError("ADB לא נמצא", "וודא שקבצי ADB נמצאים בתיקיית Assets/adb/");
            }
        }

        #region Properties

        public string DeviceIp
        {
            get => _deviceIp;
            set
            {
                if (SetProperty(ref _deviceIp, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public bool IsConnected
        {
            get => _isConnected;
            set
            {
                if (SetProperty(ref _isConnected, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                    OnPropertyChanged(nameof(ConnectionStatusText));
                }
            }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public int ProgressPercentage
        {
            get => _progressPercentage;
            set => SetProperty(ref _progressPercentage, value);
        }

        public DeviceInfo? CurrentDevice
        {
            get => _currentDevice;
            set => SetProperty(ref _currentDevice, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterApps();
                }
            }
        }

        public bool ShowSystemApps
        {
            get => _showSystemApps;
            set
            {
                if (SetProperty(ref _showSystemApps, value))
                {
                    FilterApps();
                }
            }
        }

        public string ConnectionStatusText => IsConnected ? "● מחובר" : "○ מנותק";

        public ObservableCollection<AndroidApp> InstalledApps { get; }
        public ObservableCollection<AndroidApp> FilteredApps { get; }
        public ObservableCollection<ConnectionProfile> RecentConnections { get; }

        public IEnumerable<AndroidApp> SelectedApps => InstalledApps.Where(a => a.IsSelected);

        public NotificationService NotificationService => _notificationService;

        #endregion

        #region Commands

        public ICommand ConnectCommand { get; }
        public ICommand DisconnectCommand { get; }
        public ICommand RefreshAppsCommand { get; }
        public ICommand InstallAppCommand { get; }
        public ICommand InstallMultipleCommand { get; }
        public ICommand UninstallSelectedCommand { get; }
        public ICommand SelectAllCommand { get; }
        public ICommand DeselectAllCommand { get; }
        public ICommand RefreshDeviceInfoCommand { get; }

        #endregion

        #region Methods

        private async Task ConnectAsync()
        {
            if (!ValidationHelper.IsValidIpAddress(DeviceIp))
            {
                _notificationService.ShowError("כתובת IP לא תקינה");
                return;
            }

            IsBusy = true;
            StatusMessage = "מתחבר...";

            try
            {
                var (success, message) = await _adbService.ConnectToDevice(DeviceIp);

                if (success)
                {
                    IsConnected = true;
                    StatusMessage = "מחובר בהצלחה!";
                    _notificationService.ShowSuccess(message);

                    // Save to recent connections
                    _configService.AddRecentConnection(new ConnectionProfile
                    {
                        Name = DeviceIp,
                        IpAddress = DeviceIp
                    });

                    // Load device info and apps
                    await RefreshDeviceInfoAsync();
                    await RefreshAppsAsync();
                }
                else
                {
                    StatusMessage = "כישלון בהתחברות";
                    _notificationService.ShowError("כישלון בהתחברות", message);
                }
            }
            catch (Exception ex)
            {
                _notificationService.ShowError("שגיאה בהתחברות", ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DisconnectAsync()
        {
            IsBusy = true;
            StatusMessage = "מתנתק...";

            try
            {
                await _adbService.DisconnectFromDevice();
                IsConnected = false;
                StatusMessage = "מנותק";
                InstalledApps.Clear();
                FilteredApps.Clear();
                CurrentDevice = null;
                _notificationService.ShowInfo("התנתקת מהמכשיר");
            }
            catch (Exception ex)
            {
                _notificationService.ShowError("שגיאה בניתוק", ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RefreshAppsAsync()
        {
            IsBusy = true;
            StatusMessage = "טוען רשימת אפליקציות...";

            try
            {
                var apps = await _adbService.GetInstalledApps(ShowSystemApps);
                
                InstalledApps.Clear();
                foreach (var app in apps)
                {
                    InstalledApps.Add(app);
                }

                FilterApps();

                StatusMessage = $"נמצאו {InstalledApps.Count} אפליקציות";
                _notificationService.ShowSuccess($"נטענו {InstalledApps.Count} אפליקציות");
            }
            catch (Exception ex)
            {
                _notificationService.ShowError("שגיאה בטעינת אפליקציות", ex.Message);
                StatusMessage = "שגיאה בטעינת אפליקציות";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RefreshDeviceInfoAsync()
        {
            try
            {
                CurrentDevice = await _adbService.GetDeviceInfo();
            }
            catch (Exception ex)
            {
                _logService.Warn($"לא הצלחתי לטעון מידע על המכשיר: {ex.Message}");
            }
        }

        private async Task InstallAppAsync()
        {
            var apkPath = DialogHelper.OpenFileDialog("בחר קובץ APK", "APK Files (*.apk)|*.apk");
            if (string.IsNullOrEmpty(apkPath))
                return;

            IsBusy = true;
            StatusMessage = $"מתקין {System.IO.Path.GetFileName(apkPath)}...";

            try
            {
                var settings = _configService.LoadSettings();
                var (success, message) = await _adbService.InstallApp(
                    apkPath, 
                    settings.AllowDowngrade, 
                    settings.GrantPermissions);

                if (success)
                {
                    _notificationService.ShowSuccess(message);
                    await RefreshAppsAsync();
                }
                else
                {
                    _notificationService.ShowError("התקנה נכשלה", message);
                }

                StatusMessage = success ? "התקנה הושלמה" : "התקנה נכשלה";
            }
            catch (Exception ex)
            {
                _notificationService.ShowError("שגיאה בהתקנה", ex.Message);
                StatusMessage = "שגיאה בהתקנה";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task InstallMultipleAppsAsync()
        {
            var apkPaths = DialogHelper.OpenMultipleFilesDialog("בחר קבצי APK", "APK Files (*.apk)|*.apk");
            if (!apkPaths.Any())
                return;

            IsBusy = true;
            var successCount = 0;
            var failCount = 0;

            try
            {
                var settings = _configService.LoadSettings();

                for (int i = 0; i < apkPaths.Count; i++)
                {
                    var apkPath = apkPaths[i];
                    var fileName = System.IO.Path.GetFileName(apkPath);
                    
                    ProgressPercentage = (int)((i + 1) / (double)apkPaths.Count * 100);
                    StatusMessage = $"מתקין ({i + 1}/{apkPaths.Count}): {fileName}";

                    var (success, _) = await _adbService.InstallApp(
                        apkPath, 
                        settings.AllowDowngrade, 
                        settings.GrantPermissions);

                    if (success)
                        successCount++;
                    else
                        failCount++;

                    await Task.Delay(500);
                }

                _notificationService.ShowSuccess($"הושלמה התקנה: {successCount} הצליחו, {failCount} נכשלו");
                await RefreshAppsAsync();
            }
            catch (Exception ex)
            {
                _notificationService.ShowError("שגיאה בהתקנה מרובה", ex.Message);
            }
            finally
            {
                IsBusy = false;
                ProgressPercentage = 0;
                StatusMessage = $"הותקנו {successCount} אפליקציות";
            }
        }

        private async Task UninstallSelectedAsync()
        {
            var selectedApps = SelectedApps.ToList();
            if (!selectedApps.Any())
            {
                _notificationService.ShowWarning("לא נבחרו אפליקציות");
                return;
            }

            var appNames = string.Join("\n• ", selectedApps.Select(a => a.Label));
            var confirmed = _notificationService.ShowConfirmation(
                "אישור הסרה",
                $"האם אתה בטוח שברצונך להסיר {selectedApps.Count} אפליקציות?\n\n• {appNames}");

            if (!confirmed)
                return;

            IsBusy = true;
            var successCount = 0;
            var failCount = 0;

            try
            {
                var packageNames = selectedApps.Select(a => a.PackageName).ToList();
                var settings = _configService.LoadSettings();

                var progress = new Progress<(int current, int total, string packageName)>(p =>
                {
                    ProgressPercentage = (int)(p.current / (double)p.total * 100);
                    StatusMessage = $"מסיר ({p.current}/{p.total}): {p.packageName}";
                });

                var results = await _adbService.UninstallMultipleApps(packageNames, settings.KeepDataOnUninstall, progress);

                foreach (var result in results.Values)
                {
                    if (result.success)
                        successCount++;
                    else
                        failCount++;
                }

                _notificationService.ShowSuccess($"הושלמה הסרה: {successCount} הצליחו, {failCount} נכשלו");
                await RefreshAppsAsync();
            }
            catch (Exception ex)
            {
                _notificationService.ShowError("שגיאה בהסרה", ex.Message);
            }
            finally
            {
                IsBusy = false;
                ProgressPercentage = 0;
                StatusMessage = $"הוסרו {successCount} אפליקציות";
            }
        }

        private void SelectAll()
        {
            foreach (var app in FilteredApps)
            {
                app.IsSelected = true;
            }
        }

        private void DeselectAll()
        {
            foreach (var app in InstalledApps)
            {
                app.IsSelected = false;
            }
        }

        private void FilterApps()
        {
            FilteredApps.Clear();

            var filtered = InstalledApps.AsEnumerable();

            // Filter by system apps
            if (!ShowSystemApps)
            {
                filtered = filtered.Where(a => !a.IsSystemApp);
            }

            // Filter by search text
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var search = SearchText.ToLower();
                filtered = filtered.Where(a => 
                    a.Label.ToLower().Contains(search) || 
                    a.PackageName.ToLower().Contains(search));
            }

            foreach (var app in filtered)
            {
                FilteredApps.Add(app);
            }
        }

        #endregion
    }
}

