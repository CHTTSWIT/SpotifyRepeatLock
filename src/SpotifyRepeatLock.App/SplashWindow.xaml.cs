using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using SpotifyRepeatLock.Services;

namespace SpotifyRepeatLock;

public partial class SplashWindow : Window
{
    private bool _started;
    private bool _closed;
    private readonly DispatcherTimer _fallbackTimer = new() { Interval = TimeSpan.FromMilliseconds(4300) };
    private static readonly Random Rng = new();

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
            if (IconCard.Effect is DropShadowEffect shadow) shadow.Color = ThemeService.Parse(ThemeService.CurrentAccentHex);
        }
        catch
        {
        }
        try
        {
            var storyboard = BuildStoryboard();
            storyboard.Completed += (_, _) => CloseSplash();
            storyboard.Begin(this, true);
        }
        catch
        {
            CloseSplash();
        }
    }

    private Storyboard BuildStoryboard()
    {
        var sb = new Storyboard { FillBehavior = FillBehavior.HoldEnd };
        var easeOut = new QuinticEase { EasingMode = EasingMode.EaseOut };
        var smooth = new CubicEase { EasingMode = EasingMode.EaseInOut };

        AddDouble(sb, AmbientScale, ScaleTransform.ScaleXProperty, 1.05, 1.5, 0, 3.9, easeOut);
        AddDouble(sb, AmbientScale, ScaleTransform.ScaleYProperty, 1.05, 1.5, 0, 3.9, easeOut);
        AddFade(sb, AmbientGlow, 0, 0.95, 0, 0.95, easeOut);
        AddFade(sb, AmbientGlowLow, 0, 0.85, 0.2, 0.9, easeOut);

        AddKeysOpacity(sb, Stage, 0, 3.95, easeOut, (0.0, 0), (0.09, 1), (0.85, 1), (1.0, 0));
        AddDouble(sb, StageShift, TranslateTransform.YProperty, 16, 0, 0, 0.9, easeOut);
        AddDouble(sb, StageScale, ScaleTransform.ScaleXProperty, 1, 1.07, 3.2, 0.75, new CubicEase { EasingMode = EasingMode.EaseIn });
        AddDouble(sb, StageScale, ScaleTransform.ScaleYProperty, 1, 1.07, 3.2, 0.75, new CubicEase { EasingMode = EasingMode.EaseIn });

        var pop = new BackEase { Amplitude = 0.22, EasingMode = EasingMode.EaseOut };
        AddDouble(sb, IconScale, ScaleTransform.ScaleXProperty, 0.55, 1, 0.08, 1.0, pop);
        AddDouble(sb, IconScale, ScaleTransform.ScaleYProperty, 0.55, 1, 0.08, 1.0, pop);
        AddDouble(sb, IconGlowScale, ScaleTransform.ScaleXProperty, 0.6, 1.06, 0.22, 1.1, easeOut);
        AddDouble(sb, IconGlowScale, ScaleTransform.ScaleYProperty, 0.6, 1.06, 0.22, 1.1, easeOut);
        AddFade(sb, IconGlow, 0, 0.82, 0.28, 0.55, easeOut);

        AddExpandingRing(sb, Ring1Scale, Ring1, 0.55, 1.7, 0.85, 0.45, 1.45, 2);
        AddExpandingRing(sb, Ring2Scale, Ring2, 0.55, 1.9, 0.65, 1.05, 1.4, 2);

        AddDouble(sb, OrbitRotate, RotateTransform.AngleProperty, 0, 155, 0, 4.0, null);
        AddKeysOpacity(sb, Orbit, 0, 3.95, smooth, (0.0, 0), (0.16, 0.55), (0.8, 0.5), (1.0, 0));

        AddKeysOpacity(sb, Highlight, 0, 2.1, smooth, (0.0, 0), (0.28, 0.5), (0.62, 0.4), (1.0, 0));
        AddDouble(sb, HighlightShift, TranslateTransform.XProperty, -150, 150, 1.1, 1.0, smooth);

        AddDouble(sb, Sweep1Shift, TranslateTransform.XProperty, -900, 900, 0.75, 1.25, smooth);
        AddDouble(sb, Sweep2Shift, TranslateTransform.XProperty, -900, 900, 2.25, 1.15, smooth);

        AddKeysOpacity(sb, this, 0, 3.95, smooth, (0.0, 0), (0.05, 1), (0.86, 1), (1.0, 0));

        BuildParticles(sb);
        return sb;
    }

    private static void AddExpandingRing(Storyboard sb, ScaleTransform scale, UIElement ring, double fromScale, double toScale, double fromOpacity, double begin, double duration, int repeat)
    {
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        var sx = new DoubleAnimation(fromScale, toScale, TimeSpan.FromSeconds(duration))
        {
            BeginTime = TimeSpan.FromSeconds(begin),
            RepeatBehavior = new RepeatBehavior(repeat),
            EasingFunction = ease
        };
        Storyboard.SetTarget(sx, scale);
        Storyboard.SetTargetProperty(sx, new PropertyPath(ScaleTransform.ScaleXProperty));
        sb.Children.Add(sx);
        var sy = new DoubleAnimation(fromScale, toScale, TimeSpan.FromSeconds(duration))
        {
            BeginTime = TimeSpan.FromSeconds(begin),
            RepeatBehavior = new RepeatBehavior(repeat),
            EasingFunction = ease
        };
        Storyboard.SetTarget(sy, scale);
        Storyboard.SetTargetProperty(sy, new PropertyPath(ScaleTransform.ScaleYProperty));
        sb.Children.Add(sy);
        var fade = new DoubleAnimation(fromOpacity, 0, TimeSpan.FromSeconds(duration))
        {
            BeginTime = TimeSpan.FromSeconds(begin),
            RepeatBehavior = new RepeatBehavior(repeat),
            EasingFunction = ease
        };
        Storyboard.SetTarget(fade, ring);
        Storyboard.SetTargetProperty(fade, new PropertyPath(OpacityProperty));
        sb.Children.Add(fade);
    }

    private void BuildParticles(Storyboard sb)
    {
        Color accent = ThemeService.Parse(ThemeService.CurrentAccentHex);
        for (int i = 0; i < 26; i++)
        {
            double size = 2.2 + Rng.NextDouble() * 4.6;
            var dot = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = new SolidColorBrush(i % 3 == 0 ? Colors.White : accent),
                Opacity = 0,
                IsHitTestVisible = false,
                RenderTransform = new TranslateTransform()
            };
            double x = 110 + Rng.NextDouble() * 660;
            double y = 140 + Rng.NextDouble() * 260;
            Canvas.SetLeft(dot, x);
            Canvas.SetTop(dot, y);
            ParticleCanvas.Children.Add(dot);

            var shift = (TranslateTransform)dot.RenderTransform;
            double begin = 0.1 + Rng.NextDouble() * 1.3;
            double dur = 1.9 + Rng.NextDouble() * 1.1;
            double yFrom = 20 + Rng.NextDouble() * 20;
            double yTo = -(55 + Rng.NextDouble() * 95);
            double xTo = (Rng.NextDouble() - 0.5) * 54;
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            AddDouble(sb, shift, TranslateTransform.YProperty, yFrom, yTo, begin, dur, ease);
            AddDouble(sb, shift, TranslateTransform.XProperty, 0, xTo, begin, dur, ease);
            AddKeysOpacity(sb, dot, begin, dur, ease, (0.0, 0), (0.3, 0.8), (0.72, 0.3), (1.0, 0));
        }
    }

    private static void AddDouble(Storyboard sb, DependencyObject target, DependencyProperty property, double from, double to, double beginSeconds, double durationSeconds, IEasingFunction? easing)
    {
        var animation = new DoubleAnimation(from, to, TimeSpan.FromSeconds(durationSeconds))
        {
            BeginTime = TimeSpan.FromSeconds(beginSeconds),
            EasingFunction = easing
        };
        Storyboard.SetTarget(animation, target);
        Storyboard.SetTargetProperty(animation, new PropertyPath(property));
        sb.Children.Add(animation);
    }

    private static void AddFade(Storyboard sb, UIElement target, double from, double to, double beginSeconds, double durationSeconds, IEasingFunction? easing)
    {
        AddDouble(sb, target, OpacityProperty, from, to, beginSeconds, durationSeconds, easing);
    }

    private static void AddKeysOpacity(Storyboard sb, DependencyObject target, double beginSeconds, double durationSeconds, IEasingFunction? easing, params (double fraction, double value)[] frames)
    {
        var animation = new DoubleAnimationUsingKeyFrames
        {
            BeginTime = TimeSpan.FromSeconds(beginSeconds),
            Duration = TimeSpan.FromSeconds(durationSeconds)
        };
        foreach (var (fraction, value) in frames)
        {
            double sec = Math.Clamp(fraction, 0, 1) * durationSeconds;
            var keyFrame = new EasingDoubleKeyFrame(value, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(sec)));
            if (easing != null) keyFrame.EasingFunction = easing;
            animation.KeyFrames.Add(keyFrame);
        }
        Storyboard.SetTarget(animation, target);
        Storyboard.SetTargetProperty(animation, new PropertyPath(OpacityProperty));
        sb.Children.Add(animation);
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