using System.Windows;
using System.Windows.Media;

namespace SpotifyRepeatLock.Controls;

public sealed class BrandIcon : FrameworkElement
{
    private const string SpotifyMarkPath = "M12 0C5.4 0 0 5.4 0 12s5.4 12 12 12 12-5.4 12-12S18.66 0 12 0zm5.521 17.34c-.24.359-.66.48-1.021.24-2.82-1.74-6.36-2.101-10.561-1.141-.418.122-.779-.179-.899-.539-.12-.421.18-.78.54-.9 4.56-1.021 8.52-.6 11.64 1.32.42.18.479.659.301 1.02zm1.44-3.3c-.301.42-.841.6-1.262.3-3.239-1.98-8.159-2.58-11.939-1.38-.479.12-1.02-.12-1.14-.6-.12-.48.12-1.021.6-1.141C9.6 9.9 15 10.561 18.72 12.84c.361.181.54.78.241 1.2zm.12-3.36C15.24 8.4 8.82 8.16 5.16 9.301c-.6.179-1.2-.181-1.38-.721-.18-.601.18-1.2.72-1.381 4.26-1.26 11.28-1.02 15.721 1.621.539.3.719 1.02.419 1.56-.299.421-1.02.599-1.559.3z";

    private static readonly Geometry MarkOuter = BuildMark(0);
    private static readonly Geometry MarkWaves = BuildMark(1, 2, 3);

    public static readonly DependencyProperty IconBrushProperty = DependencyProperty.Register(
        nameof(IconBrush), typeof(Brush), typeof(BrandIcon),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty BackgroundBrushProperty = DependencyProperty.Register(
        nameof(BackgroundBrush), typeof(Brush), typeof(BrandIcon),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ShowBadgeProperty = DependencyProperty.Register(
        nameof(ShowBadge), typeof(bool), typeof(BrandIcon),
        new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender));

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

    public bool ShowBadge
    {
        get => (bool)GetValue(ShowBadgeProperty);
        set => SetValue(ShowBadgeProperty, value);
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
        if (!ShowBadge) dc.PushTransform(new TranslateTransform(9, -8));

        dc.DrawGeometry(fg, null, MarkOuter);
        dc.DrawGeometry(bg, null, MarkWaves);
        if (!ShowBadge) dc.Pop();

        if (ShowBadge)
        {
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
        }

        dc.Pop();
        dc.Pop();
    }

    private static Geometry BuildMark(params int[] figureIndexes)
    {
        var source = PathGeometry.CreateFromGeometry(Geometry.Parse(SpotifyMarkPath));
        var figures = new PathFigureCollection();
        foreach (int index in figureIndexes)
        {
            figures.Add(source.Figures[index].Clone());
        }
        var geometry = new PathGeometry(figures)
        {
            FillRule = FillRule.EvenOdd,
            Transform = new MatrixTransform(38.0 / 12.0, 0, 0, 38.0 / 12.0, 3, 20)
        };
        geometry.Freeze();
        return geometry;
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