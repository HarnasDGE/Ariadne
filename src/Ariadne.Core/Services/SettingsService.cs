using Microsoft.Extensions.Configuration;
using System.IO;
using System.Text.Json;

namespace Ariadne.Core.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly string _settingsPath;
        private AppSettings _settings;

        public SettingsService()
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var ariadneFolder = Path.Combine(appDataPath, "Ariadne");
            Directory.CreateDirectory(ariadneFolder);
            
            _settingsPath = Path.Combine(ariadneFolder, "settings.json");
            LoadSettings();
        }

        public string TranscriptionOutputPath 
        { 
            get => _settings.TranscriptionOutputPath; 
            set => _settings.TranscriptionOutputPath = value; 
        }
        
        public string SummaryOutputPath 
        { 
            get => _settings.SummaryOutputPath; 
            set => _settings.SummaryOutputPath = value; 
        }
        
        public string PreferredLanguage 
        { 
            get => _settings.PreferredLanguage; 
            set => _settings.PreferredLanguage = value; 
        }
        
        public bool AutoStartRecording 
        { 
            get => _settings.AutoStartRecording; 
            set => _settings.AutoStartRecording = value; 
        }
        
        public bool NotifyParticipants 
        { 
            get => _settings.NotifyParticipants; 
            set => _settings.NotifyParticipants = value; 
        }

        public void LoadSettings()
        {
            try
            {
                if (File.Exists(_settingsPath))
                {
                    var json = File.ReadAllText(_settingsPath);
                    _settings = JsonSerializer.Deserialize<AppSettings>(json) ?? CreateDefaultSettings();
                }
                else
                {
                    _settings = CreateDefaultSettings();
                    SaveSettings();
                }
            }
            catch
            {
                _settings = CreateDefaultSettings();
            }
        }

        public void SaveSettings()
        {
            try
            {
                var json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_settingsPath, json);
            }
            catch (Exception ex)
            {
                // Log error - for now just ignore
                System.Diagnostics.Debug.WriteLine($"Failed to save settings: {ex.Message}");
            }
        }

        private AppSettings CreateDefaultSettings()
        {
            var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var ariadneDocuments = Path.Combine(documentsPath, "Ariadne");
            
            return new AppSettings
            {
                TranscriptionOutputPath = Path.Combine(ariadneDocuments, "Transcriptions"),
                SummaryOutputPath = Path.Combine(ariadneDocuments, "Summaries"),
                PreferredLanguage = "en",
                AutoStartRecording = true,
                NotifyParticipants = true
            };
        }
    }

    public class AppSettings
    {
        public string TranscriptionOutputPath { get; set; } = string.Empty;
        public string SummaryOutputPath { get; set; } = string.Empty;
        public string PreferredLanguage { get; set; } = "en";
        public bool AutoStartRecording { get; set; } = true;
        public bool NotifyParticipants { get; set; } = true;
    }
}