namespace ADBConnect.Models
{
    public class DeviceInfo
    {
        public string DeviceId { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string AndroidVersion { get; set; } = string.Empty;
        public string ApiLevel { get; set; } = string.Empty;
        public int BatteryLevel { get; set; }
        public bool IsCharging { get; set; }
        public long TotalStorage { get; set; }
        public long FreeStorage { get; set; }
        public long TotalRam { get; set; }
        public long FreeRam { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public string Resolution { get; set; } = string.Empty;
        public string CpuArchitecture { get; set; } = string.Empty;

        public string DisplayName => $"{Manufacturer} {Model}";
        
        public string StorageFormatted => 
            $"{FreeStorage / (1024.0 * 1024.0 * 1024.0):F1} GB / {TotalStorage / (1024.0 * 1024.0 * 1024.0):F1} GB";
        
        public string RamFormatted => 
            $"{FreeRam / (1024.0 * 1024.0):F1} MB / {TotalRam / (1024.0 * 1024.0):F1} MB";
        
        public string BatteryFormatted => 
            $"{BatteryLevel}% {(IsCharging ? "⚡ טוען" : "")}";
    }
}

