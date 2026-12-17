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
        Focusable = false;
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
        _saturation = Math.Clamp(saturation, 0, 1);
        _brightness = Math.Clamp(brightness, 0, 1);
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
        dc.DrawImage(SquareBitmap, squareRect);
        EnsureBarBitmap();
        var barRect = new Rect(SquareWidth + BarGap, 0, BarWidth, SquareHeight);
        if (_barBitmap != null) dc.DrawImage(_barBitmap, barRect);

        var edgePen = new Pen(new SolidColorBrush(Color.FromArgb(70, 0, 0, 0)), 1);
        dc.DrawRectangle(null, edgePen, new Rect(0.5, 0.5, SquareWidth - 1, SquareHeight - 1));
        dc.DrawRectangle(null, edgePen, new Rect(barRect.X + 0.5, 0.5, BarWidth - 1, SquareHeight - 1));

        double mx = Math.Clamp(_hue / 360.0 * SquareWidth, 0, SquareWidth);
        double my = Math.Clamp((1.0 - _saturation) * SquareHeight, 0, SquareHeight);
        var marker = new Point(mx, my);
        dc.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromArgb(150, 0, 0, 0)), 5.5), marker, 7.0, 7.0);
        dc.DrawEllipse(new SolidColorBrush(_selectedColor), new Pen(Brushes.White, 2.5), marker, 7.0, 7.0);

        double by = Math.Clamp((1.0 - _brightness) * SquareHeight, 0, SquareHeight);
        dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(150, 0, 0, 0)), null, new Rect(barRect.X, by - 2.0, BarWidth, 4.0));
        dc.DrawRectangle(Brushes.White, null, new Rect(barRect.X, by - 1.0, BarWidth, 2.0));
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        Point p = e.GetPosition(this);
        if (p.X >= SquareWidth + BarGap - 1 && p.X <= TotalWidth + 4)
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

    private void UpdateFromPoint(Point point)
    {
        double x = Math.Clamp(point.X, 0, TotalWidth);
        double y = Math.Clamp(point.Y, 0, SquareHeight);
        if (_dragArea == 2)
        {
            _brightness = Math.Clamp(1.0 - y / (SquareHeight - 1), 0, 1);
        }
        else
        {
            _hue = NormalizeHue(x / (SquareWidth - 1) * 360.0);
            _saturation = Math.Clamp(1.0 - y / (SquareHeight - 1), 0, 1);
        }
        _selectedColor = ColorWheel.FromHsv(_hue, _saturation, _brightness);
        InvalidateVisual();
        ColorChanged?.Invoke(this, EventArgs.Empty);
    }
}