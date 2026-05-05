namespace VehicleAnalyser.Backend;

public class FinalScoreCalculator (Dictionary<string, float> statWeights){
    private readonly Dictionary<string, float> _weights = statWeights;

    public float Calculate (Dictionary<string, float> scores){
        float total = 0.0f;
        float weightSum = 0.0f;

        foreach(var kvp in _weights){
            if (!scores.ContainsKey(kvp.Key)){
                continue;
            }

            total += scores[kvp.Key] * kvp.Value;
            weightSum += kvp.Value;
        }

        return weightSum == 0 ? 0 : total / weightSum;
    }
}