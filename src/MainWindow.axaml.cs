using System;
using System.IO;
using Avalonia.Controls;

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
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Chyba při načítání scénáře: {ex.Message}");
    }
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