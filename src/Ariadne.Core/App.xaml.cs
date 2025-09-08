using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System.Windows;
using Ariadne.Core.Services;
using Ariadne.Core.ViewModels;

namespace Ariadne.Core
{
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            ConfigureServices();
            
            var mainWindow = _serviceProvider.GetRequiredService<Views.MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices()
        {
            var services = new ServiceCollection();
            
            // Configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();
            
            services.AddSingleton<IConfiguration>(configuration);
            
            // Services
            services.AddSingleton<ISystemTrayService, SystemTrayService>();
            services.AddSingleton<ISettingsService, SettingsService>();
            
            // ViewModels
            services.AddTransient<MainWindowViewModel>();
            
            // Views
            services.AddTransient<Views.MainWindow>();
            
            _serviceProvider = services.BuildServiceProvider();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.GetService<ISystemTrayService>?.Dispose();
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}