namespace FirstSemesterProject.Graphical_User_Interface;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using VehicleClass;

public class TransportOption
{
    public string Name { get; set; }
    public string Duration { get; set; }
    public string CO2 { get; set; }
    public string Price { get; set; }
}

public partial class ResultsWindow : Window
{
    public ObservableCollection<TransportOption> TransportOptions { get; set; }
    public string BestOptionName { get; set; }
    public string SelectedPriority { get; set; }

    public ResultsWindow(List<Vehicle> vehicles, Vehicle best, string filter)
    {
        InitializeComponent();

        BestOptionName = char.ToUpper(best.Name[0]) + best.Name.Substring(1);
        SelectedPriority = filter;

        TransportOptions = new ObservableCollection<TransportOption>();

        foreach (Vehicle v in vehicles)
        {
            TransportOptions.Add(new TransportOption
            {
                Name = char.ToUpper(v.Name[0]) + v.Name.Substring(1),
                Duration = FormatTime(v.Time),
                CO2 = $"{v.TotalCO2Emission:0.00} kg CO₂",
                Price = $"{v.TripPrice:0.00} DKK"
            });
        }

        DataContext = this;
    }

    private static string FormatTime(double hours)
    {
        int totalMinutes = (int)Math.Round(hours * 60);
        int h = totalMinutes / 60;
        int m = totalMinutes % 60;

        return h > 0 ? $"{h}h {m} mins" : $"{m} mins";
    }

    private void CloseResults_Button(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
