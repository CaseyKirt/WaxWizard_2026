using Newtonsoft.Json.Linq;
using NWS.WebClient;
using Weatherdata.Dataset;
using Newtonsoft.Json;
using Weatherdata.Forecast;
 
using Weatherdata.Current;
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

            //Parse the json response
            dynamic json = JObject.Parse(redirectResponseText);
            _timeZoneId = (string?)json.properties.timeZone;

            //Get the URL of the observation stations from the response
            var observationStationsUrl = (string)json.properties.observationStations;

            //Load the observation stations URL from the API
            var observationResponseText = await webClient.GetAsync(observationStationsUrl);

            //Parse the json response
            dynamic json2 = JObject.Parse(observationResponseText);

            //The station list is a property in the response called "features"
            var stations = json2.features;

            //Ensure we have a list of stations
            if (stations != null && (stations?.Count ?? 0) > 0)
            {
                //Loop over the list of stations
                for (int i = 0; i < (stations?.Count ?? 0); i++)
                {
                    var s = stations[i];

                    if (s != null)
                    {
                        //We have a station. Instantiate a WeatherStation object and fill some properties.
                        WeatherStation station = new()
                        {
                            Name = s.properties.name,
                            StationIdentifier = s.properties.stationIdentifier,
                            ElevationInMeters = 0,
                            Latitude = 0,
                            Longitude = 0
                        };

                        if (s.properties.elevation.value != null)
                        {
                            station.ElevationInMeters = s.properties.elevation.value;
                        }

                        if (s.geometry.coordinates[0] != null)
                        {
                            station.Longitude = s.geometry.coordinates[0];
                        }

                        if (s.geometry.coordinates[1] != null)
                        {
                            station.Latitude = s.geometry.coordinates[1];
                        }

                      return station;
                    }

                }

            }

            throw new Exception("No Station Found");

        }



        /// <summary>
        /// Gets the current weather conditions for a given latitude and longitude
        /// </summary>
        /// <param name="lat">Latitude</param>
        /// <param name="lng">Longitude</param>
        /// 		observationStationsUrl	"https://api.weather.gov/gridpoints/MPX/95,83/stations"	string
        /// <returns>A CurrentConditionsResponse containing current weather data conditions.</returns>
        public async Task<bool> GetCurrentConditions(double lat, double lng)
        {
            WeatherStation _weatherStation = await LocateWeatherStation(lat, lng);

            if (_weatherStation != null)
            {
                //Get the current observations for the provided weather station
                var observationsText = await webClient.GetAsync($"https://api.weather.gov/stations/{_weatherStation.StationIdentifier}/observations/latest");


                var currentConditions = CurrentConditions.FromJson(observationsText);
                //  _weatherDataset.CurrentConditions = JsonConvert.DeserializeObject<CurrentConditions>(observationsText);

               // _weatherDataset.CurrentConditions = currentConditions;
            }
   
            return true;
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

                JObject _myobj = JObject.Parse(observationsText);

                JSONtoClass _mapper = new JSONtoClass(_myobj, _timeZoneId);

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

            //Parse the json response
            //dynamic json = JObject.Parse(redirectResponseText);
            dynamic json = JsonConvert.DeserializeObject(redirectResponseText);


            //Get the forecast Url from the response
            //var forecastHourly = (string)json.properties.forecastHourly;
            var forecastHourly = (string)json.properties.forecastGridData;
            _timeZoneId = (string?)json.properties.timeZone;

            //Load the forecast Url  https://api.weather.gov/gridpoints/MPX/95,83/forecast/hourly
            var forecastResponseText = await webClient.GetAsync(forecastHourly);

            JObject _myobj = JObject.Parse(forecastResponseText);

            
            JSONtoClass _mapper = new JSONtoClass(_myobj, _timeZoneId);

            // Send the JSON out to be placed into objects
            _forecastPeriod = _mapper.JSONProcessingEngine();

            _weatherDataset!.Forecast = _forecastPeriod;

            return true;
        }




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

        
    