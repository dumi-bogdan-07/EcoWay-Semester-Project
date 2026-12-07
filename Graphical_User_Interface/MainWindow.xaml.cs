namespace FirstSemesterProject.Graphical_User_Interface;

using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FirstSemesterProject.Data_Layer;
using VehicleClass;

public partial class MainWindow : System.Windows.Window
{

    public MainWindow()
    {
        InitializeComponent();
        defaults = DefaultValues.Load();
        DataContext = defaults;
    }
    
    // The averages. Keep them in sync with the gray hints (the Tag="Average: ..." values in the XAML file please 🙏).
    private const double AvgCarCo2 = 120, AvgCarSpeed = 50, AvgCarConsumption = 6.5, AvgCarFuelPrice = 13.50;
    private const double AvgBusCo2 = 70, AvgBusSpeed = 30, AvgBusTicket = 20;
    private const double AvgBikeSpeed = 15, AvgWalkSpeed = 5;
    private DefaultValues defaults;

    // Fires whenever any of the 4 checkboxes is ticked/unticked
    private void Transport_Changed(object sender, RoutedEventArgs e) => UpdateUiState();

    // Fires on every keystroke in the kilometer box
    private void txtDistance_TextChanged(object sender, TextChangedEventArgs e) => UpdateUiState();

    // Valid distance = a number between 1 and 50 (matches the hint in the XAML)
    private bool TryGetDistance(out double km) =>
        double.TryParse(txtDistance.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out km)
        && km >= 1 && km <= 50;

    private void UpdateUiState()
    {
        // These events can fire while InitializeComponent is still building the window
        if (btnCalculate == null || txtSelectionHint == null || txtDistance == null) return;

        int selected = new[] { cbCar, cbBus, cbBike, cbWalk }.Count(c => c.IsChecked == true);
        bool distanceOk = TryGetDistance(out _);

        // max 4 is automatic: there are only 4 boxes
        btnCalculate.IsEnabled = selected >= 2 && distanceOk;

        txtSelectionHint.Text =
            selected < 2   ? "Select at least 2 options" :
            !distanceOk    ? $"{selected} options selected - now enter a distance between 1 and 50 km" :
                             $"{selected} options selected";
    }

    // Empty box or invalid text -> use the average, simple as
    private bool TryReadValue(TextBox box, double fallback, double min, double max, string fieldName, out double value)
    {
        string text = box.Text.Trim();

        // Empty box -> use the default from the JSON
        if (text == "")
        {
            value = fallback;
            return true;
        }

        // Accept both 5.5 and 5,5
        text = text.Replace(',', '.');

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            MessageBox.Show($"{fieldName}: please enter a valid number.", "Invalid input");
            return false;
        }

        if (value < min || value > max)
        {
            MessageBox.Show($"{fieldName}: please enter a number between {min} and {max}.", "Invalid input");
            return false;
        }

        return true;
    }
    
    private string GetSelectedFilter()
    {
        if (rbFilterCo2?.IsChecked == true) return "co2";
        if (rbFilterCost?.IsChecked == true) return "cost";
        return "time";
    }
    
    private void btnCalculate_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetDistance(out double km)) return;   // km = journey length for all the calculations below
        var vehicles = new List<Vehicle>();

        if (cbCar.IsChecked == true)
        {
            if (!TryReadValue(txtCarCo2, defaults.Car.CO2Emission, 0, Vehicle.MaxCO2, "Car CO₂", out double co2)) return;
            if (!TryReadValue(txtCarSpeed, defaults.Car.AvgSpeed, Vehicle.MinSpeed, Vehicle.MaxSpeed, "Car speed", out double speed)) return;
            if (!TryReadValue(txtCarConsumption, defaults.Car.AverageConsumption, Car.MinConsumption, Car.MaxConsumption, "Car consumption", out double consumption)) return;
            if (!TryReadValue(txtCarFuelPrice, defaults.Car.AverageGasPrice, 0, Vehicle.MaxPrice, "Fuel price", out double fuelPrice)) return;
            
            vehicles.Add(new Car(speed, co2, consumption, fuelPrice));
        }
        if (cbBus.IsChecked == true)
        {
            if (!TryReadValue(txtBusCo2, defaults.Bus.CO2Emission, 0, Vehicle.MaxCO2, "Bus CO₂", out double co2)) return;
            if (!TryReadValue(txtBusSpeed, defaults.Bus.AvgSpeed, Vehicle.MinSpeed, Vehicle.MaxSpeed, "Bus speed", out double speed)) return;
            if (!TryReadValue(txtBusTicket, defaults.Bus.CityPrice, 0, Vehicle.MaxPrice, "Bus ticket price", out double ticket)) return; // city price for now, need to make it either city or intercity based on distance
            
            bool ticketTyped = txtBusTicket.Text.Trim() != "";
            double cityPrice = ticketTyped ? ticket : defaults.Bus.CityPrice;
            double intercityPrice = ticketTyped ? ticket : defaults.Bus.IntercityPrice;
            vehicles.Add(new Bus(speed, co2, cityPrice, intercityPrice));
        }
        if (cbBike.IsChecked == true)
        {
            if (!TryReadValue(txtBikeSpeed, defaults.Bike.AvgSpeed, Vehicle.MinSpeed, Vehicle.MaxSpeed, "Bike speed", out double speed)) return;
            
            vehicles.Add(new Bike(speed));
        }
        if (cbWalk.IsChecked == true)
        {
            if (!TryReadValue(txtWalkSpeed, defaults.Walk.AvgSpeed, Vehicle.MinSpeed, Vehicle.MaxSpeed, "Walking speed", out double speed)) return;
            
            vehicles.Add(new Walk(speed));
        }

        foreach (Vehicle v in vehicles)
        {
            v.Calculate(km);
        }

        string filter = GetSelectedFilter();
        Vehicle best = GetBestVehicle(vehicles, filter);

        string text = "";
        foreach (Vehicle v in vehicles)
        {
            text += $"{v.Name}: {FormatTime(v.Time)} | {v.TotalCO2Emission:0.00} kg CO₂ | {v.TripPrice:0.00} DKK\n";
        }
        text += $"\nBest by {filter}: {best.Name}";
        MessageBox.Show(text, "Results");
    }

        private static string FormatTime(double hours)
        {
            int totalMinutes = (int)Math.Round(hours * 60);
            int h = totalMinutes / 60;
            int m = totalMinutes % 60;
            return h > 0 ? $"{h}h {m} mins" : $"{m} mins";
        }

        private static Vehicle GetBestVehicle(List<Vehicle> vehicles, string filter)
        {
            Vehicle best = vehicles[0];
            foreach (Vehicle v in vehicles)
            {
                switch (filter)
                {
                    case "co2":  if (v.TotalCO2Emission < best.TotalCO2Emission) best = v; break;
                    case "time": if (v.Time < best.Time) best = v; break;
                    case "cost": if (v.TripPrice < best.TripPrice) best = v; break;
                }
        }
        return best;
    }
}