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
    public event Action? ShipSelected;
    public event Action? FrameRendered;
    public bool ShowHeatmap { get; set; } = true;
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
                FrameRendered?.Invoke();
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

        context.FillRectangle(Brushes.Transparent, new Rect(0, 0, Bounds.Width, Bounds.Height));
        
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
        
        // Vykreslení heat mapy provozu na pozadí
        DrawHeatmap(context, scale, center);
        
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
        var selectionPen = new Pen(Brushes.Cyan, 2);
        foreach (var body in _engine.Scenario.Bodies)
        {
            Point screenPos = ToScreen(body.X, body.Y);
            double sizePx = Math.Max(6, body.Size * scale * 0.35);
            var transform = Matrix.CreateTranslation(screenPos.X, screenPos.Y);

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

            if (body.Type == BodyType.Star)
            {
                using (context.PushTransform(transform))
                {
                    SpaceModels.DrawSun(context, sizePx);
                }
            }
            else if (body.Type == BodyType.Asteroid)
            {
                using (context.PushTransform(transform))
                {
                    SpaceModels.DrawAsteroid(context, sizePx);
                }
            }
            else if (body.Type == BodyType.Moon)
            {
                using (context.PushTransform(transform))
                {
                    SpaceModels.DrawMoon(context, sizePx);
                }
            }
            else if (body.Type == BodyType.Planet)
            {
                String bodyName = body.Name;
                if (bodyName == "Earth")
                {
                    using (context.PushTransform(transform))
                    {
                        SpaceModels.DrawEarth(context, sizePx);
                    }
                }
                else if (bodyName == "Mars")
                {
                    using (context.PushTransform(transform))
                    {
                        SpaceModels.DrawMars(context, sizePx);
                    }
                }
                else if (bodyName == "Jupiter")
                {
                    using (context.PushTransform(transform))
                    {
                        SpaceModels.DrawJupiter(context, sizePx);
                    }
                }
                else if (bodyName == "Saturn")
                {
                    using (context.PushTransform(transform))
                    {
                        SpaceModels.DrawSaturn(context, sizePx);
                    }
                }
                else
                {
                    using (context.PushTransform(transform))
                    {
                        SpaceModels.DrawPlanetWithAtmosphere(context, sizePx, body.bodyType);
                    }
                }
            }
            else
            {
                context.DrawEllipse(bodyBrush, null, screenPos, sizePx, sizePx);
            }

            DrawLabelAndGauge(context, screenPos, body.Name, body.Warehouse, body.WarehouseCapacity, sizePx);
        }

        DrawSelectedShipTrajectory(context, ToScreen);
        
        // Kreslení lodí
        foreach (var ship in _engine.Scenario.Ships)
        {
            Point shipPos = ToScreen(ship.X, ship.Y);
            double shipSize = scale * 0.12;
            
            // Výpočet úhlu jakým směrem letí loď
            double angleRad = 0;
            if (ship.State == ShipState.InTransit && ship.TargetBody != null)
            {
                double dx = ship.TargetBody.X - ship.X;
                double dy = -(ship.TargetBody.Y - ship.Y);
                angleRad = Math.Atan2(dy, dx) + Math.PI / 2.0;
            }

            if (ship.VisualType == ShipVisualType.Normal)
            {
                double modelScale = Math.Clamp(shipSize / 95.0, 0.06, 0.24);
                var transform = Matrix.CreateRotation(angleRad) * Matrix.CreateTranslation(shipPos.X, shipPos.Y);
                
                using (context.PushTransform(transform))
                {
                    SpaceModels.DrawNormalShip(modelScale, context);
                }
                
            } 
            else if (ship.VisualType == ShipVisualType.HeavyCargo)
            {
                double modelScale = Math.Clamp(shipSize / 95.0, 0.07, 0.24);
                var transform = Matrix.CreateRotation(angleRad) * Matrix.CreateTranslation(shipPos.X, shipPos.Y);

                using (context.PushTransform(transform))
                {
                    SpaceModels.DrawHeavyCargoShip(modelScale, context);
                }
            } 
            else if (ship.VisualType == ShipVisualType.FastLight)
            {
                double modelScale = Math.Clamp(shipSize / 95.0, 0.05, 0.24);
                var transform = Matrix.CreateRotation(angleRad) * Matrix.CreateTranslation(shipPos.X, shipPos.Y);

                using (context.PushTransform(transform))
                {
                    SpaceModels.DrawFastlightShip(modelScale, context);
                }
            }
            else
            {
                context.DrawEllipse(Brushes.LimeGreen, null, shipPos, shipSize, shipSize);
            }

            DrawLabelAndGauge(context, shipPos, ship.Name, ship.Cargo, ship.Capacity, shipSize);

            if (ship == _engine.SelectedShip)
            {
                context.DrawEllipse(null, new Pen(Brushes.Yellow, 2), shipPos, shipSize + 4, shipSize + 4);
            }
            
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

        // 1. Nejprve kontrola kliknutí na lodě v pohybu
        Ship? clickedTransitShip = FindShipAt(clickPos, scale, center, onlyInTransit: true);
        if (clickedTransitShip != null)
        {
            _engine.SelectShip(clickedTransitShip);
            ShipSelected?.Invoke();
            InvalidateVisual();
            return;
        }

        // 2. Kontrola kliknutí na vesmírná tělesa
        Body? clickedBody = null;
        double closestDist = double.MaxValue;

        foreach (var body in _engine.Scenario.Bodies)
        {
            Point screenPos = new Point(center.X + body.X * scale, center.Y - body.Y * scale);
            double sizePx = Math.Max(6, body.Size * scale * 0.35);
            double hitRadius = Math.Max(14, sizePx + 6);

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
            // Pokud je těleso už vybrané a kotví na něm loď, druhým kliknutím vybereme loď
            if (_engine.SelectedBody == clickedBody)
            {
                var dockedShip = _engine.Scenario.Ships.FirstOrDefault(s => s.State == ShipState.Docked && s.CurrentBody == clickedBody);
                if (dockedShip != null)
                {
                    _engine.SelectShip(dockedShip);
                    ShipSelected?.Invoke();
                    InvalidateVisual();
                    return;
                }
            }

            _engine.SelectBody(clickedBody);
            BodySelected?.Invoke();
            InvalidateVisual();
            return;
        }

        // 3. Kontrola případných zakotvených lodí mimo střed tělesa
        Ship? clickedDockedShip = FindShipAt(clickPos, scale, center, onlyInTransit: false);
        if (clickedDockedShip != null)
        {
            _engine.SelectShip(clickedDockedShip);
            ShipSelected?.Invoke();
            InvalidateVisual();
            return;
        }
        
        // 4. Kliknutí do prázdného prostoru zruší výběr lodi i tělesa
        if (_engine.SelectedShip != null || _engine.SelectedBody != null)
        {
            _engine.SelectShip(null);
            _engine.SelectBody(null);
            ShipSelected?.Invoke();
            BodySelected?.Invoke();
            InvalidateVisual();
        }
    }

    private Ship? FindShipAt(Point clickPos, double scale, Point center, bool onlyInTransit)
    {
        Ship? best = null;
        double bestDist = double.MaxValue;
        double shipSize = Math.Max(4, scale * 0.12);
        double hitRadius = Math.Max(14, shipSize + 8);

        foreach (var ship in _engine!.Scenario.Ships)
        {
            if (onlyInTransit && ship.State != ShipState.InTransit) continue;

            Point screenPos = new Point(center.X + ship.X * scale, center.Y - ship.Y * scale);
            double dx = clickPos.X - screenPos.X;
            double dy = clickPos.Y - screenPos.Y;
            double dist = Math.Sqrt(dx * dx + dy * dy);

            if (dist <= hitRadius && dist < bestDist)
            {
                bestDist = dist;
                best = ship;
            }
        }
        return best;
    }
    
    private void DrawHeatmap(DrawingContext context, double scale, Point center)
    {
        if (!ShowHeatmap || _engine == null || _engine.MaxTrafficCount <= 0) return;

        int cols = _engine.GridCols;
        int rows = _engine.GridRows;
        double halfSize = _engine.GridHalfSize;
        double cellWorldSize = (2.0 * halfSize) / cols;
        double cellPixelSize = cellWorldSize * scale;

        int maxScale = Math.Max(3, _engine.MaxTrafficCount);

        for (int col = 0; col < cols; col++)
        {
            double worldX = -halfSize + col * cellWorldSize;
            double screenX = center.X + worldX * scale;

            for (int row = 0; row < rows; row++)
            {
                int count = _engine.TrafficGrid[col, row];
                if (count <= 0) continue;

                double worldYTop = -halfSize + (row + 1) * cellWorldSize;
                double screenY = center.Y - worldYTop * scale;

                double ratio = Math.Clamp((double)count / maxScale, 0.0, 1.0);
                Color color = GetHeatmapColor(ratio);

                // +0.5 px zabrání tenkým mezerám mezi sousedními čtverečky při škálování
                var rect = new Rect(screenX, screenY, cellPixelSize + 0.5, cellPixelSize + 0.5);
                context.FillRectangle(new SolidColorBrush(color), rect);
            }
        }
    }

    private static Color GetHeatmapColor(double t)
    {
        // Přechod: Modrá (0.0) -> Zelená (0.33) -> Žlutá (0.66) -> Červená (1.0)
        byte r, g, b;
        if (t < 0.33)
        {
            double k = t / 0.33;
            r = 0;
            g = (byte)(140 + 80 * k);
            b = (byte)(255 * (1.0 - k * 0.6));
        }
        else if (t < 0.66)
        {
            double k = (t - 0.33) / 0.33;
            r = (byte)(255 * k);
            g = 220;
            b = (byte)(100 * (1.0 - k));
        }
        else
        {
            double k = (t - 0.66) / 0.34;
            r = 255;
            g = (byte)(220 * (1.0 - k * 0.8));
            b = (byte)(30 * k);
        }

        byte alpha = (byte)(95 + 85 * t);
        return Color.FromArgb(alpha, r, g, b);
    }
    private void DrawSelectedShipTrajectory(DrawingContext context, Func<double, double, Point> toScreen)
    {
        var ship = _engine?.SelectedShip;
        if (ship == null || ship.State != ShipState.InTransit || ship.TargetBody == null) return;

        Point currentPos = toScreen(ship.X, ship.Y);
        Point targetPos = toScreen(ship.TargetBody.X, ship.TargetBody.Y);

        // 1. Již uletěná část trajektorie (plná zelená čára od místa odletu k lodi)
        var flownPen = new Pen(Brushes.LimeGreen, 2.2);
        if (ship.FlownPath.Count > 0)
        {
            Point startPos = toScreen(ship.FlownPath[0].X, ship.FlownPath[0].Y);
            context.DrawEllipse(Brushes.LimeGreen, null, startPos, 3.5, 3.5);

            Point prev = startPos;
            for (int i = 1; i < ship.FlownPath.Count; i++)
            {
                Point next = toScreen(ship.FlownPath[i].X, ship.FlownPath[i].Y);
                context.DrawLine(flownPen, prev, next);
                prev = next;
            }
            context.DrawLine(flownPen, prev, currentPos);
        }

        // 2. Plánovaná část trajektorie (přerušovaná modrá čára od lodi k cílovému tělesu)
        var plannedPen = new Pen(Brushes.DeepSkyBlue, 2.0, dashStyle: DashStyle.Dash);
        context.DrawLine(plannedPen, currentPos, targetPos);

        // 3. Výpočet a vykreslení ETA poblíž lodi
        double dx = ship.TargetBody.X - ship.X;
        double dy = ship.TargetBody.Y - ship.Y;
        double distance = Math.Sqrt(dx * dx + dy * dy);
        double etaDays = ship.Speed > 0 ? distance / ship.Speed : 0.0;

        string etaText = $"ETA: {etaDays:0.0} d";
        Point badgePos = new Point(currentPos.X + 10, currentPos.Y - 22);
        context.FillRectangle(new SolidColorBrush(Color.FromArgb(200, 16, 21, 34)), new Rect(badgePos.X - 4, badgePos.Y - 2, 68, 17));
        DrawText(context, etaText, badgePos, Brushes.Cyan, 11, FontWeight.Bold);
    }
}