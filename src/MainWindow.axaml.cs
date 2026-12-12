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
        // Parsuje scénář a vytvoří instanci enginu
        var scenario = Services.ScenarioParser.Parse(scenarioPath);
        var engine = new Services.SimulationEngine(scenario);
        
        // Inicializuje plátno 
        SimCanvas.InitializeSimulation(engine);
        SimCanvas.Focus();
        
        // Napojení událostí plátna 
        SimCanvas.BodySelected += UpdateBodyChartUI;
        SimCanvas.ShipSelected += UpdateShipDetailUI;
        SimCanvas.FrameRendered += UpdateShipDetailUI;
        
        // Po každém dokončení simulačního kroku aktualizujeme graf a legendu heat mapy
        engine.SimStepCompleted += () =>
        {
            UpdateBodyChartUI();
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

    // Zastavení nebo spuštění času
    SimCanvas.Engine.IsPaused = !SimCanvas.Engine.IsPaused;
    if (PauseButton.Content is TextBlock pauseText)
    {
        pauseText.Text = SimCanvas.Engine.IsPaused ? "▶ Pokračovat" : "⏸ Pauza";
    }
}

private void OnPauseClick(object? sender, RoutedEventArgs e)
{
    TogglePause();
}

private void OnSpeedSliderChanged(object? sender, RangeBaseValueChangedEventArgs e)
{
    if (SimCanvas?.Engine == null || SpeedLabel == null) return;

    // Zaokrouhlí hodnotu na jedno desetiné místo a nastaví rychlost času
    double newSpeed = Math.Round(e.NewValue, 1);
    SimCanvas.Engine.TimeScale = newSpeed;
    SpeedLabel.Text = $"{newSpeed:0.0}×";
}

private void OnSpeedPresetClick(object? sender, RoutedEventArgs e)
{
    // Načte hodnotu z tlačítka a nastaví jí na slideru, který následně spustí svojí funkci
    if (sender is Button btn && btn.Tag is string tagStr &&
        double.TryParse(tagStr, CultureInfo.InvariantCulture, out double speed))
    {
        SpeedSlider.Value = speed;
    }
}

protected override void OnKeyDown(KeyEventArgs e)
{
    base.OnKeyDown(e);

    // Mezerník: zastaví/spustí čas
    if (e.Key == Key.Space)
    {
        TogglePause();
        e.Handled = true;
    }
    // M: vypne/zapne heat mapu
    else if (e.Key == Key.M)
    {
        ToggleHeatmap();
        e.Handled = true;
    }
    // Escape: zruší výběr lodi i tělesa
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
    
    // Pokud není vybrané žádné těleso, skryje panel grafu
    if (engine?.SelectedBody == null)
    {
        BodyChartPanel.IsVisible = false;
        UpdateHintVisibility();
        return;
    }

    // Zobrazí panel grafu
    BodyChartPanel.IsVisible = true;
    UpdateHintVisibility();
    BodyChartTitle.Text = $"Sklad: {engine.SelectedBody.Name} (max {engine.SelectedBody.WarehouseCapacity})";

    var history = engine.SelectedBodyHistory;
    WarehouseChart.UpdateData(history);

    if (history != null && history.Count > 0)
    {
        var last = history[^1];
        BodyProducedText.Text = $"{last.TotalProduced} j";
        BodyDeliveredText.Text = $"{last.TotalDelivered} j";
        BodyShippedText.Text = $"{last.TotalShipped} j";
    }
    else
    {
        BodyProducedText.Text = "0 j";
        BodyDeliveredText.Text = "0 j";
        BodyShippedText.Text = "0 j";
    }
}

private void OnCloseBodyChartClick(object? sender, RoutedEventArgs e)
{
    // Zruší vybrané těleso a zavře panel grafu
    SimCanvas?.Engine?.SelectBody(null);
    SimCanvas?.InvalidateVisual();
    UpdateBodyChartUI();
}

private void ToggleHeatmap()
{
    if (SimCanvas == null) return;

    // Vypne/Zapne heat mapu
    SimCanvas.ShowHeatmap = !SimCanvas.ShowHeatmap;
    
    // Změní text tlačítka podle nového stavu
    string label = SimCanvas.ShowHeatmap ? "M – vypnout mapu" : "M – zapnout mapu";
    if (ToggleHeatmapButton.Content is TextBlock tb)
    {
        tb.Text = label;
        tb.Foreground = Avalonia.Media.Brushes.Silver;
    }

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

    // Vypočet škály heat mapy
    int maxScale = Math.Max(10, engine.MaxTrafficCount);
    LegendTick1.Text = ((int)Math.Round(maxScale * 0.25)).ToString();
    LegendTick2.Text = ((int)Math.Round(maxScale * 0.50)).ToString();
    LegendTick3.Text = ((int)Math.Round(maxScale * 0.75)).ToString();
    LegendTick4.Text = $"{maxScale}+";
}

private void UpdateShipDetailUI()
{
    var ship = SimCanvas?.Engine?.SelectedShip;
    
    // Pokud žádná loď není vybraná, skryje postraní panel lodi
    if (ship == null)
    {
        ShipDetailPanel.IsVisible = false;
        UpdateHintVisibility();
        return;
    }

    // Zobrazí panel lodi
    ShipDetailPanel.IsVisible = true;
    UpdateHintVisibility();

    ShipTitle.Text = $"Vybraná loď: {ship.Name}";
    ShipCargoText.Text = $"{ship.Cargo} / {ship.Capacity}";
    ShipSpeedText.Text = $"{ship.Speed:0.000} j/d";

    // Pokud je loď  právě v přesunu, zobrazí trasu a dopočítá zbývající dny (ETA)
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
    // Jinak je loď zakotvena
    else
    {
        ShipStateText.Text = ship.IsLoading ? "Zakotveno (nakládka)" : "Zakotveno (vykládka)";
        ShipRouteText.Text = ship.CurrentBody?.Name ?? "—";
        ShipEtaText.Text = "—";
    }
}

private void UpdateHintVisibility()
{
    // Pokud není vybraná loď ani těleso, zobrazí nápovědu
    bool anySelected = SimCanvas?.Engine?.SelectedBody != null || SimCanvas?.Engine?.SelectedShip != null;
    HintPanel.IsVisible = !anySelected;
}

private void OnCloseShipDetailClick(object? sender, RoutedEventArgs e)
{
    // Zruší vybranou loď a zavře panel lodi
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