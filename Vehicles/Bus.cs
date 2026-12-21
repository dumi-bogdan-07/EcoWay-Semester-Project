using FirstSemesterProject.Data_Layer;

namespace VehicleClass;

class Bus : Vehicle{
    private static readonly BusDefaults Defaults = DefaultValues.Load().Bus;
    
    public const double CityTripMaxKm = 7;               // max trip length for a city ticket
    public const int PassengersPerBus = 55;              // used to get one person's share of the emissions

    private double CityPrice;
    private double IntercityPrice;

    // constructor for default values
    public Bus() : this(Defaults.AvgSpeed, Defaults.CO2Emission, Defaults.CityPrice, Defaults.IntercityPrice){
    }

    // constructor for user values
    public Bus(double avgSpeed, double CO2Emission, double cityPrice, double intercityPrice) : base("bus", avgSpeed, CO2Emission){
        this.CityPrice = cityPrice;
        this.IntercityPrice = intercityPrice;
    }

    public override void GetUserValues(){
        base.GetUserValues(); // get speed from base class

        // get everything else needed
        CO2Emission = ExceptionHandler.GetDouble($"Enter bus CO2 emission for the whole bus (kg/km, 0-{MaxCO2}):", 0, MaxCO2);
        CityPrice = ExceptionHandler.GetDouble($"Enter city ticket price, for trips up to {CityTripMaxKm} km (DKK, 0-{MaxPrice}):", 0, MaxPrice);
        IntercityPrice = ExceptionHandler.GetDouble($"Enter intercity ticket price, for trips over {CityTripMaxKm} km (DKK, 0-{MaxPrice}):", 0, MaxPrice);
    }

    protected override double CalculateCO2(double km){
        // one passenger's share of the whole bus's emissions
        return km * CO2Emission / PassengersPerBus;
    }

    protected override double CalculatePrice(double km){
        // city ticket for short trips, intercity ticket for longer ones
        if (km <= CityTripMaxKm){
            return CityPrice;
        }
        return IntercityPrice;
    }
}
