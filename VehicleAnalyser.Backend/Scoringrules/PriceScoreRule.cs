using VehicleAnalyser.Shared;

namespace VehicleAnalyser.Backend.Scoringrules;

public class PriceScoreRule: RangeScoreRules {
    public override string Name => "Price";
    
    public PriceScoreRule(): base(20000f, 60000f, false) { }

    public override float GetRawValue(Vehicle v) => (float)v.Price;
}