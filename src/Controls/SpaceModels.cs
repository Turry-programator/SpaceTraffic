using System;
using Avalonia;
using Avalonia.Media;

namespace SpaceTraffic.Controls;

public static class SpaceModels
{
    public static void DrawNormalShip(double s, DrawingContext g)
    {
        // 1. Křídla
        var wings = new StreamGeometry();
        using (var ctx = wings.Open())
        {
            ctx.BeginFigure(new Point(-10 * s, -40 * s), true);
            ctx.LineTo(new Point(-160 * s, 20 * s));
            ctx.LineTo(new Point(-170 * s, 50 * s));
            ctx.LineTo(new Point(-10 * s, 5 * s));
            ctx.EndFigure(true);

            ctx.BeginFigure(new Point(10 * s, -40 * s), true);
            ctx.LineTo(new Point(160 * s, 20 * s));
            ctx.LineTo(new Point(170 * s, 50 * s));
            ctx.LineTo(new Point(10 * s, 5 * s));
            ctx.EndFigure(true);
        }

        // 2. Motory (trup)
        var engines = new StreamGeometry();
        using (var ctx = engines.Open())
        {
            ctx.BeginFigure(new Point(-90 * s, -5 * s), true);
            ctx.LineTo(new Point(-110 * s, 5 * s));
            ctx.LineTo(new Point(-110 * s, -30 * s));
            ctx.ArcTo(new Point(-90 * s, -30 * s), new Size(10 * s, 10 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.EndFigure(true);

            ctx.BeginFigure(new Point(90 * s, -5 * s), true);
            ctx.LineTo(new Point(110 * s, 5 * s));
            ctx.LineTo(new Point(110 * s, -30 * s));
            ctx.ArcTo(new Point(90 * s, -30 * s), new Size(10 * s, 10 * s), 0, false, SweepDirection.CounterClockwise, true);
            ctx.EndFigure(true);
        }

        // 3. Trysky motorů
        var engines2 = new StreamGeometry();
        using (var ctx = engines2.Open())
        {
            ctx.BeginFigure(new Point(-110 * s, -30 * s), true);
            ctx.ArcTo(new Point(-90 * s, -30 * s), new Size(10 * s, 10 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.LineTo(new Point(-90 * s, -40 * s));
            ctx.ArcTo(new Point(-110 * s, -40 * s), new Size(10 * s, 10 * s), 0, false, SweepDirection.CounterClockwise, true);
            ctx.EndFigure(true);

            ctx.BeginFigure(new Point(110 * s, -30 * s), true);
            ctx.ArcTo(new Point(90 * s, -30 * s), new Size(10 * s, 10 * s), 0, false, SweepDirection.CounterClockwise, true);
            ctx.LineTo(new Point(90 * s, -40 * s));
            ctx.ArcTo(new Point(110 * s, -40 * s), new Size(10 * s, 10 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.EndFigure(true);
        }

        // 4. Zadní křídla
        var backWings = new StreamGeometry();
        using (var ctx = backWings.Open())
        {
            ctx.BeginFigure(new Point(0, 160 * s), true);
            ctx.LineTo(new Point(60 * s, 170 * s));
            ctx.LineTo(new Point(60 * s, 150 * s));
            ctx.LineTo(new Point(0, 120 * s));
            ctx.LineTo(new Point(-60 * s, 150 * s));
            ctx.LineTo(new Point(-60 * s, 170 * s));
            ctx.EndFigure(true);
        }

        var backWing2 = new StreamGeometry();
        using (var ctx = backWing2.Open())
        {
            ctx.BeginFigure(new Point(5 * s, 100 * s), true);
            ctx.LineTo(new Point(15 * s, 155 * s));
            ctx.ArcTo(new Point(-15 * s, 155 * s), new Size(1 * s, 1 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.LineTo(new Point(-5 * s, 100 * s));
            ctx.ArcTo(new Point(5 * s, 100 * s), new Size(1 * s, 1 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.EndFigure(true);
        }
        
        var lines = new StreamGeometry();
        using (var ctx = lines.Open())
        {
            ctx.BeginFigure(new Point(-155 * s, 33 * s), false);
            ctx.LineTo(new Point(-50 * s, 0 * s));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-50 * s, 158 * s), false);
            ctx.LineTo(new Point(-23 * s, 150 * s));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(155 * s, 33 * s), false);
            ctx.LineTo(new Point(50 * s, 0 * s));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(50 * s, 158 * s), false);
            ctx.LineTo(new Point(23 * s, 150 * s));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-8 * s, -100 * s), false);
            ctx.ArcTo(new Point(8 * s, -100 * s),  new Size(15 * s, 15 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.EndFigure(false);
        }
        
        var body = new EllipseGeometry(new Rect(-25 * s, -140 * s, 50 * s, 300 * s));

        // Štětec pro kovový/přechodový efekt
        var radialBrush = new RadialGradientBrush
        {
            Center = new RelativePoint(0, 0, RelativeUnit.Absolute),
            RadiusX = new RelativeScalar(200 * s, RelativeUnit.Absolute),
            RadiusY = new RelativeScalar(200 * s, RelativeUnit.Absolute),
            GradientStops = new GradientStops
            {
                new GradientStop(Colors.CornflowerBlue, 0),
                new GradientStop(Colors.LightSteelBlue, 0.7)
            }
        };

        var pen = new Pen(Brushes.Black, 5 * s)
        {
            LineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        };

        // Vykreslení všech částí
        g.DrawGeometry(radialBrush, pen, engines);
        g.DrawGeometry(Brushes.LightSteelBlue, pen, engines2);
        g.DrawGeometry(radialBrush, pen, wings);
        g.DrawGeometry(radialBrush, pen, body);
        g.DrawGeometry(radialBrush, pen, backWings);
        g.DrawGeometry(radialBrush, pen, backWing2);
        
        g.DrawGeometry(radialBrush, pen, lines);
    }
    public static void DrawHeavyCargoShip(double s, DrawingContext context)
    {
        var body = new StreamGeometry();
        using (var ctx = body.Open())
        {
            ctx.BeginFigure(new Point(-20 * s, 100 * s), true);
            ctx.LineTo(new Point(20 * s, 100 * s));
            ctx.LineTo(new Point(20 * s, 20 * s));
            ctx.LineTo(new Point(12 * s, -80 * s));
            ctx.ArcTo(new Point(-12 * s, -80 * s),  new Size(15 * s, 70 * s), 0, false, SweepDirection.CounterClockwise, true);
            ctx.LineTo(new Point(-20 * s, 20 * s));
            ctx.EndFigure(true);
        }

        var wings = new StreamGeometry();
        using (var ctx = wings.Open())
        {
            ctx.BeginFigure(new Point(-10 * s, -80 * s), true);
            ctx.LineTo(new Point(-220 * s, 20 * s));
            ctx.LineTo(new Point(-220 * s, 70 * s));
            ctx.LineTo(new Point(-110 * s, 35 * s));
            ctx.LineTo(new Point(110 * s, 35 * s));
            ctx.LineTo(new Point(220 * s, 70 * s));
            ctx.LineTo(new Point(220 * s, 20 * s));
            ctx.LineTo(new Point(10 * s, -80 * s));
            ctx.EndFigure(true);
        }
        // 4. Zadní křídla
        var backWings = new StreamGeometry();
        using (var ctx = backWings.Open())
        {
            ctx.BeginFigure(new Point(0, 100 * s), true);
            ctx.LineTo(new Point(80 * s, 120 * s));
            ctx.LineTo(new Point(80 * s, 90 * s));
            ctx.LineTo(new Point(0, 60 * s));
            ctx.LineTo(new Point(-80 * s, 90 * s));
            ctx.LineTo(new Point(-80 * s, 120 * s));
            ctx.EndFigure(true);
        }

        var backWing2 = new StreamGeometry();
        using (var ctx = backWing2.Open())
        {
            ctx.BeginFigure(new Point(5 * s, 40 * s), true);
            ctx.LineTo(new Point(15 * s, 95 * s));
            ctx.ArcTo(new Point(-15 * s, 95 * s), new Size(1 * s, 1 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.LineTo(new Point(-5 * s, 40 * s));
            ctx.ArcTo(new Point(5 * s, 40 * s), new Size(1 * s, 1 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.EndFigure(true);
        }
        
        var lines =  new StreamGeometry();
        using (var ctx = lines.Open())
        {
            ctx.BeginFigure(new Point(-110 * s, 35 * s), false);
            ctx.LineTo(new Point(-110 * s, 20 * s));
            ctx.LineTo(new Point(-79 * s, 7 * s));
            ctx.LineTo(new Point(-79 * s, 17 * s));
            ctx.LineTo(new Point(-79 * s, 7 * s));
            ctx.LineTo(new Point(-48 * s, -6 * s));
            ctx.LineTo(new Point(-48 * s, 4 * s));
            ctx.LineTo(new Point(-48 * s, -6 * s));
            ctx.LineTo(new Point(-17 * s, -19 * s));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-194 * s, 46 * s), false);
            ctx.LineTo(new Point(-194 * s, 26 * s));
            ctx.LineTo(new Point(-141 * s, -0 * s));
            ctx.LineTo(new Point(-141 * s, 20 * s));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-70 * s, 105 * s), false);
            ctx.LineTo(new Point(-20 * s, 85 * s));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(110 * s, 35 * s), false);
            ctx.LineTo(new Point(110 * s, 20 * s));
            ctx.LineTo(new Point(79 * s, 7 * s));
            ctx.LineTo(new Point(79 * s, 17 * s));
            ctx.LineTo(new Point(79 * s, 7 * s));
            ctx.LineTo(new Point(48 * s, -6 * s));
            ctx.LineTo(new Point(48 * s, 4 * s));
            ctx.LineTo(new Point(48 * s, -6 * s));
            ctx.LineTo(new Point(17 * s, -19 * s));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(194 * s, 46 * s), false);
            ctx.LineTo(new Point(194 * s, 26 * s));
            ctx.LineTo(new Point(141 * s, -0 * s));
            ctx.LineTo(new Point(141 * s, 20 * s));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(70 * s, 105 * s), false);
            ctx.LineTo(new Point(20 * s, 85 * s));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-5 * s, -80 * s), false);
            ctx.ArcTo(new Point(5 * s, -80 * s),  new Size(15 * s, 15 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.EndFigure(false);
        }
        
        // Štětec pro kovový/přechodový efekt
        var radialBrush = new RadialGradientBrush
        {
            Center = new RelativePoint(0, 0, RelativeUnit.Absolute),
            RadiusX = new RelativeScalar(200 * s, RelativeUnit.Absolute),
            RadiusY = new RelativeScalar(200 * s, RelativeUnit.Absolute),
            GradientStops = new GradientStops
            {
                new GradientStop(Colors.CornflowerBlue, 0),
                new GradientStop(Colors.LightSteelBlue, 0.7)
            }
        };
        
        var pen = new Pen(Brushes.Black, 5 * s)
        {
            LineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        };
        
        context.DrawGeometry(radialBrush, pen, wings);

        context.DrawGeometry(radialBrush, pen, body);
        
        context.DrawGeometry(radialBrush, pen, backWings);

        context.DrawGeometry(radialBrush, pen, backWing2);
        
        context.DrawGeometry(radialBrush, pen, lines);
    }
    public static void DrawFastlightShip(double s, DrawingContext context)
    {
        var body = new StreamGeometry();
        using (var ctx = body.Open())
        {
            ctx.BeginFigure(new Point(-22 * s, 120 * s), true);
            ctx.LineTo(new Point(-22 * s, 80 * s));
            ctx.LineTo(new Point(-35 * s, 70 * s));
            ctx.LineTo(new Point(-35 * s, -70 * s));
            ctx.LineTo(new Point(-22 * s, -80 * s));
            ctx.LineTo(new Point(-22 * s, -100 * s));
            ctx.LineTo(new Point(0 * s, -150 * s));
            ctx.LineTo(new Point(22 * s, -100 * s));
            ctx.LineTo(new Point(22 * s, -80 * s));
            ctx.LineTo(new Point(35 * s, -70 * s));
            ctx.LineTo(new Point(35 * s, 70 * s));
            ctx.LineTo(new Point(22 * s, 80 * s));
            ctx.LineTo(new Point(22 * s, 120 * s));
            ctx.EndFigure(true);
        }
        
        var wings = new StreamGeometry();
        using (var ctx = wings.Open())
        {
            ctx.BeginFigure(new Point(0 * s, 50 * s), true);
            ctx.LineTo(new Point(-160 * s, 50 * s));
            ctx.LineTo(new Point(-160 * s, 20 * s));
            ctx.LineTo(new Point(-35 * s, -45 * s));
            ctx.LineTo(new Point(35 * s, -45 * s));
            ctx.LineTo(new Point(160 * s, 20 * s));
            ctx.LineTo(new Point(160 * s, 50 * s));
            ctx.EndFigure(true);
        }
        
        var rockets = new StreamGeometry();
        using (var ctx = rockets.Open())
        {
            ctx.BeginFigure(new Point(-160 * s, 70 * s), true);
            ctx.LineTo(new Point(-160 * s, -5 * s));
            ctx.ArcTo(new Point(-140 * s, -5 * s), new Size(1 * s,  1 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.LineTo(new Point(-140 * s, 70 * s));
            ctx.EndFigure(true);
            
            ctx.BeginFigure(new Point(-95 * s, 0 * s), true);
            ctx.LineTo(new Point(-95 * s, -40 * s));
            ctx.LineTo(new Point(-85 * s, -40 * s));
            ctx.LineTo(new Point(-85 * s, 0 * s));
            ctx.LineTo(new Point(-65 * s, 0 * s));
            ctx.LineTo(new Point(-65 * s, -55 * s));
            ctx.LineTo(new Point(-55 * s, -55 * s));
            ctx.LineTo(new Point(-55 * s, 0 * s));
            ctx.LineTo(new Point(95 * s, 0 * s));
            ctx.LineTo(new Point(95 * s, -40 * s));
            ctx.LineTo(new Point(85 * s, -40 * s));
            ctx.LineTo(new Point(85 * s, 0 * s));
            ctx.LineTo(new Point(65 * s, 0 * s));
            ctx.LineTo(new Point(65 * s, -55 * s));
            ctx.LineTo(new Point(55 * s, -55 * s));
            ctx.LineTo(new Point(55 * s, 0 * s));
            ctx.EndFigure(true);
            
            
            ctx.BeginFigure(new Point(160 * s, 70 * s), true);
            ctx.LineTo(new Point(160 * s, -5 * s));
            ctx.ArcTo(new Point(140 * s, -5 * s), new Size(1 * s,  1 * s), 0, false, SweepDirection.CounterClockwise, true);
            ctx.LineTo(new Point(140 * s, 70 * s));
            ctx.EndFigure(true);
        }
        
        var backWings = new StreamGeometry();
        using (var ctx = backWings.Open())
        {
            ctx.BeginFigure(new Point(0, 125 * s), true);
            ctx.LineTo(new Point(45 * s, 130 * s));
            ctx.LineTo(new Point(45 * s, 100 * s));
            ctx.LineTo(new Point(0, 85 * s));
            ctx.LineTo(new Point(-45 * s, 100 * s));
            ctx.LineTo(new Point(-45 * s, 130 * s));
            ctx.EndFigure(true);
        }
        
        var backWing2 = new StreamGeometry();
        using (var ctx = backWing2.Open())
        {
            ctx.BeginFigure(new Point(-11 * s, 125 * s), true);
            ctx.LineTo(new Point(-11 * s, -10 * s));
            ctx.ArcTo(new Point(11 * s, -10 * s), new Size(1 * s, 1 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.LineTo(new Point(11 * s, 125 * s));
            ctx.ArcTo(new Point(-11 * s, 125 * s), new Size(1 * s, 1 * s), 0, false, SweepDirection.Clockwise, true);
            ctx.EndFigure(true);
            
            ctx.BeginFigure(new Point(-9 * s, -70 * s), true);
            ctx.ArcTo(new Point(9 * s, -70 * s), new Size(1 * s, 1 * s), 0, false, SweepDirection.CounterClockwise, true);
            ctx.LineTo(new Point(9 * s, -100 * s));
            ctx.ArcTo(new Point(-9 * s, -100 * s), new Size(1 * s, 1 * s), 0, false, SweepDirection.CounterClockwise, true);
            ctx.EndFigure(true);
        }
        
        var radialBrush = new RadialGradientBrush
        {
            Center = new RelativePoint(0, 0, RelativeUnit.Absolute),
            RadiusX = new RelativeScalar(200 * s, RelativeUnit.Absolute),
            RadiusY = new RelativeScalar(200 * s, RelativeUnit.Absolute),
            GradientStops = new GradientStops
            {
                new GradientStop(Colors.CornflowerBlue, 0),
                new GradientStop(Colors.LightSteelBlue, 0.7)
            }
        };

        var pen = new Pen(Brushes.Black, 10 * s);
        
        context.DrawGeometry(radialBrush, pen, rockets);
        
        context.DrawGeometry(radialBrush, pen, wings);
        
        context.DrawGeometry(radialBrush, pen, body);
        
        context.DrawGeometry(radialBrush, pen, backWings);
        
        context.DrawGeometry(radialBrush, pen, backWing2);
    }
    public static void DrawEarth(DrawingContext context, double r)
    {
        var atmoBrush = new RadialGradientBrush
        {
            GradientStops = new GradientStops
            {
                new GradientStop(Color.FromArgb(100, 135, 206, 250), 0.8),
                new GradientStop(Color.FromArgb(0, 0, 0, 255), 1.0)
            }
        };
        context.DrawEllipse(atmoBrush, null, new Point(0, 0), r * 1.3, r * 1.3);

        var oceanBrush = new RadialGradientBrush
        {
            Center = new RelativePoint(0.3, 0.3, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new GradientStop(Colors.DodgerBlue, 0.0),
                new GradientStop(Colors.DarkBlue, 1.0)
            }
        };
        context.DrawEllipse(oceanBrush, null, new Point(0, 0), r, r);

        var landBrush = Brushes.ForestGreen;
        
        var ladnDemo = new StreamGeometry();
        using (var ctx = ladnDemo.Open())
        {
            ctx.BeginFigure(new Point(-r, -r/4),true);
            ctx.ArcTo(new Point(0, -r/6), new Size(5,2), 0, false, SweepDirection.Clockwise, true);
            ctx.ArcTo(new Point(-r/10, 0), new Size(5,5), 0, false, SweepDirection.Clockwise, true);
            ctx.ArcTo(new Point(-r/4, -r/8),  new Size(5,5), 0, false, SweepDirection.CounterClockwise, true);
            ctx.ArcTo(new Point(-r, -r/6),  new Size(5,5), 0, false, SweepDirection.Clockwise, true);
            ctx.EndFigure(true);
            
            ctx.BeginFigure(new Point(r/2, -r),true);
            ctx.ArcTo(new Point(0, -r/2), new Size(5,3), 0, false, SweepDirection.CounterClockwise, true);
            ctx.ArcTo(new Point(r/4, -r/2),   new Size(3,5), 0, false, SweepDirection.CounterClockwise, true);
            ctx.ArcTo(new Point(r, -r), new Size(8, 4), 1, false, SweepDirection.CounterClockwise, true);
            ctx.EndFigure(true);
            
            ctx.BeginFigure(new Point(r/2, r),true);
            ctx.CubicBezierTo(new Point(r/4, r*3/4), new Point(r*2/3, r*2/3), new Point(r/2, r/2));
            ctx.CubicBezierTo(new Point(r/2,r/2),   new Point(r/4, r/4), new Point(0, r/2));
            ctx.CubicBezierTo(new Point(0,r/2), new Point(r/4, r*2/3), new Point(-r/8, r/2));
            ctx.CubicBezierTo(new Point(-r/8,r/2), new Point(-r/4, r*3/4), new Point(0, r));
            ctx.EndFigure(true);
        }
        var remove = new EllipseGeometry(new Rect(-r, -r, 2*r, 2*r));

        var land = new CombinedGeometry(GeometryCombineMode.Intersect,ladnDemo , remove);

        context.DrawGeometry(Brushes.SpringGreen, new Pen(Brushes.Black), land);
        
    }
    public static void DrawJupiter(DrawingContext context, double r)
    {
        var atmoBrush = new RadialGradientBrush
        {
            GradientStops = new GradientStops
            {
                new GradientStop(Color.FromArgb(255, 250, 235, 219), 0.8),
                new GradientStop(Color.FromArgb(15, 0, 0, 0), 1.0)
            }
        };
        context.DrawEllipse(atmoBrush, null, new Point(0, 0), r * 1.3, r * 1.3);
        
        context.DrawEllipse(Brushes.AntiqueWhite, null, new Point(0, 0), r, r);
        
        var ladnDemoP = new StreamGeometry();
        using (var ctx = ladnDemoP.Open())
        {
            ctx.BeginFigure(new Point(-r, 0+0.6*r),true);
            ctx.CubicBezierTo(new Point(-r, 0+0.6*r), new Point(-r/2,-r/2+0.6*r ), new Point(0, 0+0.6*r));
            ctx.CubicBezierTo(new Point(0, 0+0.6*r), new Point(r/2,r/2+0.6*r ), new Point(r, 0+0.6*r));//
            ctx.CubicBezierTo(new Point(r, 0+r/5+0.6*r), new Point(r/2,+r/2 +r/5+0.6*r ), new Point(0, 0+r/5+0.6*r));
            ctx.CubicBezierTo(new Point(0, 0+r/5+0.6*r), new Point(-r/2,- r/2 +r/5+0.6*r), new Point(-r, 0+r/5+0.6*r));
            ctx.EndFigure(true);
            
            ctx.BeginFigure(new Point(-r, 0-0.2*r),true);
            ctx.CubicBezierTo(new Point(-r, 0-0.2*r), new Point(-r/2,-r/2-0.2*r ), new Point(0, 0-0.2*r));
            ctx.CubicBezierTo(new Point(0, 0-0.2*r), new Point(r/2,r/2-0.2*r ), new Point(r, 0-0.2*r));
            ctx.LineTo(new Point(r, 0+r/5-0.2*r));
            ctx.CubicBezierTo(new Point(r, 0+r/5-0.2*r), new Point(r/2,+r/2 +r/5-0.2*r ), new Point(0, 0+r/5-0.2*r));
            ctx.CubicBezierTo(new Point(0, 0+r/5-0.2*r), new Point(-r/2,- r/2 +r/5-0.2*r), new Point(-r, 0+r/5-0.2*r));
            ctx.EndFigure(true);
            
            ctx.BeginFigure(new Point(-r, 0-0.8*r),true);
            ctx.CubicBezierTo(new Point(-r, 0-0.8*r), new Point(-r/2,-r/2-0.8*r ), new Point(0, 0-0.8*r));
            ctx.CubicBezierTo(new Point(0, 0-0.8*r), new Point(r/2,r/2-0.8*r ), new Point(r, 0-0.8*r));
            ctx.LineTo(new Point(r, 0+r/5-0.8*r));
            ctx.CubicBezierTo(new Point(r, 0+r/5-0.8*r), new Point(r/2,+r/2 +r/5-0.8*r ), new Point(0, 0+r/5-0.8*r));
            ctx.CubicBezierTo(new Point(0, 0+r/5-0.8*r), new Point(-r/2,- r/2 +r/5-0.8*r), new Point(-r, 0+r/5-0.8*r));
            ctx.EndFigure(false);
            
        }
        var ladnDemoLb = new StreamGeometry();
        using (var ctx = ladnDemoLb.Open())
        {
            ctx.BeginFigure(new Point(-r, 0+0.8*r),true);
            ctx.CubicBezierTo(new Point(-r, 0+0.8*r), new Point(-r/2,-r/2+0.8*r ), new Point(0, 0+0.8*r));
            ctx.CubicBezierTo(new Point(0, 0+0.8*r), new Point(r/2,r/2+0.8*r ), new Point(r, 0+0.8*r));
            ctx.LineTo(new Point(r, 0+r/5+0.8*r));
            ctx.CubicBezierTo(new Point(r, 0+r/5+0.8*r), new Point(r/2,+r/2 +r/5+0.8*r ), new Point(0, 0+r/5+0.8*r));
            ctx.CubicBezierTo(new Point(0, 0+r/5+0.8*r), new Point(-r/2,- r/2 +r/5+0.8*r), new Point(-r, 0+r/5+0.8*r));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-r, 0+0.4*r),true);
            ctx.CubicBezierTo(new Point(-r, 0+0.4*r), new Point(-r/2,-r/2+0.4*r ), new Point(0, 0+0.4*r));
            ctx.CubicBezierTo(new Point(0, 0+0.4*r), new Point(r/2,r/2+0.4*r ), new Point(r, 0+0.4*r));
            ctx.LineTo(new Point(r, 0+r/5+0.4*r));
            ctx.CubicBezierTo(new Point(r, 0+r/5+0.4*r), new Point(r/2,+r/2 +r/5+0.4*r ), new Point(0, 0+r/5+0.4*r));
            ctx.CubicBezierTo(new Point(0, 0+r/5+0.4*r), new Point(-r/2,- r/2 +r/5+0.4*r), new Point(-r, 0+r/5+0.4*r));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-r, 0-0.6*r),true);
            ctx.CubicBezierTo(new Point(-r, 0-0.6*r), new Point(-r/2,-r/2-0.6*r ), new Point(0, 0-0.6*r));
            ctx.CubicBezierTo(new Point(0, 0-0.6*r), new Point(r/2,r/2-0.6*r ), new Point(r, 0-0.6*r));
            ctx.LineTo(new Point(r, 0+r/5-0.6*r));
            ctx.CubicBezierTo(new Point(r, 0+r/5-0.6*r), new Point(r/2,+r/2 +r/5-0.6*r ), new Point(0, 0+r/5-0.6*r));
            ctx.CubicBezierTo(new Point(0, 0+r/5-0.6*r), new Point(-r/2,- r/2 +r/5-0.6*r), new Point(-r, 0+r/5-0.6*r));
            ctx.EndFigure(false);
            
        }
        var ladnDemoDb = new StreamGeometry();
        using (var ctx = ladnDemoDb.Open())
        {
            ctx.BeginFigure(new Point(-r, 0),true);
            ctx.CubicBezierTo(new Point(-r, 0), new Point(-r/2,-r/2 ), new Point(0, 0));
            ctx.CubicBezierTo(new Point(0, 0), new Point(r/2,r/2 ), new Point(r, 0));
            ctx.LineTo(new Point(r, 0+r/5));
            ctx.CubicBezierTo(new Point(r, 0+r/5), new Point(r/2,+r/2 +r/5 ), new Point(0, 0+r/5));
            ctx.CubicBezierTo(new Point(0, 0+r/5), new Point(-r/2,- r/2 +r/5), new Point(-r, 0+r/5));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-r, 0+r),true);
            ctx.CubicBezierTo(new Point(-r, 0+r), new Point(-r/2,-r/2+r ), new Point(0, 0+r));
            ctx.CubicBezierTo(new Point(0, 0+r), new Point(r/2,r/2+r ), new Point(r, 0+r));
            ctx.LineTo(new Point(r, 0+r/5+r));
            ctx.CubicBezierTo(new Point(r, 0+r/5+r), new Point(r/2,+r/2 +r/5+r ), new Point(0, 0+r/5+r));
            ctx.CubicBezierTo(new Point(0, 0+r/5+r), new Point(-r/2,- r/2 +r/5+r), new Point(-r, 0+r/5+r));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-r, 0-0.9*r),true);
            ctx.CubicBezierTo(new Point(-r, 0-0.9*r), new Point(-r/2,-r/2-0.9*r ), new Point(0, 0-0.9*r));
            ctx.CubicBezierTo(new Point(0, 0-0.9*r), new Point(r/2,r/2-0.9*r ), new Point(r, 0-0.9*r));
            ctx.LineTo(new Point(r, 0+r/5-0.9*r));
            ctx.CubicBezierTo(new Point(r, 0+r/5-0.9*r), new Point(r/2,+r/2 +r/5-0.9*r ), new Point(0, 0+r/5-0.9*r));
            ctx.CubicBezierTo(new Point(0, 0+r/5-0.9*r), new Point(-r/2,- r/2 +r/5-0.9*r), new Point(-r, 0+r/5-0.9*r));
            ctx.EndFigure(false);
            
        }
        var remove = new EllipseGeometry(new Rect(-r, -r, 2*r, 2*r));

        var land = new CombinedGeometry(GeometryCombineMode.Intersect,ladnDemoDb , remove);

        context.DrawGeometry(Brushes.SaddleBrown, new Pen(Brushes.Black), land);
        
        land = new CombinedGeometry(GeometryCombineMode.Intersect,ladnDemoLb , remove);

        context.DrawGeometry(Brushes.SandyBrown, new Pen(Brushes.Black), land);
        
        land = new CombinedGeometry(GeometryCombineMode.Intersect,ladnDemoP , remove);

        context.DrawGeometry(Brushes.MediumSlateBlue, new Pen(Brushes.Black), land);
        
    }
    public static void DrawSaturn(DrawingContext context, double r)
    {
        var ringGeometry = CreateSaturnRingGeometry(r);
        var ringPen = new Pen(new SolidColorBrush(Color.FromArgb(205, 224, 155, 55)), r * 0.04);
        var ringBrush = new SolidColorBrush(Color.FromArgb(180, 242, 185, 75));
        var ringTilt = Matrix.CreateRotation(-0.28);

        using (context.PushTransform(ringTilt))
        {
            var backClip = new RectangleGeometry(new Rect(-r * 2.5, -r * 2.5, r * 5.0, r * 2.5));
            using (context.PushGeometryClip(backClip))
            {
                context.DrawGeometry(ringBrush, ringPen, ringGeometry);
            }
        }
        
        var atmoBrush = new RadialGradientBrush
        {
            GradientStops = new GradientStops
            {
                new GradientStop(Color.FromArgb(255, 139, 69, 19), 0.8),
                new GradientStop(Color.FromArgb(15, 0, 0, 0), 1.0)
            }
        };
        context.DrawEllipse(atmoBrush, null, new Point(0, 0), r * 1.2, r * 1.2);
        
        context.DrawEllipse(Brushes.LightSalmon, null, new Point(0, 0), r, r);
        
       
        var ladnDemoDb = new StreamGeometry();
        using (var ctx = ladnDemoDb.Open())
        {
            ctx.BeginFigure(new Point(-r, 0),true);
            ctx.CubicBezierTo(new Point(-r, 0), new Point(-r/2,-r/2 ), new Point(0, 0));
            ctx.CubicBezierTo(new Point(0, 0), new Point(r/2,r/2 ), new Point(r, 0));
            ctx.LineTo(new Point(r, 0+r/2));
            ctx.CubicBezierTo(new Point(r, 0+r/2), new Point(r/2,+r/2 +r/2 ), new Point(0, 0+r/2));
            ctx.CubicBezierTo(new Point(0, 0+r/2), new Point(-r/2,- r/2 +r/2), new Point(-r, 0+r/2));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-r, 0+r-r/6),true);
            ctx.CubicBezierTo(new Point(-r, 0+r-r/6), new Point(-r/2,-r/2+r-r/6 ), new Point(0, 0+r-r/6));
            ctx.CubicBezierTo(new Point(0, 0+r-r/6), new Point(r/2,r/2+r-r/6 ), new Point(r, 0+r-r/6));
            ctx.LineTo(new Point(r, 0+r/2+r));
            ctx.CubicBezierTo(new Point(r, 0+r/2+r/4+r), new Point(r/2,+r/2 +r/2+r/4+r ), new Point(0, 0+r/2+r/4+r));
            ctx.CubicBezierTo(new Point(0, 0+r/2+r/4+r), new Point(-r/2,- r/2 +r/2+r/4+r), new Point(-r, 0+r/2+r/4+r));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-r, 0-0.9*r),true);
            ctx.CubicBezierTo(new Point(-r, 0-0.9*r), new Point(-r/2,-r/2-0.9*r ), new Point(0, 0-0.9*r));
            ctx.CubicBezierTo(new Point(0, 0-0.9*r), new Point(r/2,r/2-0.9*r ), new Point(r, 0-0.9*r));
            ctx.LineTo(new Point(r, 0+r/3-0.9*r));
            ctx.CubicBezierTo(new Point(r, 0+r/3-0.9*r), new Point(r/2,+r/2 +r/3-0.9*r ), new Point(0, 0+r/3-0.9*r));
            ctx.CubicBezierTo(new Point(0, 0+r/3-0.9*r), new Point(-r/2,- r/2 +r/3-0.9*r), new Point(-r, 0+r/3-0.9*r));
            ctx.EndFigure(false);
            
        }
        var remove = new EllipseGeometry(new Rect(-r, -r, 2*r, 2*r));

        var land = new CombinedGeometry(GeometryCombineMode.Intersect,ladnDemoDb , remove);

        context.DrawGeometry(Brushes.SaddleBrown, new Pen(Brushes.Black), land);
        
        using (context.PushTransform(ringTilt))
        {
            var frontClip = new RectangleGeometry(new Rect(-r * 2.5, 0, r * 5.0, r * 2.5));
            using (context.PushGeometryClip(frontClip))
            {
                context.DrawGeometry(ringBrush, ringPen, ringGeometry);
            }
        }
    }
    private static Geometry CreateSaturnRingGeometry(double r)
    {
        double rxOuter = r * 2.05;
        double ryOuter = r * 0.52;

        double rxInner = r * 1.28;
        double ryInner = r * 0.32;

        var outer = new EllipseGeometry(new Rect(-rxOuter, -ryOuter, rxOuter * 2, ryOuter * 2));
        var inner = new EllipseGeometry(new Rect(-rxInner, -ryInner, rxInner * 2, ryInner * 2));

        return new CombinedGeometry(GeometryCombineMode.Exclude, outer, inner);
    }
    public static void DrawMars(DrawingContext context, double r)
    {
        var atmoBrush = new RadialGradientBrush
        {
            GradientStops = new GradientStops
            {
                new GradientStop(Color.FromArgb(255, 139, 69, 19), 0.8),
                new GradientStop(Color.FromArgb(15, 0, 0, 0), 1.0)
            }
        };
        context.DrawEllipse(atmoBrush, null, new Point(0, 0), r * 1.3, r * 1.3);
        
        context.DrawEllipse(Brushes.IndianRed, null, new Point(0, 0), r, r);
        
        var ladnDemoDb = new StreamGeometry();
        using (var ctx = ladnDemoDb.Open())
        {
            ctx.BeginFigure(new Point(-r, 0),true);
            ctx.CubicBezierTo(new Point(-r, 0), new Point(-r/2,-r/2 ), new Point(0, 0));
            ctx.CubicBezierTo(new Point(0, 0), new Point(r/2,r/2 ), new Point(r, 0));
            ctx.LineTo(new Point(r, 0+r/2));
            ctx.CubicBezierTo(new Point(r, 0+r/2), new Point(r/2,+r/2 +r/2 ), new Point(0, 0+r/2));
            ctx.CubicBezierTo(new Point(0, 0+r/2), new Point(-r/2,- r/2 +r/2), new Point(-r, 0+r/2));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-r, 0+r-r/6),true);
            ctx.CubicBezierTo(new Point(-r, 0+r-r/6), new Point(-r/2,-r/2+r-r/6 ), new Point(0, 0+r-r/6));
            ctx.CubicBezierTo(new Point(0, 0+r-r/6), new Point(r/2,r/2+r-r/6 ), new Point(r, 0+r-r/6));
            ctx.LineTo(new Point(r, 0+r/2+r));
            ctx.CubicBezierTo(new Point(r, 0+r/2+r/4+r), new Point(r/2,+r/2 +r/2+r/4+r ), new Point(0, 0+r/2+r/4+r));
            ctx.CubicBezierTo(new Point(0, 0+r/2+r/4+r), new Point(-r/2,- r/2 +r/2+r/4+r), new Point(-r, 0+r/2+r/4+r));
            ctx.EndFigure(false);
            
            ctx.BeginFigure(new Point(-r, 0-0.9*r),true);
            ctx.CubicBezierTo(new Point(-r, 0-0.9*r), new Point(-r/2,-r/2-0.9*r ), new Point(0, 0-0.9*r));
            ctx.CubicBezierTo(new Point(0, 0-0.9*r), new Point(r/2,r/2-0.9*r ), new Point(r, 0-0.9*r));
            ctx.LineTo(new Point(r, 0+r/3-0.9*r));
            ctx.CubicBezierTo(new Point(r, 0+r/3-0.9*r), new Point(r/2,+r/2 +r/3-0.9*r ), new Point(0, 0+r/3-0.9*r));
            ctx.CubicBezierTo(new Point(0, 0+r/3-0.9*r), new Point(-r/2,- r/2 +r/3-0.9*r), new Point(-r, 0+r/3-0.9*r));
            ctx.EndFigure(false);
            
        }
        var remove = new EllipseGeometry(new Rect(-r, -r, 2*r, 2*r));
        
        var land = new CombinedGeometry(GeometryCombineMode.Intersect,ladnDemoDb , remove);

        context.DrawGeometry(Brushes.SaddleBrown, new Pen(Brushes.Black), land);
        
    }
    public static void DrawSun(DrawingContext context, double r)
    {
        // Záře / koróna kolem Slunce
        var auraBrush = new RadialGradientBrush
        {
            GradientStops = new GradientStops
            {
                new GradientStop(Color.FromArgb(180, 255, 150, 0), 0.3),
                new GradientStop(Color.FromArgb(0, 255, 100, 0), 1.0)
            }
        };
        context.DrawEllipse(auraBrush, null, new Point(0, 0), r * 1.5, r * 1.5);
        
        auraBrush = new RadialGradientBrush
        {
            GradientStops = new GradientStops
            {
                new GradientStop(Color.FromArgb(180, 255, 200, 0), 0.1),
                new GradientStop(Color.FromArgb(0, 255, 100, 0), 1.0)
            }
        };
        context.DrawEllipse(auraBrush, null, new Point(0, 0), r * 1.8, r * 1.8);

        // Jádro Slunce
        var sunBrush = new RadialGradientBrush
        {
            GradientStops = new GradientStops
            {
                new GradientStop(Colors.LightGoldenrodYellow, 0.0),
                new GradientStop(Colors.Gold, 0.3),
                new GradientStop(Colors.DarkGoldenrod, 8.0),
                new GradientStop(Colors.DarkRed, 1.0)
            }
        };
        context.DrawEllipse(sunBrush, null, new Point(0, 0), r, r);
    }
    public static void DrawMoon(DrawingContext context, double r)
    {
        var moonBrush = new RadialGradientBrush
        {
            Center = new RelativePoint(0.3, 0.3, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new GradientStop(Colors.LightGray, 0.0),
                new GradientStop(Colors.DimGray, 1.0)
            }
        };
        context.DrawEllipse(moonBrush, null, new Point(0, 0), r, r);


        var craterBrush = new RadialGradientBrush()
        {
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            GradientStops = new GradientStops()
            {
                new GradientStop(Color.FromArgb(100,70,70,70), 0.0),
                new  GradientStop(Color.FromArgb(50,140,140,140), 0.8),
                new GradientStop(Color.FromArgb(0,200,200,200), 1)
                
            }
        };
        var craters = new (double dx, double dy, double scale)[]
        {
            // Velké hlavní krátery a pánve
            (-0.10,  0.15, 0.18), // Velká centrální pánev
            (-0.30, -0.35, 0.14), // Horní levý velký kráter
            ( 0.20,  0.40, 0.13), // Dolní pravý velký kráter
            ( 0.10, -0.50, 0.11), // Horní pravý střední kráter

            // Středně velké krátery
            ( 0.35, -0.20, 0.09),
            (-0.45,  0.10, 0.09),
            (-0.35,  0.45, 0.08),
            ( 0.48,  0.20, 0.08),
            (-0.52, -0.20, 0.07),
            ( 0.25,  0.10, 0.07),

            // Malé krátery a drobné impakty
            ( 0.00, -0.15, 0.05),
            (-0.15, -0.58, 0.06),
            ( 0.40, -0.45, 0.06),
            (-0.48, -0.45, 0.05),
            ( 0.55, -0.05, 0.05),
            (-0.20,  0.60, 0.04)
        };

// 3. Vykreslení všech kráterů v cyklu
        foreach (var c in craters)
        {
            // Přepočet pozice a velikosti pro konkrétní kráter
            Point craterPos = new Point(0 + r * c.dx, 0 + r * c.dy);
            double craterRadius = r * c.scale;

            // Vykreslení kráteru s gradientem
            context.DrawEllipse(craterBrush, null, craterPos, craterRadius, craterRadius);
    
            // Volitelné: drobná vnitřní tečka/detail
            context.DrawEllipse(Brushes.DarkGray, null, craterPos, craterRadius * 0.3, craterRadius * 0.3);
        }

    }
    public static void DrawAsteroid(DrawingContext context, double r, int asteroidType)
    {
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(new Point(0 - r, 0), true);
            ctx.LineTo(new Point(0 - r * 0.5, 0 - r * 0.8));
            ctx.LineTo(new Point(0 + r * 0.6, 0 - r * 0.7));
            ctx.LineTo(new Point(0 + r, 0 + r * 0.1));
            ctx.LineTo(new Point(0 + r * 0.4, 0 + r * 0.9));
            ctx.LineTo(new Point(0 - r * 0.7, 0 + r * 0.6));
            ctx.EndFigure(true);
        }

        var asteroidBrush = new RadialGradientBrush
        {
            Center = new RelativePoint(0.1, 0.3, RelativeUnit.Relative),
            GradientOrigin =  new RelativePoint(0.1, 0.3, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(1.3, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(1.3, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new GradientStop(Colors.Black, 0.0),
                new GradientStop(Color.FromRgb(50,50,50), 0.4),
                new GradientStop(Color.FromRgb(100,100,100), 1.0)
            }
        };

        var craters = new (double dx, double dy)[]
        {
            (-0.10, 0.15),
            (-0.30, -0.35),
            (0.20, 0.40),
            (0.10, -0.50), 
            ( 0.35, -0.20),
            (-0.45,  0.10),
            (-0.35,  0.45),
            ( 0.48,  0.20),
            (-0.52, -0.20),
            ( 0.25,  0.10),
        };
        
        IBrush featureBrush = asteroidType switch
        {
            0 => Brushes.SpringGreen,
            1 => Brushes.Cyan,
            2 => Brushes.Gold,
            3 => Brushes.OrangeRed,
            4 => Brushes.Violet,
            5 => Brushes.MintCream,
            _ => Brushes.Coral
        };

        context.DrawGeometry(asteroidBrush, new Pen(featureBrush, r / 60), geometry);

        foreach (var c in craters)
        {
            context.DrawEllipse(featureBrush, null, new Point(0 + r * c.dx, 0 + r * c.dy), r * 0.05, r * 0.05);
        }
    }
    public static void DrawPlanetWithAtmosphere(DrawingContext context, double r, int planetType)
    {
        Color darkColor;
        Color lightColor;
        if (planetType == 0)
        {
            darkColor = Colors.DarkGoldenrod;
            lightColor = Colors.Green;
        } else if (planetType == 1)
        {
            darkColor = Colors.DarkOrange;
            lightColor = Colors.CornflowerBlue;
        } else if (planetType == 2)
        {
            darkColor = Colors.DarkRed;
            lightColor = Colors.LightCoral;
        } else if (planetType == 3)
        {
            darkColor = Colors.DarkBlue;
            lightColor = Colors.DarkOliveGreen;
        } else if (planetType == 4)
        {
            darkColor = Colors.DarkGreen;
            lightColor = Colors.Yellow;
        } else if (planetType == 5)
        {
            darkColor = Colors.DarkTurquoise;
            lightColor = Colors.Crimson;
        }
        else
        {
            darkColor = Colors.BlueViolet;
            lightColor = Colors.DarkSlateBlue;
        }
        var brush = new RadialGradientBrush
        {
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new GradientStop(darkColor, 0.0),
                new GradientStop(lightColor, 1.0)
            }
        };
        context.DrawEllipse(brush, null, new Point(0, 0), r, r);
    }
}