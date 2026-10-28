using System;
using System.Collections.Generic;
using System.Linq;
using SpaceTraffic.Models;

namespace SpaceTraffic.Services;

public class SimulationEngine
{
    public Scenario Scenario { get; private set; }
    public DateTime CurrentSimTime { get; private set; } = new DateTime(2026, 9, 21);
    
    public double TotalElapsedDays { get; private set; } = 0.0; // Počítadlo uplynulých dnů
    private readonly Random _random = new();

    // Konstruktor pro načtení celého scénáře
    public SimulationEngine(Scenario scenario)
    {
        Scenario = scenario;
        UpdatePositions(0.0);
    }

    // Aktualizace pozic /*/ Vykreslovací smyčka
    public void UpdatePositions(double elapsedDays)
    {
        double deltaDays = elapsedDays - TotalElapsedDays;
        TotalElapsedDays = elapsedDays;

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

        // Generování denní produkce na tělesech
        foreach (var body in Scenario.Bodies)
        {
            ProcessBodyStep(body);
        }

        // Zpracování logiky jednotlivých lodí
        foreach (var ship in Scenario.Ships)
        {
            ProcessShipStep(ship);
        }
    }

    private void ProcessBodyStep(Body body)
    {
        int produced = _random.Next(body.ProdMin, body.ProdMax + 1);
        int emptySpace = body.WarehouseCapacity - body.Warehouse;

        if (produced < 0 && body.Warehouse < Math.Abs(produced)) produced = -body.Warehouse; 
            
        if (produced > 0 && emptySpace < produced) produced = emptySpace;
                
        body.Warehouse += produced;    
    }
    
    private void ProcessShipStep(Ship ship)
    {
        if (ship.State == ShipState.Docked)
        {
            ProcessDockedShip(ship);
        }
    }

    private void ProcessDockedShip(Ship ship)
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
            ship.CurrentBody = ship.TargetBody;
            ship.TargetBody = null;
            ship.State = ShipState.Docked;
            ship.DaysLoading = 0;
        }
        else
        {
            // Posun k cílovému tělesu
            ship.X += (dx / distance) * stepSpeed;
            ship.Y += (dy / distance) * stepSpeed;
        }
    }
}