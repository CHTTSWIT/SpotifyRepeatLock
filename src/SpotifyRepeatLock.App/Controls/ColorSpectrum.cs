using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SpotifyRepeatLock.Controls;

public sealed class ColorSpectrum : FrameworkElement
{
    private const int SquarePixelWidth = 208;
    private const int SquarePixelHeight = 180;
    private const int BarPixelWidth = 18;
    private const int BarPixelHeight = 180;
    private const double SquareWidth = SquarePixelWidth;
    private const double SquareHeight = SquarePixelHeight;
    private const double BarGap = 10;
    private const double BarWidth = BarPixelWidth;
    private const double TotalWidth = SquareWidth + BarGap + BarWidth;
    private const double CornerRadius = 11;
    private static readonly WriteableBitmap SquareBitmap = BuildSquareBitmap();
    private WriteableBitmap? _barBitmap;
    private double _barHue = double.NaN;
    private double _barSat = double.NaN;
    private double _hue;
    private double _saturation;
    private double _brightness = 1;
    private Color _selectedColor = Colors.Black;
    private int _dragArea;
    private bool _dragging;

    public event EventHandler? ColorChanged;

    public Color SelectedColor => _selectedColor;
    public double Hue => _hue;
    public double Saturation => _saturation;
    public double Brightness => _brightness;

    public ColorSpectrum()
    {
        Width = TotalWidth;
        Height = SquareHeight;
        SnapsToDevicePixels = true;
        Focusable = true;
        FocusVisualStyle = null;
        Cursor = Cursors.Hand;
    }

    public void SetColor(Color color)
    {
        ColorWheel.RgbToHsv(color, out double h, out double s, out double v);
        _hue = h;
        _saturation = s;
        _brightness = v;
        _selectedColor = color;
        InvalidateVisual();
    }

    public void SetHsv(double hue, double saturation, double brightness)
    {
        _hue = NormalizeHue(hue);
        _saturation = CompatMath.Clamp(saturation, 0, 1);
        _brightness = CompatMath.Clamp(brightness, 0, 1);
        _selectedColor = ColorWheel.FromHsv(_hue, _saturation, _brightness);
        InvalidateVisual();
    }

    private static double NormalizeHue(double hue)
    {
        double h = hue % 360.0;
        if (h < 0) h += 360.0;
        return h;
    }

    private static WriteableBitmap BuildSquareBitmap()
    {
        var bitmap = new WriteableBitmap(SquarePixelWidth, SquarePixelHeight, 96, 96, PixelFormats.Bgra32, null);
        int stride = SquarePixelWidth * 4;
        var pixels = new byte[stride * SquarePixelHeight];
        for (int y = 0; y < SquarePixelHeight; y++)
        {
            double sat = 1.0 - (double)y / (SquarePixelHeight - 1);
            for (int x = 0; x < SquarePixelWidth; x++)
            {
                double hue = (double)x / (SquarePixelWidth - 1) * 359.999;
                Color c = ColorWheel.FromHsv(hue, sat, 1.0);
                int i = y * stride + x * 4;
                pixels[i] = c.B;
                pixels[i + 1] = c.G;
                pixels[i + 2] = c.R;
                pixels[i + 3] = 255;
            }
        }
        bitmap.WritePixels(new Int32Rect(0, 0, SquarePixelWidth, SquarePixelHeight), pixels, stride, 0);
        bitmap.Freeze();
        return bitmap;
    }

    private void EnsureBarBitmap()
    {
        if (_barBitmap != null && Math.Abs(_barHue - _hue) < 0.001 && Math.Abs(_barSat - _saturation) < 0.0005) return;
        if (_barBitmap == null)
        {
            _barBitmap = new WriteableBitmap(BarPixelWidth, BarPixelHeight, 96, 96, PixelFormats.Bgra32, null);
        }
        int stride = BarPixelWidth * 4;
        var pixels = new byte[stride * BarPixelHeight];
        for (int y = 0; y < BarPixelHeight; y++)
        {
            double v = 1.0 - (double)y / (BarPixelHeight - 1);
            Color c = ColorWheel.FromHsv(_hue, _saturation, v);
            for (int x = 0; x < BarPixelWidth; x++)
            {
                int i = y * stride + x * 4;
                pixels[i] = c.B;
                pixels[i + 1] = c.G;
                pixels[i + 2] = c.R;
                pixels[i + 3] = 255;
            }
        }
        _barBitmap.WritePixels(new Int32Rect(0, 0, BarPixelWidth, BarPixelHeight), pixels, stride, 0);
        _barHue = _hue;
        _barSat = _saturation;
    }

    protected override void OnRender(DrawingContext dc)
    {
        if (ActualWidth <= 0 || ActualHeight <= 0) return;
        var squareRect = new Rect(0, 0, SquareWidth, SquareHeight);
        var barRect = new Rect(SquareWidth + BarGap, 0, BarWidth, SquareHeight);
        var borderBrush = TryFindResource("InputBorderBrush") as Brush ?? new SolidColorBrush(Color.FromArgb(70, 0, 0, 0));
        var edgePen = new Pen(borderBrush, 1.2);

        dc.PushClip(new RectangleGeometry(squareRect, CornerRadius, CornerRadius));
        dc.DrawImage(SquareBitmap, squareRect);
        dc.Pop();
        dc.DrawRoundedRectangle(null, edgePen, new Rect(0.6, 0.6, SquareWidth - 1.2, SquareHeight - 1.2), CornerRadius - 1, CornerRadius - 1);

        EnsureBarBitmap();
        dc.PushClip(new RectangleGeometry(barRect, BarWidth / 2, BarWidth / 2));
        if (_barBitmap != null) dc.DrawImage(_barBitmap, barRect);
        dc.Pop();
        dc.DrawRoundedRectangle(null, edgePen, new Rect(barRect.X + 0.6, 0.6, BarWidth - 1.2, SquareHeight - 1.2), BarWidth / 2 - 1, BarWidth / 2 - 1);

        double mx = CompatMath.Clamp(_hue / 359.999 * (SquareWidth - 1), 0, SquareWidth);
        double my = CompatMath.Clamp((1.0 - _saturation) * (SquareHeight - 1), 0, SquareHeight);
        var marker = new Point(mx, my);
        dc.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromArgb(140, 0, 0, 0)), 6), marker, 8.5, 8.5);
        dc.DrawEllipse(new SolidColorBrush(_selectedColor), new Pen(Brushes.White, 2.5), marker, 7.5, 7.5);

        double by = CompatMath.Clamp((1.0 - _brightness) * (SquareHeight - 1), 0, SquareHeight);
        dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(130, 0, 0, 0)), null, new Rect(barRect.X - 3, by - 4, BarWidth + 6, 8), 4, 4);
        dc.DrawRoundedRectangle(Brushes.White, null, new Rect(barRect.X - 1, by - 2, BarWidth + 2, 4), 2, 2);
        dc.DrawRoundedRectangle(new SolidColorBrush(_selectedColor), null, new Rect(barRect.X + 4, by - 1, BarWidth - 8, 2), 1, 1);

        if (IsKeyboardFocused)
        {
            var accent = TryFindResource("AccentBrush") as Brush ?? Brushes.DodgerBlue;
            var focusPen = new Pen(accent, 2) { DashStyle = new DashStyle(new double[] { 3, 2 }, 0) };
            dc.DrawRoundedRectangle(null, focusPen, new Rect(2, 2, TotalWidth - 4, SquareHeight - 4), CornerRadius - 1, CornerRadius - 1);
        }
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        Point p = e.GetPosition(this);
        if (p.X >= SquareWidth + BarGap - 3 && p.X <= TotalWidth + 4)
        {
            _dragArea = 2;
        }
        else if (p.X >= 0 && p.X <= SquareWidth && p.Y >= 0 && p.Y <= SquareHeight)
        {
            _dragArea = 1;
        }
        else
        {
            return;
        }
        Focus();
        _dragging = true;
        CaptureMouse();
        UpdateFromPoint(p);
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
            _dragArea = 0;
            ReleaseMouseCapture();
        }
        base.OnMouseLeftButtonUp(e);
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        _dragging = false;
        _dragArea = 0;
        base.OnLostMouseCapture(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        double step = (Keyboard.Modifiers & ModifierKeys.Shift) != 0 ? 10 : 2;
        double unit = (Keyboard.Modifiers & ModifierKeys.Shift) != 0 ? 0.1 : 0.03;
        bool changed = false;
        switch (e.Key)
        {
            case Key.Left: _hue = NormalizeHue(_hue - step); changed = true; break;
            case Key.Right: _hue = NormalizeHue(_hue + step); changed = true; break;
            case Key.Up: _saturation = CompatMath.Clamp(_saturation + unit, 0, 1); changed = true; break;
            case Key.Down: _saturation = CompatMath.Clamp(_saturation - unit, 0, 1); changed = true; break;
            case Key.PageUp: _brightness = CompatMath.Clamp(_brightness + unit, 0, 1); changed = true; break;
            case Key.PageDown: _brightness = CompatMath.Clamp(_brightness - unit, 0, 1); changed = true; break;
            case Key.Home: _hue = 0; _saturation = 0; _brightness = 1; changed = true; break;
        }
        if (changed)
        {
            _selectedColor = ColorWheel.FromHsv(_hue, _saturation, _brightness);
            InvalidateVisual();
            ColorChanged?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    private void UpdateFromPoint(Point point)
    {
        double x = CompatMath.Clamp(point.X, 0, TotalWidth);
        double y = CompatMath.Clamp(point.Y, 0, SquareHeight);
        if (_dragArea == 2)
        {
            _brightness = CompatMath.Clamp(1.0 - y / (SquareHeight - 1), 0, 1);
        }
        else
        {
            _hue = NormalizeHue(x / (SquareWidth - 1) * 359.999);
            _saturation = CompatMath.Clamp(1.0 - y / (SquareHeight - 1), 0, 1);
        }
        _selectedColor = ColorWheel.FromHsv(_hue, _saturation, _brightness);
        InvalidateVisual();
        ColorChanged?.Invoke(this, EventArgs.Empty);
    }
}
