using FirstSemesterProject.Data_Layer;

namespace VehicleClass;

class Bike : Vehicle{
    private static readonly BikeDefaults Defaults = DefaultValues.Load().Bike;

    // constructor for default values
    public Bike() : this(Defaults.AvgSpeed){
    }

    // constructor for user values
    public Bike(double avgSpeed) : base("bike", avgSpeed, 0){     // no emissions and free, so it uses Vehicle's default CalculateCO2 and CalculatePrice
    }
}
