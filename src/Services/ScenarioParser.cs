using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SpaceTraffic.Models;

namespace SpaceTraffic.Services;

public class Scenario
{
    public List<Body> Bodies { get; set; } = new();
    public List<DestinationRule> Destinations { get; set; } = new();
    public List<Ship> Ships { get; set; } = new();

    public void LinkReferences()
    {
        var bodyDict = Bodies.ToDictionary(b => b.Name, StringComparer.OrdinalIgnoreCase);
        
        // Přidělení mateřského tělesa podle názvu
        foreach (var body in Bodies)
        {
            if (!string.IsNullOrEmpty(body.ParentName) && bodyDict.TryGetValue(body.ParentName, out var parent))
            {
                body.Parent = parent;
            }
        }
        
        // Přidělení startovacího tělesa podle názvu
        foreach (var ship in Ships)
        {
            if (bodyDict.TryGetValue(ship.StartBodyName, out var startBody))
            {
                ship.CurrentBody = startBody;
                ship.X = startBody.X;
                ship.Y = startBody.Y;
            }
        }
    }
}

public static class ScenarioParser
{
    public static Scenario Parse(string filePath)
    {
        var scenario = new Scenario();
        string currentSection = string.Empty;

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Soubor scénáře nebyl nalezen: {filePath}");
        }

        foreach (var rawLine in File.ReadLines(filePath))
        {
            var line = rawLine.Trim();

            // Přeskočení prázdných řádek nebo komentářů
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                continue;

            // Načtení sekce
            if (line.StartsWith("[") && line.EndsWith("]"))
            {
                currentSection = line.Substring(1, line.Length - 2).Trim().ToUpper();
                continue;
            }

            // Načtení částí dat jednoho objektu
            var parts = line.Split(new[] { ' ', '\t', '|' }, StringSplitOptions.RemoveEmptyEntries);

            switch (currentSection)
            {
                case "BODIES":
                    // Uložení Tělesa
                    scenario.Bodies.Add(new Body
                    {
                        Name = parts[0],
                        Type = Enum.Parse<BodyType>(parts[1], ignoreCase: true),
                        Size = double.Parse(parts[2], CultureInfo.InvariantCulture),
                        ParentName = (parts[3] == "-" || parts[3] == "0") ? string.Empty : parts[3],
                        OrbitRadius = double.Parse(parts[4], CultureInfo.InvariantCulture),
                        InitialAngle = double.Parse(parts[5], CultureInfo.InvariantCulture),
                        AngularSpeed = double.Parse(parts[6], CultureInfo.InvariantCulture),
                        Warehouse = int.Parse(parts[7]),
                        ProdMin = int.Parse(parts[8]),
                        ProdMax = int.Parse(parts[9]),
                        WarehouseCapacity = int.Parse(parts[9]) == 0 ? int.Parse(parts[7]) * 12 : int.Parse(parts[9]) * 365,
                        CurrentAngle = double.Parse(parts[5], CultureInfo.InvariantCulture),
                        RandomBodyType = Random.Shared.Next(0, 7)
                    });
                    break;

                case "DESTINATIONS":
                    // Uložení trasy
                    scenario.Destinations.Add(new DestinationRule
                    {
                        Source = parts[0],
                        Destination = parts[1],
                        Probability = double.Parse(parts[2], CultureInfo.InvariantCulture)
                    });
                    break;

                case "SHIPS":
                    double speed = double.Parse(parts[1], CultureInfo.InvariantCulture);
                    int capacity = int.Parse(parts[3]);

                    // Určení vizuálního typu podle rychlosti a kapacity
                    ShipVisualType visualType =
                        capacity >= 40 && speed <= 0.10 ? ShipVisualType.HeavyCargo :
                        speed >= 0.20 && capacity <= 20 ? ShipVisualType.FastLight :
                        ShipVisualType.Normal;
                    
                    // Uložení lodě
                    scenario.Ships.Add(new Ship
                    {
                        Name = parts[0],
                        Speed = speed,
                        StartBodyName = parts[2],
                        Capacity = capacity,
                        TransferSpeed = int.Parse(parts[4]),
                        Strategy = Enum.Parse<ShipStrategy>(parts[5], ignoreCase: true),
                        MaxLoadTime = parts.Length > 6 ? int.Parse(parts[6]) : 0,
                        VisualType = visualType
                    });
                    break;
            }
        }

        scenario.LinkReferences();
        return scenario;
    }
}