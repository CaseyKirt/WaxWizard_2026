using System.Text.Json.Nodes;
using NWS.WebClient;
using Weatherdata.Dataset;
using Weatherdata.Forecast;
using Weatherdata.Station;
using Weatherdata.States;
 
using WaxRequest.Weather;
using Wax_Wizard_Class.WeatherDataService.Model.json;
using WaxRequest;



namespace NWS.WeatherDataService
{
    /// <summary>
    /// Gets weather data from the National Weather Service (api.weather.gov)
    /// 
    /// Forecast calls look into the future
    /// 
    /// Observation calls document the past 
    /// 
    /// Current calls look at right now to 1 hour in the future
    /// 
    /// </summary>
    /// 


    public class WeatherDataService 
    {
        readonly IWebClient webClient;

        public WeatherDataset? _weatherDataset;
        private IList<ObservationProperties>? _observationPeriod;
        private ForecastData? _forecastPeriod;
        // The forecast location's time zone from the NWS points response, e.g. "America/Chicago".
        private string? _timeZoneId;

        public WeatherDataService() : this(new NWS.WebClient.Default.WebClient())
        {
        }

        public WeatherDataService(IWebClient webClient)
        {
            this.webClient = webClient;
            _weatherDataset = new WeatherDataset();
        }

        private async Task<WeatherStation> LocateWeatherStation(double lat, double lng)
        {

            //Get the current list of stations for the given latitude and longitude.
            var redirectResponseText = await webClient.GetAsync($"https://api.weather.gov/points/{lat.ToString("0.####")},{lng.ToString("0.####")}");

            var points = Parse(redirectResponseText);
            _timeZoneId = Text(points["properties"]?["timeZone"]);

            //Get the URL of the observation stations from the response
            var observationStationsUrl = Text(points["properties"]?["observationStations"])
                ?? throw new InvalidDataException("The NWS points response has no observationStations URL.");

            //Load the observation stations URL from the API
            var observationResponseText = await webClient.GetAsync(observationStationsUrl);

            //The station list is a property in the response called "features"; use the first station
            if (Parse(observationResponseText)["features"] is JsonArray stations
                && stations.OfType<JsonObject>().FirstOrDefault() is { } s)
            {
                var coordinates = s["geometry"]?["coordinates"];
                return new WeatherStation
                {
                    Name = Text(s["properties"]?["name"]),
                    StationIdentifier = Text(s["properties"]?["stationIdentifier"]),
                    ElevationInMeters = (decimal)(Number(s["properties"]?["elevation"]?["value"]) ?? 0),
                    Longitude = (decimal)(Number(coordinates?[0]) ?? 0),
                    Latitude = (decimal)(Number(coordinates?[1]) ?? 0),
                };
            }

            throw new Exception("No Station Found");

        }



        /// <summary>
        /// Gets the weather observations for a given latitude and longitude
        /// </summary>
        /// <param name="lat">Latitude</param>
        /// <param name="lng">Longitude</param>
        /// <returns>A ForecastResponse json object containing forecast data for the given latitude and longitude</returns>
        /// "https://api.weather.gov/gridpoints/MPX/95,83/stations"
        /// 
        public async Task<bool> GetObservations(double lat, double lng)
        {
            WeatherStation _weatherStation = await LocateWeatherStation(lat, lng);

            if (_weatherStation != null)
            {
                //https://api.weather.gov/stations/KMIC/observations/

                var observationsText = await webClient.GetAsync($"https://api.weather.gov/stations/{_weatherStation.StationIdentifier}/observations");

                JSONtoClass _mapper = new JSONtoClass(observationsText, _timeZoneId);

                // Send the JSON out to be placed into objects
                _observationPeriod = _mapper.JSONObservationProcessingEngine();

                _weatherDataset!.Observation = _observationPeriod;

            }

            return true;
        }


        /// <summary>
        /// Gets the weather forecast for a given latitude and longitude
        /// Lat & Lon -> API: /points/{point} Returns Grid X & Y & forecastOffice
        /// Grid X&Y -> API: /gridpoints/{forecastOffice}/{x},{y}/forecast Returns a textual forecast for a 2.5km grid area
        /// The property ForecastHourly has the URI built for us
        /// </summary>
        /// <param name="lat">Latitude</param>
        /// <param name="lng">Longitude</param>
        /// <returns>A ForecastResponse containing forecast data for the given latitude and longitude</returns>
        /// https://api.weather.gov/gridpoints/MPX/100,75/forecast/hourly
        public async Task<bool> GetForecast(double lat, double lng)
        {
            //Get the gridpoint information for the given latitude and longitude.
            var redirectResponseText = await webClient.GetAsync($"https://api.weather.gov/points/{lat.ToString("0.####")},{lng.ToString("0.####")}");

            var points = Parse(redirectResponseText);
            var forecastHourly = Text(points["properties"]?["forecastGridData"])
                ?? throw new InvalidDataException("The NWS points response has no forecastGridData URL.");
            _timeZoneId = Text(points["properties"]?["timeZone"]);

            //Load the forecast Url  https://api.weather.gov/gridpoints/MPX/95,83/forecast/hourly
            var forecastResponseText = await webClient.GetAsync(forecastHourly);

            JSONtoClass _mapper = new JSONtoClass(forecastResponseText, _timeZoneId);

            // Send the JSON out to be placed into objects
            _forecastPeriod = _mapper.JSONProcessingEngine();

            _weatherDataset!.Forecast = _forecastPeriod;

            return true;
        }




        private static JsonNode Parse(string json) =>
            JsonNode.Parse(json) ?? throw new InvalidDataException("The NWS response was empty.");

        private static string? Text(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        private static double? Number(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<double>(out var number) ? number : null;

        public double CalculateDistance(double lat1, double long1, double lat2, double long2)
        {
            var d1 = lat1 * (Math.PI / 180.0);
            var num1 =long1 * (Math.PI / 180.0);
            var d2 = lat2 * (Math.PI / 180.0);
            var num2 = long2 * (Math.PI / 180.0) - num1;
          
            var d3 = Math.Pow(Math.Sin((d2 - d1) / 2.0), 2.0) + Math.Cos(d1) * Math.Cos(d2) * Math.Pow(Math.Sin(num2 / 2.0), 2.0);
            return 6376500.0 * (2.0 * Math.Atan2(Math.Sqrt(d3), Math.Sqrt(1.0 - d3)));
        }


    }
  }

        
    