using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using SpaceTraffic.Models;
using SpaceTraffic.Services;

namespace SpaceTraffic.Controls;

public class SimulationCanvas : Control
{
    private SimulationEngine? _engine;
    private readonly Stopwatch _realStopwatch = new();
    private readonly DispatcherTimer _renderTimer;
    
    public event Action? BodySelected;

    public SimulationEngine? Engine => _engine;
    public SimulationCanvas()
    {
        // Časovač pro plynulé vykreslování
        _renderTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16) // 60 FPS
        };
        _renderTimer.Tick += (s, e) =>
        {
            if (_engine != null)
            {
                double realDeltaSeconds = _realStopwatch.Elapsed.TotalSeconds;
                _realStopwatch.Restart();

                _engine.AdvanceTime(realDeltaSeconds);
                InvalidateVisual();
            }
        };
    }

    public void InitializeSimulation(SimulationEngine engine)
    {
        _engine = engine;
        _realStopwatch.Restart();
        _renderTimer.Start();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        if (_engine == null || !_engine.Scenario.Bodies.Any()) return;

        // Vypočítat hranice světa pro automatické přizpůsobení okno
        double maxOrbit = _engine.Scenario.Bodies.Max(b => b.OrbitRadius) + 1.0;
        // Velikost vesmíru bude větší o půlku poloměru největší oběžné dráhy  
        double worldWidth = maxOrbit * 2.1;
        double worldHeight = maxOrbit * 2.1;

        // Zachování poměru stran
        double scale = Math.Min(Bounds.Width / worldWidth, Bounds.Height / worldHeight);
        Point center = new Point(Bounds.Width / 2, Bounds.Height / 2);

        // Převodník na středové souřadnice všech objektů
        Point ToScreen(double x, double y)
        {
            return new Point(center.X + x * scale, center.Y - y * scale);
        }
        
        // Kreslení oběžných drah
        var orbitPen = new Pen(new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)), 1);
        foreach (var body in _engine.Scenario.Bodies.Where(b => b.Parent != null))
        {
            if (body.Parent != null)
            {
                Point parentPos = ToScreen(body.Parent.X, body.Parent.Y);
                double radiusPixels = body.OrbitRadius * scale;
                context.DrawEllipse(null, orbitPen, parentPos, radiusPixels, radiusPixels);
            }
        }

        // Kreslení těles
        // Kreslení těles
        var selectionPen = new Pen(Brushes.Cyan, 2);
        foreach (var body in _engine.Scenario.Bodies)
        {
            Point screenPos = ToScreen(body.X, body.Y);
            double sizePx = Math.Max(6, body.Size * scale * 0.35);

            if (body == _engine.SelectedBody)
            {
                context.DrawEllipse(null, selectionPen, screenPos, sizePx + 4, sizePx + 4);
            }

            IBrush bodyBrush = body.Type switch
            {
                BodyType.Star => Brushes.Gold,
                BodyType.Planet => Brushes.DeepSkyBlue,
                BodyType.Moon => Brushes.LightGray,
                BodyType.Asteroid => Brushes.SaddleBrown,
                _ => Brushes.White
            };

            context.DrawEllipse(bodyBrush, null, screenPos, sizePx, sizePx);

            DrawLabelAndGauge(context, screenPos, body.Name, body.Warehouse, body.WarehouseCapacity, sizePx);
        }

        // Kreslení lodí
        foreach (var ship in _engine.Scenario.Ships)
        {
            Point shipPos = ToScreen(ship.X, ship.Y);
            double shipSize = scale * 0.12;

            context.DrawEllipse(Brushes.LimeGreen, null, shipPos, shipSize, shipSize);

            DrawLabelAndGauge(context, shipPos, ship.Name, ship.Cargo, ship.Capacity, shipSize);

            // Šipka nakládky/vykládky u zakotvených lodí
            if (ship.State == ShipState.Docked)
            {
                string arrow = ship.IsLoading ? "▲" : "▼";
                IBrush arrowColor = ship.IsLoading ? Brushes.Lime : Brushes.OrangeRed;
                DrawText(context, arrow, new Point(shipPos.X + shipSize + 2, shipPos.Y - 12), arrowColor, 10);
            }
        }

        // Zobrazení datumu
        string timeText = $"Simulační čas: {_engine.CurrentSimTime:dd. MM. yyyy}";
        DrawText(context, timeText, new Point(15, 15), Brushes.White, 16, FontWeight.Bold);
    }

    private void DrawLabelAndGauge(DrawingContext context, Point pos, string name, int value, int? maxValue, double offset)
    {
        string infoStr;
        Point textPos;
        if (!maxValue.HasValue || maxValue.Value <= 0)
        {
            infoStr = name;
            textPos = new Point(pos.X - 9, pos.Y + offset + 2);
            DrawText(context, infoStr, textPos, Brushes.LightGray, 10);
            return;
        }
        
        // Textový popisek
        infoStr = $"{name} ({value}/{maxValue})";
        textPos = new Point(pos.X - 20, pos.Y + offset + 2);
        DrawText(context, infoStr, textPos, Brushes.LightGray, 10);

        // Velikost a pozice teploměru
        double barWidth = 30;
        double barHeight = 4;
        Point barPos = new Point(pos.X - barWidth / 2, pos.Y + offset + 15);

        
        
        // Pozadí teploměru
        context.FillRectangle(Brushes.DarkSlateGray, new Rect(barPos, new Size(barWidth, barHeight)));

        // Barva teploměru
        double fillRatio = Math.Clamp((double)value / maxValue.Value, 0.0, 1.0);        
        
        IBrush fillBrush = fillRatio > 0.8 ? Brushes.Red : (fillRatio > 0.4 ? Brushes.Orange : Brushes.Green);

        context.FillRectangle(fillBrush, new Rect(barPos, new Size(barWidth * fillRatio, barHeight)));
    }

    // Pomocná metoda pro vypsání textu
    private void DrawText(DrawingContext context, string text, Point pos, IBrush brush, double fontSize, FontWeight weight = FontWeight.Normal)
    {
        var formattedText = new FormattedText(
            text,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface(FontFamily.Default, FontStyle.Normal, weight),
            fontSize,
            brush
        );
        context.DrawText(formattedText, pos);
    }
    
    private (double scale, Point center) GetTransform()
    {
        double maxOrbit = _engine!.Scenario.Bodies.Max(b => b.OrbitRadius) + 1.0;
        double worldWidth = maxOrbit * 2.1;
        double worldHeight = maxOrbit * 2.1;
        double scale = Math.Min(Bounds.Width / worldWidth, Bounds.Height / worldHeight);
        Point center = new Point(Bounds.Width / 2, Bounds.Height / 2);
        return (scale, center);
    }

    protected override void OnPointerPressed(Avalonia.Input.PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (_engine == null || !_engine.Scenario.Bodies.Any()) return;

        Focus();
        Point clickPos = e.GetPosition(this);
        var (scale, center) = GetTransform();

        Body? clickedBody = null;
        double closestDist = double.MaxValue;

        foreach (var body in _engine.Scenario.Bodies)
        {
            Point screenPos = new Point(center.X + body.X * scale, center.Y - body.Y * scale);
            double sizePx = Math.Max(6, body.Size * scale * 0.35);
            double hitRadius = Math.Max(14, sizePx + 6); // Tolerance kliknutí v pixelech

            double dx = clickPos.X - screenPos.X;
            double dy = clickPos.Y - screenPos.Y;
            double dist = Math.Sqrt(dx * dx + dy * dy);

            if (dist <= hitRadius && dist < closestDist)
            {
                closestDist = dist;
                clickedBody = body;
            }
        }

        if (clickedBody != null)
        {
            _engine.SelectBody(clickedBody);
            BodySelected?.Invoke();
            InvalidateVisual();
        }
    }
}