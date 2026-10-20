namespace SpaceTraffic.Models;

public class DestinationRule
{
    public string Source { get; set; } = string.Empty; // Místo kde proběhla nakládka
    public string Destination { get; set; } = string.Empty; // Místo kde proběhla vykládka
    public double Probability { get; set; } // Šance že si vybere tuto trasu
}