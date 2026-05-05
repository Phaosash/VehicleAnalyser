namespace VehicleAnalyser.Shared;

public enum VehicleTypes {
    Unkown = 0,

    //  Passenger Car Types
    LightCar,   //  Nissan Micra
    SmallCar,   //  Honda Jazz
    MediumCar,  //  Camry
    LargeCar,   //  Commodore

    //  SUVs
    SmallSUV,   //  Kona
    MediumSUV,  //  CX-5
    LargeSUV,   //  Pajero

    //  Commercial / Utility
    Ute,
    Van,
    PeopleMover,

    //  Performance / Niche
    SportsCar,
    MuscleCar,
}