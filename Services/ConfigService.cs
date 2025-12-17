using System;
using System.IO;
using ADBConnect.Models;
using Newtonsoft.Json;

namespace ADBConnect.Services
{
    public class ConfigService
    {
        private readonly string _configFilePath;
        private AppSettings? _settings;

        public ConfigService()
        {
            var configDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config");
            if (!Directory.Exists(configDirectory))
            {
                Directory.CreateDirectory(configDirectory);
            }

            _configFilePath = Path.Combine(configDirectory, "settings.json");
        }

        public AppSettings LoadSettings()
        {
            try
            {
                if (File.Exists(_configFilePath))
                {
                    var json = File.ReadAllText(_configFilePath);
                    _settings = JsonConvert.DeserializeObject<AppSettings>(json);
                }
            }
            catch (Exception)
            {
                // If load fails, use default settings
            }

            _settings ??= new AppSettings();
            return _settings;
        }

        public bool SaveSettings(AppSettings settings)
        {
            try
            {
                _settings = settings;
                var json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(_configFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void AddRecentConnection(ConnectionProfile profile)
        {
            if (_settings == null)
                return;

            // Remove if already exists
            _settings.RecentConnections.RemoveAll(c => c.IpAddress == profile.IpAddress);
            
            // Add to top
            profile.LastConnected = DateTime.Now;
            _settings.RecentConnections.Insert(0, profile);

            // Keep only last 10
            if (_settings.RecentConnections.Count > 10)
            {
                _settings.RecentConnections.RemoveAt(_settings.RecentConnections.Count - 1);
            }

            SaveSettings(_settings);
        }
    }
}

