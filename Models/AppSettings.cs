using System.Collections.Generic;

namespace ADBConnect.Models
{
    public class AppSettings
    {
        public string AdbPath { get; set; } = "Assets\\adb\\adb.exe";
        public int ConnectionTimeout { get; set; } = 10000;
        public bool AutoReconnect { get; set; } = true;
        public int AutoReconnectInterval { get; set; } = 30000;
        public string Theme { get; set; } = "Light";
        public string Language { get; set; } = "he";
        public List<ConnectionProfile> RecentConnections { get; set; } = new();
        public bool ShowSystemApps { get; set; } = false;
        public bool KeepDataOnUninstall { get; set; } = false;
        public bool AllowDowngrade { get; set; } = false;
        public bool GrantPermissions { get; set; } = true;
    }
}

