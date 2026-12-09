using FirstSemesterProject.Data_Layer;

namespace VehicleClass;

class Walk : Vehicle{

    private static readonly WalkDefaults Defaults = DefaultValues.Load().Walk;
    
    // constructor for default values
    public Walk() : this(Defaults.AvgSpeed){
    }

    // constructor for user values
    public Walk(double avgSpeed) : base("walk", avgSpeed, 0){     // no emissions and free, so it uses Vehicle's default CalculateCO2 and CalculatePrice
    }
}
