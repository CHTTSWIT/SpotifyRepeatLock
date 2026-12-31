using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SpotifyRepeatLock.Controls;

public sealed class ColorWheel : FrameworkElement
{
    private const int Resolution = 320;
    private static BitmapSource? _wheelBitmap;

    private double _hue;
    private double _sat;
    private double _brightness = 1.0;
    private Color _selectedColor = Color.FromRgb(30, 215, 96);
    private bool _dragging;

    public event EventHandler? ColorChanged;

    public Color SelectedColor => _selectedColor;

    public double Brightness
    {
        get => _brightness;
        set
        {
            double v = CompatMath.Clamp(value, 0, 1);
            if (Math.Abs(v - _brightness) < 0.0005) return;
            _brightness = v;
            _selectedColor = FromHsv(_hue, _sat, _brightness);
            InvalidateVisual();
            ColorChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public ColorWheel()
    {
        Width = 196;
        Height = 196;
        SnapsToDevicePixels = true;
        Focusable = true;
        FocusVisualStyle = null;
        Cursor = Cursors.Hand;
    }

    public void SetColor(Color color)
    {
        RgbToHsv(color, out double h, out double s, out double v);
        _hue = h;
        _sat = s;
        _brightness = v;
        _selectedColor = color;
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        double size = Math.Min(ActualWidth, ActualHeight);
        if (size <= 0) return;
        double left = (ActualWidth - size) / 2;
        double top = (ActualHeight - size) / 2;
        var center = new Point(left + size / 2, top + size / 2);
        double radius = size / 2 - 7;

        if (TryFindResource("AccentGlowSoftBrush") is Brush glow)
        {
            dc.DrawEllipse(glow, null, center, radius + 7, radius + 7);
        }

        var ringBrush = TryFindResource("CardBorderBrush") as Brush ?? new SolidColorBrush(Color.FromArgb(70, 128, 128, 128));
        dc.DrawEllipse(null, new Pen(ringBrush, 2.2), center, radius + 1.6, radius + 1.6);

        dc.PushClip(new EllipseGeometry(center, radius, radius));
        dc.DrawImage(WheelBitmap, new Rect(center.X - radius, center.Y - radius, radius * 2, radius * 2));
        byte shade = (byte)Math.Round((1 - _brightness) * 175);
        if (shade > 0)
        {
            dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(shade, 0, 0, 0)), null, center, radius, radius);
        }
        dc.Pop();

        dc.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromArgb(46, 255, 255, 255)), 1), center, radius - 0.5, radius - 0.5);

        double angle = _hue * Math.PI / 180.0;
        double dist = _sat * (radius - 9);
        var point = new Point(center.X + Math.Cos(angle) * dist, center.Y + Math.Sin(angle) * dist);
        dc.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromArgb(120, 0, 0, 0)), 6), point, 9, 9);
        dc.DrawEllipse(new SolidColorBrush(_selectedColor), new Pen(Brushes.White, 3), point, 8, 8);

        if (IsKeyboardFocused)
        {
            var accent = TryFindResource("AccentBrush") as Brush ?? Brushes.DodgerBlue;
            var focusPen = new Pen(accent, 2) { DashStyle = new DashStyle(new double[] { 3, 2 }, 0) };
            dc.DrawEllipse(null, focusPen, center, radius + 5.5, radius + 5.5);
        }
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        Focus();
        _dragging = true;
        CaptureMouse();
        UpdateFromPoint(e.GetPosition(this));
        e.Handled = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (_dragging && e.LeftButton == MouseButtonState.Pressed)
        {
            UpdateFromPoint(e.GetPosition(this));
        }
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        if (_dragging)
        {
            _dragging = false;
            ReleaseMouseCapture();
        }
        base.OnMouseLeftButtonUp(e);
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        _dragging = false;
        base.OnLostMouseCapture(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        double step = (Keyboard.Modifiers & ModifierKeys.Shift) != 0 ? 10 : 2;
        double satStep = (Keyboard.Modifiers & ModifierKeys.Shift) != 0 ? 0.1 : 0.03;
        bool changed = false;
        switch (e.Key)
        {
            case Key.Left: _hue = ((_hue - step) % 360 + 360) % 360; changed = true; break;
            case Key.Right: _hue = ((_hue + step) % 360 + 360) % 360; changed = true; break;
            case Key.Up: _sat = CompatMath.Clamp(_sat + satStep, 0, 1); changed = true; break;
            case Key.Down: _sat = CompatMath.Clamp(_sat - satStep, 0, 1); changed = true; break;
            case Key.Home: _hue = 0; _sat = 1; changed = true; break;
        }
        if (changed)
        {
            _selectedColor = FromHsv(_hue, _sat, _brightness);
            InvalidateVisual();
            ColorChanged?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    private void UpdateFromPoint(Point point)
    {
        double size = Math.Min(ActualWidth, ActualHeight);
        if (size <= 0) return;
        double centerX = ActualWidth / 2;
        double centerY = ActualHeight / 2;
        double radius = Math.Max(size / 2 - 7, 1);
        double dx = point.X - centerX;
        double dy = point.Y - centerY;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        double sat = CompatMath.Clamp(dist / Math.Max(radius - 9, 1), 0, 1);
        double hue = Math.Atan2(dy, dx) * 180.0 / Math.PI;
        if (hue < 0) hue += 360;
        _hue = hue;
        _sat = sat;
        _selectedColor = FromHsv(_hue, _sat, _brightness);
        InvalidateVisual();
        ColorChanged?.Invoke(this, EventArgs.Empty);
    }

    private static BitmapSource WheelBitmap
    {
        get
        {
            if (_wheelBitmap != null) return _wheelBitmap;
            int n = Resolution;
            double half = n / 2.0;
            var pixels = new byte[n * n * 4];
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    double dx = (x + 0.5 - half) / half;
                    double dy = (y + 0.5 - half) / half;
                    double dist = Math.Sqrt(dx * dx + dy * dy);
                    int i = (y * n + x) * 4;
                    if (dist > 1.0)
                    {
                        pixels[i] = 0;
                        pixels[i + 1] = 0;
                        pixels[i + 2] = 0;
                        pixels[i + 3] = 0;
                        continue;
                    }
                    double hue = Math.Atan2(dy, dx) * 180.0 / Math.PI;
                    if (hue < 0) hue += 360;
                    Color c = FromHsv(hue, dist, 1.0);
                    pixels[i] = c.B;
                    pixels[i + 1] = c.G;
                    pixels[i + 2] = c.R;
                    pixels[i + 3] = 255;
                }
            }
            var bitmap = new WriteableBitmap(n, n, 96, 96, PixelFormats.Bgra32, null);
            bitmap.WritePixels(new Int32Rect(0, 0, n, n), pixels, n * 4, 0);
            bitmap.Freeze();
            _wheelBitmap = bitmap;
            return bitmap;
        }
    }

    public static Color FromHsv(double hue, double saturation, double value)
    {
        hue = ((hue % 360) + 360) % 360;
        saturation = CompatMath.Clamp(saturation, 0, 1);
        value = CompatMath.Clamp(value, 0, 1);
        double c = value * saturation;
        double x = c * (1 - Math.Abs((hue / 60.0) % 2 - 1));
        double m = value - c;
        double r = 0, g = 0, b = 0;
        if (hue < 60) { r = c; g = x; }
        else if (hue < 120) { r = x; g = c; }
        else if (hue < 180) { g = c; b = x; }
        else if (hue < 240) { g = x; b = c; }
        else if (hue < 300) { r = x; b = c; }
        else { r = c; b = x; }
        return Color.FromRgb((byte)Math.Round((r + m) * 255), (byte)Math.Round((g + m) * 255), (byte)Math.Round((b + m) * 255));
    }

    public static void RgbToHsv(Color color, out double hue, out double saturation, out double value)
    {
        double r = color.R / 255.0;
        double g = color.G / 255.0;
        double b = color.B / 255.0;
        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));
        double delta = max - min;
        hue = 0;
        if (delta > 0.00001)
        {
            if (max == r) hue = 60 * (((g - b) / delta) % 6);
            else if (max == g) hue = 60 * ((b - r) / delta + 2);
            else hue = 60 * ((r - g) / delta + 4);
            if (hue < 0) hue += 360;
        }
        saturation = max <= 0.00001 ? 0 : delta / max;
        value = max;
    }
}