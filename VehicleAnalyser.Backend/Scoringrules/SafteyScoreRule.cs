using VehicleAnalyser.Shared;

namespace VehicleAnalyser.Backend.Scoringrules;

public class SafteyScoreRule: RangeScoreRules {
    public override string Name => "Saftey";

    public SafteyScoreRule(): base(0.0f, 5.0f, true){ }

    public override float GetRawValue(Vehicle v) => v.SafetyRating ?? 0;
}