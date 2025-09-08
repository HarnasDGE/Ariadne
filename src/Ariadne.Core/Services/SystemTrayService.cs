using System.Drawing;
using System.Windows.Forms;
using System.Reflection;

namespace Ariadne.Core.Services
{
    public class SystemTrayService : ISystemTrayService
    {
        private NotifyIcon _notifyIcon;
        private bool _isRecording = false;

        public SystemTrayService()
        {
            InitializeTrayIcon();
        }

        private void InitializeTrayIcon()
        {
            _notifyIcon = new NotifyIcon();
            
            // Set default icon (we'll create a simple one)
            _notifyIcon.Icon = CreateDefaultIcon(Color.Gray);
            _notifyIcon.Text = "Ariadne - Meeting Transcription";
            _notifyIcon.Visible = true;

            // Create context menu
            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Open Ariadne", null, OnOpenClicked);
            contextMenu.Items.Add("Settings", null, OnSettingsClicked);
            contextMenu.Items.Add("-");
            contextMenu.Items.Add("Exit", null, OnExitClicked);
            
            _notifyIcon.ContextMenuStrip = contextMenu;
            _notifyIcon.DoubleClick += (s, e) => OnOpenClicked(s, e);
        }

        private Icon CreateDefaultIcon(Color color)
        {
            var bitmap = new Bitmap(16, 16);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(color))
                {
                    g.FillEllipse(brush, 2, 2, 12, 12);
                }
            }
            return Icon.FromHandle(bitmap.GetHicon());
        }

        public void ShowTrayIcon()
        {
            _notifyIcon.Visible = true;
        }

        public void HideTrayIcon()
        {
            _notifyIcon.Visible = false;
        }

        public void SetRecordingState(bool isRecording)
        {
            _isRecording = isRecording;
            var color = isRecording ? Color.Green : Color.Gray;
            _notifyIcon.Icon = CreateDefaultIcon(color);
            _notifyIcon.Text = isRecording ? "Ariadne - Recording..." : "Ariadne - Ready";
        }

        public void ShowNotification(string title, string message)
        {
            _notifyIcon.ShowBalloonTip(3000, title, message, ToolTipIcon.Info);
        }

        private void OnOpenClicked(object sender, EventArgs e)
        {
            // Show main window
            System.Windows.Application.Current.MainWindow?.Show();
            System.Windows.Application.Current.MainWindow?.Activate();
        }

        private void OnSettingsClicked(object sender, EventArgs e)
        {
            // Open settings - will implement later
            ShowNotification("Ariadne", "Settings will be available soon!");
        }

        private void OnExitClicked(object sender, EventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }

        public void Dispose()
        {
            _notifyIcon?.Dispose();
        }
    }
}