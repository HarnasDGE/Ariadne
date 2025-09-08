using System.Windows;
using Ariadne.Core.ViewModels;
using Wpf.Ui.Controls;

namespace Ariadne.Core.Views
{
    public partial class MainWindow : FluentWindow
    {
        public MainWindow(MainWindowViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (WindowState == WindowState.Minimized)
            {
                Hide();
                ShowInTaskbar = false;
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            
            // Create default output directories
            var viewModel = DataContext as MainWindowViewModel;
            if (viewModel != null)
            {
                Directory.CreateDirectory(viewModel.TranscriptionPath);
                Directory.CreateDirectory(viewModel.SummaryPath);
            }
        }
    }
}