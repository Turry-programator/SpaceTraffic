using System.Collections.Generic;

namespace SpaceTraffic.Models;

// Strategie nakládání
public enum ShipStrategy
{
    FULL,
    IMMEDIATE,
    MAX_LOADTIME
}

// Stav lodi
public enum ShipState
{
    Docked,
    InTransit
}

// Vizuální typ loďi
public enum ShipVisualType
{
    FastLight,
    Normal,
    HeavyCargo
}

// Třída pro dopravní lodě
public class Ship
{
    public string Name { get; set; } = string.Empty; // Název lodě
    public double Speed { get; set; } // Rychlost lodě
    public string StartBodyName { get; set; } = string.Empty; // Název tělesa na kterém je na počátku zakotvená
    public int Capacity { get; set; } // Kapacita lodě
    public int TransferSpeed { get; set; } // Rychlost nakládání/vykládání lodě
    public ShipStrategy Strategy { get; set; } // Strategie nakládání
    public int MaxLoadTime { get; set; } // Maximální doba nakládání
    
    public ShipState State { get; set; } = ShipState.Docked; // Stav lodi
    public Body? CurrentBody { get; set; } // Aktuální těleso na kterém probíhá nakládání - pokud loď letí je to Null
    public Body? TargetBody { get; set; } // Cílové těleso kde proběhne vykládka - uloží se po vzletu lodi do té doby je to Null
    public int Cargo { get; set; } = 0; // Aktuální počet naložených jednotek nákladu 
    
    public ShipVisualType VisualType { get; set; } 
    
    public int DaysLoading { get; set; } = 0; // Počítadlo kolik dní v kuse nakládá
    public bool IsLoading { get; set; } = false; // true = nakládka (šipka nahoru), false = vykládka (šipka dolů)

    public (int Col, int Row)? LastGridCell { get; set; } // Poslední navštívená buňka
    public string? OriginBodyName { get; set; } // Název tělesa, odkud loď odletěla
    public List<(double X, double Y)> FlownPath { get; } = new(); // Body již uletěné trajektorie
    public double X { get; set; } // Aktuální pozice X
    public double Y { get; set; } // Aktuální pozice Y
}