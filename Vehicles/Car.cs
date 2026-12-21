using FirstSemesterProject.Data_Layer;

namespace VehicleClass;

class Car : Vehicle{
    private static readonly CarDefaults Defaults = DefaultValues.Load().Car;

    // public because the GUI validates against them
    public const double MinConsumption = 1;         // km/L, also prevents dividing by zero
    public const double MaxConsumption = 100;      // km/L

    private double AverageGasPrice;
    private double AverageConsumption;

    // constructor for default values
    public Car() : this(Defaults.AvgSpeed, Defaults.CO2Emission, Defaults.AverageConsumption, Defaults.AverageGasPrice){
    }

    // constructor for user values
    public Car(double avgSpeed, double CO2Emission, double averageConsumption, double averageGasPrice) : base("car", avgSpeed, CO2Emission){
        this.AverageGasPrice = averageGasPrice;
        this.AverageConsumption = averageConsumption;
    }

    public override void GetUserValues(){
        base.GetUserValues(); // get speed from base class

        // get everything else needed
        CO2Emission = ExceptionHandler.GetDouble($"Enter car CO2 emission (kg/km, 0-{MaxCO2}):", 0, MaxCO2);
        AverageConsumption = ExceptionHandler.GetDouble($"Enter car consumption (km/L, {MinConsumption}-{MaxConsumption}):", MinConsumption, MaxConsumption);
        AverageGasPrice = ExceptionHandler.GetDouble($"Enter gas price (DKK/L, 0-{MaxPrice}):", 0, MaxPrice);
    }

    protected override double CalculateCO2(double km){
        return km * CO2Emission;
    }

    protected override double CalculatePrice(double km){
        return km / AverageConsumption * AverageGasPrice;
    }
}
