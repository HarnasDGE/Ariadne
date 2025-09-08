using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Ariadne.Core.Services;

namespace Ariadne.Core.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly ISystemTrayService _systemTrayService;
        private readonly ISettingsService _settingsService;
        private bool _isRecording = false;
        private string _statusText = "Ready";

        public MainWindowViewModel(ISystemTrayService systemTrayService, ISettingsService settingsService)
        {
            _systemTrayService = systemTrayService;
            _settingsService = settingsService;
            
            StartRecordingCommand = new RelayCommand(StartRecording, () => !IsRecording);
            StopRecordingCommand = new RelayCommand(StopRecording, () => IsRecording);
            OpenTranscriptionsCommand = new RelayCommand(OpenTranscriptions);
            OpenSummariesCommand = new RelayCommand(OpenSummaries);
            OpenSettingsCommand = new RelayCommand(OpenSettings);
            MinimizeToTrayCommand = new RelayCommand(MinimizeToTray);
        }

        public bool IsRecording
        {
            get => _isRecording;
            set
            {
                if (SetProperty(ref _isRecording, value))
                {
                    _systemTrayService.SetRecordingState(value);
                    StatusText = value ? "Recording..." : "Ready";
                    OnPropertyChanged(nameof(StatusColor));
                }
            }
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public string StatusColor => IsRecording ? "#4CAF50" : "#757575";

        public string TranscriptionPath => _settingsService.TranscriptionOutputPath;
        public string SummaryPath => _settingsService.SummaryOutputPath;

        public ICommand StartRecordingCommand { get; }
        public ICommand StopRecordingCommand { get; }
        public ICommand OpenTranscriptionsCommand { get; }
        public ICommand OpenSummariesCommand { get; }
        public ICommand OpenSettingsCommand { get; }
        public ICommand MinimizeToTrayCommand { get; }

        private void StartRecording()
        {
            IsRecording = true;
            _systemTrayService.ShowNotification("Ariadne", "Recording started");
            // TODO: Start actual recording service
        }

        private void StopRecording()
        {
            IsRecording = false;
            _systemTrayService.ShowNotification("Ariadne", "Recording stopped");
            // TODO: Stop recording service and process transcription
        }

        private void OpenTranscriptions()
        {
            try
            {
                System.Diagnostics.Process.Start("explorer.exe", TranscriptionPath);
            }
            catch
            {
                _systemTrayService.ShowNotification("Error", "Could not open transcriptions folder");
            }
        }

        private void OpenSummaries()
        {
            try
            {
                System.Diagnostics.Process.Start("explorer.exe", SummaryPath);
            }
            catch
            {
                _systemTrayService.ShowNotification("Error", "Could not open summaries folder");
            }
        }

        private void OpenSettings()
        {
            // TODO: Open settings window
            _systemTrayService.ShowNotification("Ariadne", "Settings window coming soon!");
        }

        private void MinimizeToTray()
        {
            System.Windows.Application.Current.MainWindow?.Hide();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
        public void Execute(object? parameter) => _execute();
    }
}