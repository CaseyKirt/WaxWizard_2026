using NWS.WeatherDataService;
using Weatherdata.Dataset;
using WaxWizard_Service.Request;
using WaxWizard_Service.Response;
using Wax_Wizard_Class.WeatherDataService;

namespace Wax_Wizard
{
    public class ServiceEntry
    {
        // Get Event data and populate the object
        // Use Geolocate to generate the Lon & Lat for a City & State
        // Use Lon & Lat to get a station
        // Get Forecast using a Lon & Lat 
        // Get Observation and Current Conditions using a station
        // Process the weather data to produce the Weather Limits / Wax logic
        // Pass Wax Logic to Wax Selection
        // A Wax Recommendation Object is returned

        private WaxServiceRequest? _request;
        
        private WeatherDataService? _weatherDataService; // object to access and receive weather data
        
        private WeatherForecast? _weatherservice; // object to access the weather service
                
        private WeatherDataset? _weatherDataset; // Copy this into the request object
                
        private EventWaxRecResults? _waxrecommendation; // obj to pass back to ui
        
        private SetWaxLogic? _waxselectionlogic; // object to access the weather data processing for wax processing
        
        private Recommendation? _waxrecommendationprocess; // object to access the logic that determines the wax

        public ServiceEntry(WaxServiceRequest _Request)
        {
            // Empty return object with the wax recommendation results
            _waxrecommendation = new EventWaxRecResults();
            // create weather logic object                             
            _waxselectionlogic = new SetWaxLogic();
        }
        
        public async Task<EventWaxRecResults> CreateRecomendation(WaxServiceRequest _Request)
        {
            _request = _Request;

            if (_request.GetWeatherdata == WaxServiceRequest.RetrieveWeatherData.live)
            {

                
                await GetWeather();

                await ProcessWXData();
            }
            else
            {
                // Do we have data to continue

                if (_request.SimulationData == null)
                { throw new Exception("There is no data in the request object"); }
                
            }

            // Create object that contains the wax logic
            _waxrecommendationprocess = new Recommendation(_request);

            // Call the wax rec process and pass in the Object
            _waxrecommendation = _waxrecommendationprocess.SetRecommendation(_request);
                    
            return _waxrecommendation;

        }

        private async Task GetWeather()
        {
            // Set up objects for accessing the weather service
            _weatherDataService = new WeatherDataService();

            // Acces the weather service
            _weatherservice = new WeatherForecast();

            // Go and populate the weather objects in the model
            _weatherDataset = await _weatherservice.GetWeather(
                _request ?? throw new InvalidOperationException("GetWeather called before the request was set."));

            // Pass the weather to the Wax Service Request Object
            _request._weather = _weatherDataset;

        }

        private async Task ProcessWXData()
        {

            // Go and process the weather data so we can set wax selection logic values

            if (_waxselectionlogic != null && _request != null)
                await Task.Run(() => _waxselectionlogic.SetWaxLogicParameters(_request));
        }

    }




}
