using VehicleAnalyser.Shared;

namespace VehicleAnalyser.Backend.Interfaces;

public interface IScoringRule {
    string Name { get; }
    float Calculate(Vehicle vehicle);
}