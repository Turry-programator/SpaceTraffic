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
        engine.SimStepCompleted += () =>
        {
            if (SimCanvas.Engine?.SelectedBody != null)
            {
                WarehouseChart.UpdateData(SimCanvas.Engine.SelectedBodyHistory);
            }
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
}

private void UpdateBodyChartUI()
{
    var engine = SimCanvas?.Engine;
    if (engine?.SelectedBody == null)
    {
        BodyChartPanel.IsVisible = false;
        HintPanel.IsVisible = true;
        return;
    }

    HintPanel.IsVisible = false;
    BodyChartPanel.IsVisible = true;
    BodyChartTitle.Text = $"Sklad: {engine.SelectedBody.Name} (max {engine.SelectedBody.WarehouseCapacity})";
    WarehouseChart.UpdateData(engine.SelectedBodyHistory);
}

private void OnCloseBodyChartClick(object? sender, RoutedEventArgs e)
{
    SimCanvas?.Engine?.SelectBody(null);
    SimCanvas?.InvalidateVisual();
    UpdateBodyChartUI();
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