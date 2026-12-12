namespace SpaceTraffic.Models;

// Typ tělesa
public enum BodyType
{
    Star,
    Planet,
    Moon,
    Asteroid
}

// Třída pro vesmírná tělesa
public class Body
{
    public string Name { get; set; } = string.Empty; // Název tělesa
    public BodyType Type { get; set; } // Typ tělesa
    public double Size { get; set; } // Velikost tělesa
    public int RandomBodyType { get; set; } // Náhodné číslo pro planety co nemají vlastní grafický model a asteroidy, aby byli rozdílně barevné
    
    public string ParentName { get; set; } = string.Empty; // Jmeno mateřského tělesa
    public Body? Parent { get; set; } // Odkaz na mateřské těleso
    
    public double OrbitRadius { get; set; } // Poloměr oběžné dráhy
    public double InitialAngle { get; set; } // Počáteční fázový úhel
    public double AngularSpeed { get; set; } // Úhlová rychlost za 1 den
    
    public int Warehouse { get; set; } // Sklad na tělese
    public int ProdMin { get; set; } // Minimální produkce surovin
    public int ProdMax { get; set; } // Maximalní produkce surovin
    public int WarehouseCapacity { get; set; } // maximální kapacita skladu

    public double CurrentAngle { get; set; } // Současný úhel
    public double X { get; set; } // Současná pozice X
    public double Y { get; set; } // Současná pozice Y
}