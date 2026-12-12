using System;
using System.Collections.Generic;
using System.Linq;
using SpaceTraffic.Models;

namespace SpaceTraffic.Services;

public readonly record struct WarehouseSample(
    DateTime Date, 
    int Warehouse,
    long TotalProduced,
    long TotalDelivered,
    long TotalShipped
);

public class SimulationEngine
{
    public Scenario Scenario { get; private set; }
    public DateTime CurrentSimTime { get; private set; } = new DateTime(2026, 9, 21);
    
    public double TotalElapsedDays { get; private set; } = 0.0;
    public double TimeScale { get; set; } = 1.0;         
    public bool IsPaused { get; set; } = false;                 
    
    private double _targetSimDays = 0.0;
    private int _completedSimDays = 0; 
    private readonly Random _random = new();
    
    public Ship? SelectedShip { get; private set; }
    public Body? SelectedBody { get; private set; }
    private readonly Dictionary<Body, List<WarehouseSample>> _bodyHistories = new();
    
    // Mřížka pro teplotní heat mapu provozu
    public int GridCols { get; } = 60;
    public int GridRows { get; } = 60;
    public double GridHalfSize { get; private set; }
    public int[,] TrafficGrid { get; private set; }
    public int MaxTrafficCount { get; private set; } = 0;

    // Vrací historii skladu pro vybrané těleso
    public IReadOnlyList<WarehouseSample> SelectedBodyHistory =>
        SelectedBody != null && _bodyHistories.TryGetValue(SelectedBody, out var history)
            ? history
            : Array.Empty<WarehouseSample>();

    public event Action? SimStepCompleted;

    // Konstruktor pro načtení celého scénáře
    public SimulationEngine(Scenario scenario)
    {
        Scenario = scenario;

        double maxDist = Scenario.Bodies.Any()
            ? Scenario.Bodies.Max(GetMaxDistanceFromSun)
            : 10.0;
        GridHalfSize = maxDist + 1.5;
        TrafficGrid = new int[GridCols, GridRows];
        
        // Založení historie a uložení počátečního stavu pro všechna tělesa
        foreach (var body in Scenario.Bodies)
        {
            _bodyHistories[body] = new List<WarehouseSample>
            {
                new WarehouseSample(CurrentSimTime, body.Warehouse, 0, 0, 0)
            };
        }

        StepMovementTo(0.0);
    }
    
    // Zavolá se po kliknutí na loď
    public void SelectShip(Ship? ship)
    {
        SelectedShip = ship;
    }
    
    // Zavolá se po kliknutí na těleso
    public void SelectBody(Body? body)
    {
        SelectedBody = body;
    }
    
    private static double GetMaxDistanceFromSun(Body body)
    {
        double total = 0;
        var current = body;
        while (current != null)
        {
            total += current.OrbitRadius;
            current = current.Parent;
        }
        return total;
    }
    
    // Aktualizace pozic i vyhodnocení celých simulačních dnů podle uplynulého času
    public void AdvanceTime(double realDeltaSeconds)
    {
        if (IsPaused || TimeScale <= 0.0) return;

        _targetSimDays += realDeltaSeconds * TimeScale;
        
        // Spustí similační den - tolikrát kolik uběhlo sekund i během záseku
        while (_completedSimDays + 1 <= _targetSimDays)
        {
            _completedSimDays++;
            StepMovementTo(_completedSimDays);
            PerformSimStep();
        }

        // Spustí vykreslovací smyčku
        StepMovementTo(_targetSimDays);
    }
    
    // Aktualizace pozic /*/ Vykreslovací smyčka
    public void StepMovementTo(double targetElapsedDays)
    {
        double deltaDays = targetElapsedDays - TotalElapsedDays;
        if (deltaDays < 0) return;
        
        TotalElapsedDays = targetElapsedDays;

        // Aktualizace pozic všech těles
        foreach (var body in Scenario.Bodies)
        {
            UpdateBodyPosition(body, TotalElapsedDays);
        }

        // Aktualizace pozic lodí
        foreach (var ship in Scenario.Ships)
        {
            if (ship.State == ShipState.Docked && ship.CurrentBody != null)
            {
                ship.X = ship.CurrentBody.X;
                ship.Y = ship.CurrentBody.Y;
            }
            else if (ship.State == ShipState.InTransit)
            {
                ProcessInTransitShip(ship, deltaDays);
            }
        }
    }

    private void UpdateBodyPosition(Body body, double days)
    {
        // Slunce /*/ střed vesmíru/soustavy
        if (body.Parent == null)
        {
            body.X = 0;
            body.Y = 0;
            return;
        }

        // Výpočet úhlu ve stupních a dosazení do body
        double currentAngleDeg = body.InitialAngle + (body.AngularSpeed * days);
        body.CurrentAngle = currentAngleDeg % 360.0;
        
        // Převod na radiány
        double rad = currentAngleDeg * Math.PI / 180.0;

        // Výpočet pozice vůči rodičovskému tělesu
        body.X = body.Parent.X + (body.OrbitRadius * Math.Cos(rad));
        body.Y = body.Parent.Y + (body.OrbitRadius * Math.Sin(rad));
    }

    // Simulační den
    public void PerformSimStep()
    {
        CurrentSimTime = CurrentSimTime.AddDays(1);

        var dailyProduced = new Dictionary<Body, int>();
        var dailyDelivered = new Dictionary<Body, int>();
        var dailyShipped = new Dictionary<Body, int>();
        
        // Generování denní produkce na tělesech
        foreach (var body in Scenario.Bodies)
        {
            dailyProduced[body] = ProcessBodyStep(body);
            dailyDelivered[body] = 0;
            dailyShipped[body] = 0;
        }

        // Zpracování logiky jednotlivých lodí
        foreach (var ship in Scenario.Ships)
        {
            ProcessShipStep(ship, dailyDelivered, dailyShipped);
        }

        // Uložení historie skladů
        foreach (var body in Scenario.Bodies)
        {
            if (_bodyHistories.TryGetValue(body, out var history))
            {
                var last = history[^1];
                history.Add(new WarehouseSample(
                    CurrentSimTime,
                    body.Warehouse,
                    last.TotalProduced + dailyProduced[body],
                    last.TotalDelivered + dailyDelivered[body],
                    last.TotalShipped + dailyShipped[body]
                ));
            }
        }
        SimStepCompleted?.Invoke();
    }

    private int ProcessBodyStep(Body body)
    {
        int produced = _random.Next(body.ProdMin, body.ProdMax + 1);
        int emptySpace = body.WarehouseCapacity - body.Warehouse;

        if (produced < 0 && body.Warehouse < Math.Abs(produced)) produced = -body.Warehouse; 
            
        if (produced > 0 && emptySpace < produced) produced = emptySpace;
                
        body.Warehouse += produced;
        
        return produced;
    }
    
    private void ProcessShipStep(Ship ship, Dictionary<Body, int> dailyDelivered, Dictionary<Body, int> dailyShipped)
    {
        if (ship.State == ShipState.Docked)
        {
            ProcessDockedShip(ship, dailyDelivered, dailyShipped);
        }
    }

    private void ProcessDockedShip(Ship ship, Dictionary<Body, int> dailyDelivered, Dictionary<Body, int> dailyShipped)
    {
        if (ship.CurrentBody == null) return;

        int remainingSpeed = ship.TransferSpeed;
        
        // Nejprve probíhá vykládka
        if (!ship.IsLoading)
        {
            int emptySpace = ship.CurrentBody.WarehouseCapacity - ship.CurrentBody.Warehouse;

            int unloadAmount = Math.Min(remainingSpeed, Math.Min(ship.Cargo, emptySpace));
            
            // Pokud loď nemůže vyložit stejné množství jako transfer speed tak vyloží co může a zbytek naloží
            if (unloadAmount > 0)
            {
                ship.Cargo -= unloadAmount;
                ship.CurrentBody.Warehouse += unloadAmount;
                remainingSpeed -= unloadAmount;
                dailyDelivered[ship.CurrentBody] += unloadAmount;
            }

            if (ship.Cargo == 0 || remainingSpeed > 0)
            {
                ship.IsLoading = true;
            }
            else
            {
                return;
            }
        }

        // Nakládka
        if (ship.IsLoading && remainingSpeed > 0)
        {
            ship.DaysLoading++;

            int spaceLeft = ship.Capacity - ship.Cargo;
            int canTake = Math.Min(spaceLeft, remainingSpeed);
            int actualTaken = Math.Min(canTake, ship.CurrentBody.Warehouse);

            ship.Cargo += actualTaken;
            ship.CurrentBody.Warehouse -= actualTaken;
            remainingSpeed -= actualTaken;
            dailyShipped[ship.CurrentBody] += actualTaken;
        }


        if (ship.IsLoading)
        {
            // Vyhodnocení strategie /*/ Ukončení nakládky
            bool finishLoading = false;

            switch (ship.Strategy)
            {
                case ShipStrategy.FULL:
                    // Odletí pokud je loď plně naložená
                    finishLoading = (ship.Cargo == ship.Capacity);
                    break;

                case ShipStrategy.IMMEDIATE:
                    // Odletí pokud je loď plně naložená nebo tento den nebyla schopná naložit max. množství
                    if (ship.Cargo == ship.Capacity || remainingSpeed > 0)
                    {
                        finishLoading = true;
                    }
                    break;

                case ShipStrategy.MAX_LOADTIME:
                    // Odletí pokud je loď plně naložená nebo dosáhla maximálního počtu dní nakládání
                    if (ship.Cargo == ship.Capacity || ship.DaysLoading > ship.MaxLoadTime)
                    {
                        finishLoading = true;
                    }
                    break;
            }
            
            // Pokud nakládka skončila a loď má alespoň nějaký náklad (nebo se rozhodla odletět)
            if (finishLoading)
            {
                SelectNextDestinationAndStart(ship);
            }
        }
    }

    private void SelectNextDestinationAndStart(Ship ship)
    {
        if (ship.CurrentBody == null) return;

        // Vyhledání destinací z aktuální planetu
        var rules = Scenario.Destinations
            .Where(d => d.Source.Equals(ship.CurrentBody.Name, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!rules.Any()) return;

        double totalProb = rules.Sum(r => r.Probability);
        double roll = _random.NextDouble() * totalProb; // Vylosovaná pravděpodobnost pro destinaci
        double accumulated = 0;

        DestinationRule? selectedRule = null;
        
        // Sčítání pravděpodobností dokud nebude větší než vylosovaná pravděpodobnost
        foreach (var rule in rules)
        {
            accumulated += rule.Probability;
            if (roll <= accumulated)
            {
                selectedRule = rule;
                break;
            }
        }

        if (selectedRule != null)
        {
            var targetBody = Scenario.Bodies.FirstOrDefault(b => b.Name.Equals(selectedRule.Destination, StringComparison.OrdinalIgnoreCase));
            if (targetBody != null)
            {
                ship.OriginBodyName = ship.CurrentBody.Name;
                ship.FlownPath.Clear();
                ship.FlownPath.Add((ship.X, ship.Y));

                ship.IsLoading = false;
                ship.TargetBody = targetBody;
                ship.CurrentBody = null;
                ship.State = ShipState.InTransit;
                ship.DaysLoading = 0;
            }
        }
    }

    private void ProcessInTransitShip(Ship ship, double deltaTime)
    {
        if (ship.TargetBody == null) return;

        double oldX = ship.X;
        double oldY = ship.Y;
        
        // Výpočet vzdálenosti k cíli
        double dx = ship.TargetBody.X - ship.X;
        double dy = ship.TargetBody.Y - ship.Y;
        double distance = Math.Sqrt(dx * dx + dy * dy);

        double stepSpeed = ship.Speed * deltaTime;
        
        // Pokud je vzdálenost menší než dolet za deltaTime loď zakotví
        if (distance <= stepSpeed)
        {
            ship.X = ship.TargetBody.X;
            ship.Y = ship.TargetBody.Y;
            RecordShipTraffic(oldX, oldY, ship.X, ship.Y, ship);
            
            ship.CurrentBody = ship.TargetBody;
            ship.TargetBody = null;
            ship.State = ShipState.Docked;
            ship.DaysLoading = 0;
            ship.FlownPath.Clear();
        }
        else
        {
            // Posun k cílovému tělesu
            ship.X += (dx / distance) * stepSpeed;
            ship.Y += (dy / distance) * stepSpeed;
            RecordShipTraffic(oldX, oldY, ship.X, ship.Y, ship);
            
            // Přidá bod do uletěné křivky, pokud se loď posunula alespoň o 0.02 jednotky
            if (ship.FlownPath.Count == 0)
            {
                ship.FlownPath.Add((ship.X, ship.Y));
            }
            else
            {
                var last = ship.FlownPath[^1];
                double segDist = Math.Sqrt((ship.X - last.X) * (ship.X - last.X) + (ship.Y - last.Y) * (ship.Y - last.Y));
                if (segDist >= 0.02)
                {
                    ship.FlownPath.Add((ship.X, ship.Y));
                }
            }
        }
    }
    
    private void RecordShipTraffic(double x1, double y1, double x2, double y2, Ship ship)
    {
        double cellSize = (2.0 * GridHalfSize) / GridCols;
        double dist = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
        
        // Ošetření aby loď při záseku nepřeskočinla nějakou buňku
        int steps = Math.Max(1, (int)Math.Ceiling(dist / (cellSize * 0.5)));

        for (int i = 0; i <= steps; i++)
        {
            double t = (double)i / steps;
            double x = x1 + (x2 - x1) * t;
            double y = y1 + (y2 - y1) * t;

            // Převod souřadnic do indexu mřížky
            int col = (int)Math.Floor((x + GridHalfSize) / cellSize);
            int row = (int)Math.Floor((y + GridHalfSize) / cellSize);

            // Pokud je loď mimo mřížku -> vynulujeme poslední buňku
            if (col < 0 || col >= GridCols || row < 0 || row >= GridRows)
            {
                ship.LastGridCell = null;
                continue;
            }
            
            var currentCell = (col, row);
            
            // Započte průlet buňkou, pokud je aktuální buňka jiná než poslední navštívená
            if (ship.LastGridCell != currentCell)
            {
                ship.LastGridCell = currentCell;

                int newCount = ++TrafficGrid[col, row];
                if (newCount > MaxTrafficCount)
                {
                    MaxTrafficCount = newCount;
                }
            }
        }
    }
}