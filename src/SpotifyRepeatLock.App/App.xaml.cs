using System.Windows;
using SpotifyRepeatLock.Services;

namespace SpotifyRepeatLock;

public partial class App : Application
{
    public App()
    {
        ConfigBootstrap.Apply();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        try
        {
            var settings = SettingsStore.Load();
            ThemeService.Apply(settings);
            if (settings.StartupAnimation)
            {
                var splash = new SplashWindow();
                splash.ShowDialog();
            }
        }
        catch
        {
        }
        var window = new MainWindow();
        MainWindow = window;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        window.Show();
    }
}