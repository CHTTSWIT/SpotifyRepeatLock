using System.Windows;
using System.Windows.Media;

namespace SpotifyRepeatLock.Controls;

public sealed class BrandIcon : FrameworkElement
{
    public static readonly DependencyProperty IconBrushProperty = DependencyProperty.Register(
        nameof(IconBrush), typeof(Brush), typeof(BrandIcon),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty BackgroundBrushProperty = DependencyProperty.Register(
        nameof(BackgroundBrush), typeof(Brush), typeof(BrandIcon),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public Brush? IconBrush
    {
        get => (Brush?)GetValue(IconBrushProperty);
        set => SetValue(IconBrushProperty, value);
    }

    public Brush? BackgroundBrush
    {
        get => (Brush?)GetValue(BackgroundBrushProperty);
        set => SetValue(BackgroundBrushProperty, value);
    }

    public BrandIcon()
    {
        SetResourceReference(IconBrushProperty, "IconForegroundBrush");
        SetResourceReference(BackgroundBrushProperty, "IconBackgroundBrush");
        SnapsToDevicePixels = false;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        double w = double.IsInfinity(availableSize.Width) ? 40 : availableSize.Width;
        double h = double.IsInfinity(availableSize.Height) ? 40 : availableSize.Height;
        double side = Math.Min(w, h);
        return new Size(side, side);
    }

    protected override void OnRender(DrawingContext dc)
    {
        double size = Math.Min(ActualWidth, ActualHeight);
        if (size <= 0) return;
        double ox = (ActualWidth - size) / 2.0;
        double oy = (ActualHeight - size) / 2.0;
        Brush bg = BackgroundBrush ?? Brushes.Black;
        Brush fg = IconBrush ?? Brushes.White;
        dc.PushTransform(new TranslateTransform(ox, oy));
        dc.PushTransform(new ScaleTransform(size / 100.0, size / 100.0));

        Point center = new(41, 58);
        double radius = 38;
        dc.DrawEllipse(fg, null, center, radius, radius);

        var wavePen = new Pen(bg, 8.0) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        DrawWave(dc, wavePen, new Point(19, 43), new Point(43, 34), new Point(65, 44));
        wavePen.Thickness = 6.8;
        DrawWave(dc, wavePen, new Point(22, 56), new Point(43, 48), new Point(62, 57));
        wavePen.Thickness = 5.6;
        DrawWave(dc, wavePen, new Point(26, 68), new Point(42, 62), new Point(57, 69));

        Point badgeCenter = new(77, 23);
        double badgeRadius = 20.5;
        var badgeBorder = new Pen(fg, 3.0);
        dc.DrawEllipse(bg, badgeBorder, badgeCenter, badgeRadius, badgeRadius);

        var loopPen = new Pen(fg, 2.5) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        double loopR = 8.4;
        Point topStart = Polar(badgeCenter, loopR, 190);
        Point topEnd = Polar(badgeCenter, loopR, 335);
        DrawArc(dc, loopPen, badgeCenter, topStart, topEnd, SweepDirection.Clockwise);
        DrawArrow(dc, fg, badgeCenter, loopR, 335, 4.4);

        Point bottomStart = Polar(badgeCenter, loopR, 10);
        Point bottomEnd = Polar(badgeCenter, loopR, 155);
        DrawArc(dc, loopPen, badgeCenter, bottomStart, bottomEnd, SweepDirection.Clockwise);
        DrawArrow(dc, fg, badgeCenter, loopR, 155, 4.4);

        var onePen = new Pen(fg, 2.4) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
        var one = new StreamGeometry();
        using (StreamGeometryContext ctx = one.Open())
        {
            ctx.BeginFigure(new Point(75.2, 20.6), false, false);
            ctx.LineTo(new Point(78.4, 18.2), true, false);
            ctx.LineTo(new Point(78.4, 28.2), true, false);
        }
        one.Freeze();
        dc.DrawGeometry(null, onePen, one);

        dc.Pop();
        dc.Pop();
    }

    private static void DrawWave(DrawingContext dc, Pen pen, Point start, Point control, Point end)
    {
        var geo = new StreamGeometry();
        using (StreamGeometryContext ctx = geo.Open())
        {
            ctx.BeginFigure(start, false, false);
            ctx.QuadraticBezierTo(control, end, true, false);
        }
        geo.Freeze();
        dc.DrawGeometry(null, pen, geo);
    }

    private static Point Polar(Point center, double radius, double degrees)
    {
        double rad = degrees * Math.PI / 180.0;
        return new Point(center.X + radius * Math.Cos(rad), center.Y + radius * Math.Sin(rad));
    }

    private static void DrawArc(DrawingContext dc, Pen pen, Point center, Point start, Point end, SweepDirection sweep)
    {
        var geo = new StreamGeometry();
        using (StreamGeometryContext ctx = geo.Open())
        {
            ctx.BeginFigure(start, false, false);
            ctx.ArcTo(end, new Size(8.4, 8.4), 0, false, sweep, true, false);
        }
        geo.Freeze();
        dc.DrawGeometry(null, pen, geo);
    }

    private static void DrawArrow(DrawingContext dc, Brush fill, Point center, double radius, double degrees, double size)
    {
        Point tip = Polar(center, radius + size * 0.15, degrees);
        double rad = degrees * Math.PI / 180.0;
        double tx = -Math.Sin(rad);
        double ty = Math.Cos(rad);
        double nx = Math.Cos(rad);
        double ny = Math.Sin(rad);
        Point baseCenter = new(tip.X - tx * size, tip.Y - ty * size);
        Point b1 = new(baseCenter.X + nx * size * 0.62, baseCenter.Y + ny * size * 0.62);
        Point b2 = new(baseCenter.X - nx * size * 0.62, baseCenter.Y - ny * size * 0.62);
        var geo = new StreamGeometry();
        using (StreamGeometryContext ctx = geo.Open())
        {
            ctx.BeginFigure(tip, true, true);
            ctx.LineTo(b1, true, false);
            ctx.LineTo(b2, true, false);
        }
        geo.Freeze();
        dc.DrawGeometry(fill, null, geo);
    }
}