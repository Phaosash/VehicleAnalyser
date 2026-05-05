using VehicleAnalyser.Shared;

namespace VehicleAnalyser.Backend.Scoringrules;

public class FuelScoreRule: RangeScoreRules {
    public override string Name => "Fuel";

    public FuelScoreRule(): base(3.0f, 20.0f, false){ }

    public override float GetRawValue (Vehicle v) => v.FuelConsumption;
}