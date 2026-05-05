using VehicleAnalyser.Backend.Interfaces;
using VehicleAnalyser.Shared;

namespace VehicleAnalyser.Backend;

internal class ScoringEngine (List<IScoringRule> scoringRules){
    private readonly List<IScoringRule> _rules = scoringRules;

    public Dictionary<string, float> Score(Vehicle vehicle){
        return _rules.ToDictionary(r => r.Name, r => r.Calculate(vehicle));
    }
}