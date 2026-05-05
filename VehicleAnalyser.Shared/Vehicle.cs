namespace VehicleAnalyser.Shared;

public class Vehicle {
    public string Name { get; set; } = string.Empty;
    public string Variant { get; set; } = string.Empty;
    public string Segment { get; set; } = string.Empty;

    public float Price { get; set; }
    public float FuelConsumption { get; set; }

    public float Insurance { get; set; }
    public float Rego { get; set; }

    public float? SafetyRating { get; set; }
}