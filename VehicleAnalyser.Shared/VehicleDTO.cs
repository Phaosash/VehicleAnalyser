namespace VehicleAnalyser.Shared;

public struct VehicleDTO {
    public string VehicleBrand {get; set;}
    public string VehicleModel {get; set;}
    public string VehicleVariant {get; set;}
    public VehicleTypes VehicleMarketSegment {get; set;}
    public float VehiclePrice {get; set;}
    public VehiclePricePoints VehiclePriceCategory {get; set;}
    public float VehicleFuelConsumption {get; set;}
    public float VehicleInsuranceEstimate {get; set;}
    public float VehicleRegistrationEsitmate {get; set;}
    public SafteyRating VehicleSafteyRating {get; set;}
    public bool IsSafteyRated {get; set;}
    public MatrixScores VehicleRatings {get; set;}
}