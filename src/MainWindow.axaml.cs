using System;
using System.Globalization;
using System.IO;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace SpaceTraffic;

public partial class MainWindow : Window
{
private readonly string _scenarioName;

public MainWindow() : this("default")
{
}

public MainWindow(string scenarioName)
{
    InitializeComponent();
    _scenarioName = string.IsNullOrWhiteSpace(scenarioName) ? "default" : scenarioName;
    Opened += MainWindow_Opened;
}

private void MainWindow_Opened(object? sender, EventArgs e)
{
    string scenarioPath = ResolveScenarioPath(_scenarioName);

    if (!File.Exists(scenarioPath))
    {
        scenarioPath = ResolveScenarioPath("default");
    }

    try
    {
        var scenario = Services.ScenarioParser.Parse(scenarioPath);
        var engine = new Services.SimulationEngine(scenario);
        SimCanvas.InitializeSimulation(engine);
        SimCanvas.Focus();
        SimCanvas.BodySelected += UpdateBodyChartUI;
        SimCanvas.ShipSelected += UpdateShipDetailUI;
        SimCanvas.FrameRendered += UpdateShipDetailUI;
        engine.SimStepCompleted += () =>
        {
            if (SimCanvas.Engine?.SelectedBody != null)
            {
                WarehouseChart.UpdateData(SimCanvas.Engine.SelectedBodyHistory);
            }
            UpdateHeatmapLegend();
        };
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Chyba při načítání scénáře: {ex.Message}");
    }
}

private void TogglePause()
{
    if (SimCanvas?.Engine == null) return;

    SimCanvas.Engine.IsPaused = !SimCanvas.Engine.IsPaused;
    PauseButton.Content = SimCanvas.Engine.IsPaused ? "▶ Pokračovat" : "⏸ Pauza";
}

private void OnPauseClick(object? sender, RoutedEventArgs e)
{
    TogglePause();
}

private void OnSpeedSliderChanged(object? sender, RangeBaseValueChangedEventArgs e)
{
    if (SimCanvas?.Engine == null || SpeedLabel == null) return;

    double newSpeed = Math.Round(e.NewValue, 1);
    SimCanvas.Engine.TimeScale = newSpeed;
    SpeedLabel.Text = $"{newSpeed:0.0}×";
}

private void OnSpeedPresetClick(object? sender, RoutedEventArgs e)
{
    if (sender is Button btn && btn.Tag is string tagStr &&
        double.TryParse(tagStr, CultureInfo.InvariantCulture, out double speed))
    {
        SpeedSlider.Value = speed;
    }
}

protected override void OnKeyDown(KeyEventArgs e)
{
    base.OnKeyDown(e);

    if (e.Key == Key.Space)
    {
        TogglePause();
        e.Handled = true;
    }
    else if (e.Key == Key.M)
    {
        ToggleHeatmap();
        e.Handled = true;
    }
    else if (e.Key == Key.Escape && (SimCanvas?.Engine?.SelectedShip != null || SimCanvas?.Engine?.SelectedBody != null))
    {
        SimCanvas.Engine.SelectShip(null);
        SimCanvas.Engine.SelectBody(null);
        SimCanvas.InvalidateVisual();
        UpdateShipDetailUI();
        UpdateBodyChartUI();
        e.Handled = true;
    }
}

private void UpdateBodyChartUI()
{
    var engine = SimCanvas?.Engine;
    if (engine?.SelectedBody == null)
    {
        BodyChartPanel.IsVisible = false;
        UpdateHintVisibility();
        return;
    }

    BodyChartPanel.IsVisible = true;
    UpdateHintVisibility();
    BodyChartTitle.Text = $"Sklad: {engine.SelectedBody.Name} (max {engine.SelectedBody.WarehouseCapacity})";
    WarehouseChart.UpdateData(engine.SelectedBodyHistory);
}

private void OnCloseBodyChartClick(object? sender, RoutedEventArgs e)
{
    SimCanvas?.Engine?.SelectBody(null);
    SimCanvas?.InvalidateVisual();
    UpdateBodyChartUI();
}

private void ToggleHeatmap()
{
    if (SimCanvas == null) return;

    SimCanvas.ShowHeatmap = !SimCanvas.ShowHeatmap;
    ToggleHeatmapButton.Content = SimCanvas.ShowHeatmap ? "M – vypnout mapu" : "M – zapnout mapu";
    SimCanvas.InvalidateVisual();
}

private void OnToggleHeatmapClick(object? sender, RoutedEventArgs e)
{
    ToggleHeatmap();
}

private void UpdateHeatmapLegend()
{
    var engine = SimCanvas?.Engine;
    if (engine == null || LegendTick4 == null) return;

    int maxScale = Math.Max(10, engine.MaxTrafficCount);
    LegendTick1.Text = ((int)Math.Round(maxScale * 0.25)).ToString();
    LegendTick2.Text = ((int)Math.Round(maxScale * 0.50)).ToString();
    LegendTick3.Text = ((int)Math.Round(maxScale * 0.75)).ToString();
    LegendTick4.Text = $"{maxScale}+";
}

private void UpdateShipDetailUI()
{
    var ship = SimCanvas?.Engine?.SelectedShip;
    if (ship == null)
    {
        ShipDetailPanel.IsVisible = false;
        UpdateHintVisibility();
        return;
    }

    ShipDetailPanel.IsVisible = true;
    UpdateHintVisibility();

    ShipTitle.Text = $"Vybraná loď: {ship.Name}";
    ShipCargoText.Text = $"{ship.Cargo} / {ship.Capacity}";
    ShipSpeedText.Text = $"{ship.Speed:0.000} j/d";

    if (ship.State == Models.ShipState.InTransit && ship.TargetBody != null)
    {
        ShipStateText.Text = "Na cestě";
        ShipRouteText.Text = $"{ship.OriginBodyName ?? "?"} → {ship.TargetBody.Name}";

        double dx = ship.TargetBody.X - ship.X;
        double dy = ship.TargetBody.Y - ship.Y;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        double eta = ship.Speed > 0 ? dist / ship.Speed : 0.0;
        ShipEtaText.Text = $"{eta:0.0} d";
    }
    else
    {
        ShipStateText.Text = ship.IsLoading ? "Zakotveno (nakládka)" : "Zakotveno (vykládka)";
        ShipRouteText.Text = ship.CurrentBody?.Name ?? "—";
        ShipEtaText.Text = "—";
    }
}

private void UpdateHintVisibility()
{
    bool anySelected = SimCanvas?.Engine?.SelectedBody != null || SimCanvas?.Engine?.SelectedShip != null;
    HintPanel.IsVisible = !anySelected;
}

private void OnCloseShipDetailClick(object? sender, RoutedEventArgs e)
{
    SimCanvas?.Engine?.SelectShip(null);
    SimCanvas?.InvalidateVisual();
    UpdateShipDetailUI();
}

private string ResolveScenarioPath(string scenarioName)
{
    if (File.Exists(scenarioName)) return scenarioName;

    String fileName = scenarioName;

    for (int i = 0; i < 2; i++)
    {
        string relativeDataPath = Path.Combine("data", fileName);
        if (File.Exists(relativeDataPath)) return relativeDataPath;

        string parentDataPath = Path.Combine("..", "data", fileName);
        if (File.Exists(parentDataPath)) return parentDataPath;

        string appDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", fileName);
        if (File.Exists(appDataPath)) return appDataPath;
    
        string riderDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "data", fileName);
        if (File.Exists(riderDataPath)) return riderDataPath;
        
        if (scenarioName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
        {
            return scenarioName;
        }

        fileName = $"{scenarioName}.txt";
    }
    

    return fileName;
}
}