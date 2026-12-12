using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using SpaceTraffic.Services;

namespace SpaceTraffic.Controls;

public class WarehouseChartControl : Control
{
    private IReadOnlyList<WarehouseSample> _samples = Array.Empty<WarehouseSample>();

    public void UpdateData(IReadOnlyList<WarehouseSample> samples)
    {
        _samples = samples;
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        // Velikost postraního panelu
        double width = Bounds.Width;
        double height = Bounds.Height;
        
        // Pokud je okno moc malé tak se panel nevykreslí
        if (width <= 60 || height <= 50) return;

        // Odsazení pro graf
        double leftMargin = 42;
        double rightMargin = 12;
        double topMargin = 20;
        double bottomMargin = 34;

        // Velikost grafu v px
        double plotWidth = width - leftMargin - rightMargin;
        double plotHeight = height - topMargin - bottomMargin;
        if (plotWidth <= 10 || plotHeight <= 10) return;

        // Popisky názvů obou os
        DrawText(context, "Jednotky [j]", new Point(4, 2), Brushes.LightGray, 10);
        DrawText(context, "Simulační čas", new Point(leftMargin + plotWidth / 2 - 32, height - 14), Brushes.LightGray, 10);

        if (_samples.Count == 0) return;

        // Výpočet horní meze osy Y
        int rawMax = Math.Max(4, _samples.Max(s => s.Warehouse));
        int maxY = ((rawMax + 3) / 4) * 4;

        // Pomocné čáry v grafu (barva)
        var gridPen = new Pen(new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)), 1);
        
        // Osy X a Y (barva)
        var axisPen = new Pen(new SolidColorBrush(Color.FromArgb(140, 255, 255, 255)), 1.2);

        // Pomocné čáry a hodnoty na ose Y 
        int yTicks = 4;
        for (int i = 0; i <= yTicks; i++)
        {
            double ratio = (double)i / yTicks;
            double y = topMargin + plotHeight - (ratio * plotHeight);
            int val = (int)Math.Round(ratio * maxY);

            // Vykreslení pomocné čáry
            context.DrawLine(gridPen, new Point(leftMargin, y), new Point(leftMargin + plotWidth, y));
            
            // Orientační hodnoty (0 - 1/4*max - 2/4*max - 3/4*max - max)
            DrawText(context, val.ToString(), new Point(4, y - 6), Brushes.Silver, 10);
        }

        // Hlavní osy X a Y
        context.DrawLine(axisPen, new Point(leftMargin, topMargin), new Point(leftMargin, topMargin + plotHeight));
        context.DrawLine(axisPen, new Point(leftMargin, topMargin + plotHeight), new Point(leftMargin + plotWidth, topMargin + plotHeight));

        // Orientační hodnoty/datum na ose X (počáteční, prostřední a koncové datum)
        double baseY = topMargin + plotHeight + 4;
        
        // Vykreslení počátečního datumu
        DrawText(context, _samples[0].Date.ToString("dd.MM."), new Point(leftMargin - 10, baseY), Brushes.Silver, 10);

        if (_samples.Count >= 2)
        {
            // Vykreslení prostředního datumu
            int midIdx = _samples.Count / 2;
            double midX = leftMargin + ((double)midIdx / (_samples.Count - 1)) * plotWidth;
            if (_samples.Count >= 3)
            {
                DrawText(context, _samples[midIdx].Date.ToString("dd.MM."), new Point(midX - 14, baseY), Brushes.Silver, 10);
            }
    
            // Vykreslení posledního datumu
            double endX = leftMargin + plotWidth;
            DrawText(context, _samples[^1].Date.ToString("dd.MM."), new Point(endX - 24, baseY), Brushes.Silver, 10);
        }

        // Vykreslení křivky a bodů 
        var linePen = new Pen(Brushes.DeepSkyBlue, 2);
        Point? prevPoint = null;
        
        // Krok procházení vzorků, aby nebylo v grafu více bodů než šířka grafu v pixelech
        int step = Math.Max(1, (int)Math.Ceiling(_samples.Count / plotWidth));

        for (int i = 0; i < _samples.Count; i += step)
        {
            double x = _samples.Count == 1
                ? leftMargin
                : leftMargin + ((double)i / (_samples.Count - 1)) * plotWidth;

            // Poměr hodnoty skladu vůči horní hranici
            double yRatio = (double)_samples[i].Warehouse / maxY;
            double y = topMargin + plotHeight - (yRatio * plotHeight);
            Point currentPoint = new Point(x, y);

            // Spojí body do křivky
            if (prevPoint.HasValue)
            {
                context.DrawLine(linePen, prevPoint.Value, currentPoint);
            }

            if (_samples.Count <= 35)
            {
                context.DrawEllipse(Brushes.White, null, currentPoint, 2.5, 2.5);
            }

            prevPoint = currentPoint;
        }

        // Vždy dokreslit i úplně poslední aktuální den
        if (_samples.Count > 1)
        {
            double lastX = leftMargin + plotWidth;
            double lastY = topMargin + plotHeight - (((double)_samples[^1].Warehouse / maxY) * plotHeight);
            Point lastPoint = new Point(lastX, lastY);

            if (prevPoint.HasValue && prevPoint.Value != lastPoint)
            {
                context.DrawLine(linePen, prevPoint.Value, lastPoint);
            }
            context.DrawEllipse(Brushes.White, null, lastPoint, 2.5, 2.5);
        }
    }

    private void DrawText(DrawingContext context, string text, Point pos, IBrush brush, double fontSize)
    {
        var formattedText = new FormattedText(
            text,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface(FontFamily.Default),
            fontSize,
            brush
        );
        context.DrawText(formattedText, pos);
    }
}