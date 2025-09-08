namespace Ariadne.Core.Services
{
    public interface ISettingsService
    {
        string TranscriptionOutputPath { get; set; }
        string SummaryOutputPath { get; set; }
        string PreferredLanguage { get; set; }
        bool AutoStartRecording { get; set; }
        bool NotifyParticipants { get; set; }
        
        void LoadSettings();
        void SaveSettings();
    }
}