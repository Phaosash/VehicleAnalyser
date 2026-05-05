using VehicleAnalyser.Shared;

namespace VehicleAnalyser.Backend;

public class MatrixManager {
    private const float ErrorCode = -1.0f;


    //  This method is used to get the raw score of the vehicle based on its price.
    //  The cheaper the price teh higher the score.
    public float GetVehiclePriceScore (VehiclePricePoints suppliedPricePoint){
        return suppliedPricePoint switch {
            VehiclePricePoints.None => -1,
            VehiclePricePoints.UnderTwentyfiveThousand => 10,
            VehiclePricePoints.TwentyfiveToThirtyThousand => 9,
            VehiclePricePoints.ThirtyToThirtyfiveThousand => 8,
            VehiclePricePoints.ThirtyfiveToFortyThousand => 7,
            VehiclePricePoints.FortyToFortyfiveThousand => 6,
            VehiclePricePoints.FortyfiveToFiftyThousand => 5,
            VehiclePricePoints.FiftyToSixtyThousand => 4,
            VehiclePricePoints.OverSixtyThousand => 3,
            _ => ErrorCode,
        };
    }

    //  This method uses a non-linear inverse curve to assign a score based on the vehicles fuel efficiency.
    //  The lower the supplied efficieny value the higher the score.
    public float GetVehicleFuelEfficiencyScore (float suppliedFuelEconomy){      
        if (suppliedFuelEconomy < 0){
            return ErrorCode;
        }

        try {
            suppliedFuelEconomy = MathF.Max(0.1f, suppliedFuelEconomy);

            float sensitivity = 0.45f;

            float fuelScore = 10.0f / (1.0f + (suppliedFuelEconomy * sensitivity));

            return Math.Clamp(fuelScore, 1.0f, 10.0f);
        } catch {
            return ErrorCode;
        }
    }
}