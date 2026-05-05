using VehicleAnalyser.Backend.Interfaces;
using VehicleAnalyser.Shared;

namespace VehicleAnalyser.Backend.Scoringrules;

public abstract class RangeScoreRules(float min, float max, bool isHigherBetter) : IScoringRule {
    public abstract string Name { get; }

    protected float Min = min;
    protected float Max = max;
    protected bool HigherIsBetter = isHigherBetter;

    public abstract float GetRawValue(Vehicle v);

    public float Calculate (Vehicle vehicle){
        float value = Math.Clamp(GetRawValue(vehicle), Min, Max);

        float t = (value - Min) / (Max - Min);

        return HigherIsBetter ? 1.0f + t * 9.0f : 10.0f - t * 9.0f;
    }
}
