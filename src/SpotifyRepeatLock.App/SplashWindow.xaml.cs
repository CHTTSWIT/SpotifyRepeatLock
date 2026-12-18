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
            Color accent = ThemeService.Parse(ThemeService.CurrentAccentHex);
            if (IconCard.Effect is DropShadowEffect shadow) shadow.Color = accent;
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
        AddFade(sb, AmbientGlow, 0, 1.0, 0, 0.95, easeOut);
        AddFade(sb, AmbientGlowLow, 0, 0.9, 0.2, 0.9, easeOut);

        AddKeysOpacity(sb, Stage, 0, 3.95, easeOut, (0.0, 0), (0.09, 1), (0.85, 1), (1.0, 0));
        AddDouble(sb, StageShift, TranslateTransform.YProperty, 18, 0, 0, 0.95, easeOut);
        AddDouble(sb, StageScale, ScaleTransform.ScaleXProperty, 1, 1.065, 3.2, 0.75, new CubicEase { EasingMode = EasingMode.EaseIn });
        AddDouble(sb, StageScale, ScaleTransform.ScaleYProperty, 1, 1.065, 3.2, 0.75, new CubicEase { EasingMode = EasingMode.EaseIn });

        AddKeysOpacity(sb, Anamorphic, 0, 3.9, smooth, (0.0, 0), (0.16, 0.75), (0.62, 0.6), (0.86, 0.3), (1.0, 0));

        var pop = new BackEase { Amplitude = 0.24, EasingMode = EasingMode.EaseOut };
        AddDouble(sb, IconScale, ScaleTransform.ScaleXProperty, 0.55, 1, 0.08, 1.0, pop);
        AddDouble(sb, IconScale, ScaleTransform.ScaleYProperty, 0.55, 1, 0.08, 1.0, pop);
        AddDouble(sb, IconTilt, RotateTransform.AngleProperty, -7, 0, 0.08, 1.05, pop);
        AddDouble(sb, IconGlowScale, ScaleTransform.ScaleXProperty, 0.58, 1.08, 0.22, 1.1, easeOut);
        AddDouble(sb, IconGlowScale, ScaleTransform.ScaleYProperty, 0.58, 1.08, 0.22, 1.1, easeOut);
        AddFade(sb, IconGlow, 0, 0.86, 0.28, 0.55, easeOut);
        AddDouble(sb, IconHaloScale, ScaleTransform.ScaleXProperty, 0.72, 1.04, 0.3, 1.0, easeOut);
        AddDouble(sb, IconHaloScale, ScaleTransform.ScaleYProperty, 0.72, 1.04, 0.3, 1.0, easeOut);
        AddKeysOpacity(sb, IconHalo, 0, 3.5, easeOut, (0.0, 0), (0.22, 0.9), (0.7, 0.55), (1.0, 0));

        AddExpandingRing(sb, Ring1Scale, Ring1, 0.55, 1.7, 0.8, 0.45, 1.45, 2);
        AddExpandingRing(sb, Ring2Scale, Ring2, 0.55, 1.9, 0.6, 1.05, 1.4, 2);
        AddExpandingRing(sb, Ring3Scale, Ring3, 0.55, 1.75, 0.5, 1.65, 1.5, 1);

        AddDouble(sb, OrbitRotate, RotateTransform.AngleProperty, 0, 165, 0, 4.0, null);
        AddKeysOpacity(sb, Orbit, 0, 3.95, smooth, (0.0, 0), (0.16, 0.58), (0.8, 0.45), (1.0, 0));
        AddDouble(sb, ArcRotate, RotateTransform.AngleProperty, 40, -130, 0, 4.0, null);
        AddKeysOpacity(sb, Arc, 0, 3.95, smooth, (0.0, 0), (0.22, 0.5), (0.78, 0.35), (1.0, 0));

        AddKeysOpacity(sb, Highlight, 0, 2.1, smooth, (0.0, 0), (0.28, 0.55), (0.62, 0.4), (1.0, 0));
        AddDouble(sb, HighlightShift, TranslateTransform.XProperty, -160, 160, 1.1, 1.0, smooth);

        AddDouble(sb, Sweep1Shift, TranslateTransform.XProperty, -1000, 1000, 0.75, 1.25, smooth);
        AddDouble(sb, Sweep2Shift, TranslateTransform.XProperty, -1000, 1000, 2.25, 1.15, smooth);

        AddKeysOpacity(sb, this, 0, 3.95, smooth, (0.0, 0), (0.05, 1), (0.86, 1), (1.0, 0));

        BuildParticles(sb);
        return sb;
    }

    private static void AddExpandingRing(Storyboard sb, ScaleTransform scale, UIElement ring, double fromScale, double toScale, double fromOpacity, double begin, double duration, int repeat)
    {
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        AddDouble(sb, scale, ScaleTransform.ScaleXProperty, fromScale, toScale, begin, duration, ease, repeat);
        AddDouble(sb, scale, ScaleTransform.ScaleYProperty, fromScale, toScale, begin, duration, ease, repeat);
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
        Color lightAccent = Color.FromRgb(
            (byte)Math.Min(255, accent.R + 80),
            (byte)Math.Min(255, accent.G + 80),
            (byte)Math.Min(255, accent.B + 80));
        for (int i = 0; i < 34; i++)
        {
            double size = 1.8 + Rng.NextDouble() * 5.0;
            Color dotColor = i % 4 == 0 ? Colors.White : i % 3 == 0 ? lightAccent : accent;
            var dot = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = new SolidColorBrush(dotColor),
                Opacity = 0,
                IsHitTestVisible = false,
                RenderTransform = new TranslateTransform()
            };
            double x = 130 + Rng.NextDouble() * 700;
            double y = 140 + Rng.NextDouble() * 270;
            Canvas.SetLeft(dot, x);
            Canvas.SetTop(dot, y);
            ParticleCanvas.Children.Add(dot);

            var shift = (TranslateTransform)dot.RenderTransform;
            double begin = 0.08 + Rng.NextDouble() * 1.35;
            double dur = 1.9 + Rng.NextDouble() * 1.1;
            double yFrom = 18 + Rng.NextDouble() * 24;
            double yTo = -(50 + Rng.NextDouble() * 105);
            double xTo = (Rng.NextDouble() - 0.5) * 60;
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            AddDouble(sb, shift, TranslateTransform.YProperty, yFrom, yTo, begin, dur, ease);
            AddDouble(sb, shift, TranslateTransform.XProperty, 0, xTo, begin, dur, ease);
            AddKeysOpacity(sb, dot, begin, dur, ease, (0.0, 0), (0.28, i % 4 == 0 ? 0.95 : 0.75), (0.72, 0.3), (1.0, 0));
        }
    }

    private static void AddDouble(Storyboard sb, DependencyObject target, DependencyProperty property, double from, double to, double beginSeconds, double durationSeconds, IEasingFunction? easing, int repeat = 0)
    {
        var animation = new DoubleAnimation(from, to, TimeSpan.FromSeconds(durationSeconds))
        {
            BeginTime = TimeSpan.FromSeconds(beginSeconds),
            EasingFunction = easing
        };
        if (repeat > 0) animation.RepeatBehavior = new RepeatBehavior(repeat);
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