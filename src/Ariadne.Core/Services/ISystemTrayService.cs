namespace Ariadne.Core.Services
{
    public interface ISystemTrayService : IDisposable
    {
        void ShowTrayIcon();
        void HideTrayIcon();
        void SetRecordingState(bool isRecording);
        void ShowNotification(string title, string message);
    }
}