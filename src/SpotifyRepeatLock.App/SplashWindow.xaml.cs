using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using SpotifyRepeatLock.Services;

namespace SpotifyRepeatLock;

public partial class SplashWindow : Window
{
    private bool _started;
    private bool _closed;
    private readonly DispatcherTimer _fallbackTimer = new() { Interval = TimeSpan.FromMilliseconds(2400) };

    public SplashWindow()
    {
        InitializeComponent();
        Loaded += Splash_Loaded;
        _fallbackTimer.Tick += (_, _) => CloseSplash();
    }

    private void Splash_Loaded(object sender, RoutedEventArgs e)
    {
        if (_started) return;
        _started = true;
        _fallbackTimer.Start();
        try
        {
            Activate();
            Focus();
        }
        catch
        {
        }
        try
        {
            SplashTagline.Text = L.T("brand.tagline");
        }
        catch
        {
        }
        try
        {
            var sb = BuildStoryboard();
            sb.Completed += (_, _) => CloseSplash();
            sb.Begin(this, true);
        }
        catch
        {
            CloseSplash();
        }
    }

    private Storyboard BuildStoryboard()
    {
        var sb = new Storyboard { FillBehavior = FillBehavior.HoldEnd };
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        ease.Freeze();

        var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.32)) { BeginTime = TimeSpan.FromSeconds(0.05), EasingFunction = ease };
        Storyboard.SetTarget(fadeIn, Stage);
        Storyboard.SetTargetProperty(fadeIn, new PropertyPath(OpacityProperty));
        sb.Children.Add(fadeIn);

        var rise = new DoubleAnimation(8, 0, TimeSpan.FromSeconds(0.4)) { BeginTime = TimeSpan.FromSeconds(0.05), EasingFunction = ease };
        Storyboard.SetTarget(rise, StageShift);
        Storyboard.SetTargetProperty(rise, new PropertyPath(TranslateTransform.YProperty));
        sb.Children.Add(rise);

        var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.28)) { BeginTime = TimeSpan.FromSeconds(1.28), EasingFunction = ease };
        Storyboard.SetTarget(fadeOut, this);
        Storyboard.SetTargetProperty(fadeOut, new PropertyPath(OpacityProperty));
        sb.Children.Add(fadeOut);
        return sb;
    }

    private void Splash_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        e.Handled = true;
        CloseSplash();
    }

    private void Splash_KeyDown(object sender, KeyEventArgs e)
    {
        e.Handled = true;
        CloseSplash();
    }

    private void CloseSplash()
    {
        if (_closed) return;
        _closed = true;
        _fallbackTimer.Stop();
        try
        {
            Close();
        }
        catch
        {
        }
    }
}
