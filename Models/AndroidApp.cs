using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ADBConnect.Models
{
    public class AndroidApp : INotifyPropertyChanged
    {
        private bool _isSelected;
        
        public string PackageName { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string VersionCode { get; set; } = string.Empty;
        public long SizeInBytes { get; set; }
        public string ApkPath { get; set; } = string.Empty;
        public bool IsSystemApp { get; set; }
        public string InstallDate { get; set; } = string.Empty;
        
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SizeFormatted
        {
            get
            {
                if (SizeInBytes < 1024)
                    return $"{SizeInBytes} B";
                else if (SizeInBytes < 1024 * 1024)
                    return $"{SizeInBytes / 1024.0:F2} KB";
                else if (SizeInBytes < 1024 * 1024 * 1024)
                    return $"{SizeInBytes / (1024.0 * 1024.0):F2} MB";
                else
                    return $"{SizeInBytes / (1024.0 * 1024.0 * 1024.0):F2} GB";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

