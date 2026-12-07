using System.Text.Json;
using System.IO;

namespace Transport.Data{
    public class VehicleDefaultsDto{
        public double AvgSpeed { get; private set; }
        public double CO2Emission { get; private set; }
        public double AverageConsumption { get; private set; }
        public double AverageGasPrice { get; private set; }
        public double CityPrice { get; private set; }
        public double IntercityPrice { get; private set; }
        public double TripPrice { get; private set; }
    }
    public class VehicleRepository{
        private const string FilePath = "DefaultValues.json";

        public Dictionary<string, VehicleDefaultsDto> LoadDefaults(){
            if(!File.Exists(FilePath)){
                throw new FileNotFoundException($"The default values file {FilePath} was not found.");  
            }

            string jsonString = File.ReadAllText(FilePath);

            var options = new JsonSerializerOptions{PropertyNameCaseInsensitive = true};
            return JsonSerializer.Deserialize<Dictionary<string, VehicleDefaultsDto>>(jsonString, options)
                    ?? new Dictionary<string, VehicleDefaultsDto>();
        }
    }
}