using System;

namespace ADBConnect.Models
{
    public class ConnectionProfile
    {
        public string Name { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public int Port { get; set; } = 5555;
        public DateTime LastConnected { get; set; }
        public bool AutoConnect { get; set; }

        public string DisplayText => $"{Name} ({IpAddress}:{Port})";
    }
}

