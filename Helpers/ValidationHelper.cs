using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace ADBConnect.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsValidIpAddress(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                return false;

            return IPAddress.TryParse(ipAddress, out _);
        }

        public static bool IsValidPort(int port)
        {
            return port > 0 && port <= 65535;
        }

        public static bool IsValidApkFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            if (!File.Exists(filePath))
                return false;

            return Path.GetExtension(filePath).ToLower() == ".apk";
        }

        public static bool IsValidPackageName(string packageName)
        {
            if (string.IsNullOrWhiteSpace(packageName))
                return false;

            // Package name format: com.example.app
            var regex = new Regex(@"^[a-z][a-z0-9_]*(\.[a-z][a-z0-9_]*)+$", RegexOptions.IgnoreCase);
            return regex.IsMatch(packageName);
        }
    }
}

