using WaxWizard_Service.Request;
using Weatherdata.Dataset;
using Wax_Wizard_Class.WeatherDataService;
using Weatherdata.Forecast;


namespace Wax_Wizard_Class.WeatherDataService
{
    public class WeatherForecast
    {

        private NWS.WeatherDataService.WeatherDataService _WeatherServiceAPI;
        private WeatherDataset _myresponse;

        public WeatherForecast()
        {
            _WeatherServiceAPI = new ();
            _myresponse = new();
        }


        /// <summary>
        /// The WaxServiceReuest Object should have Office and Station set by here
        /// </summary>
        /// <param name="_request"></param>
        /// <returns></returns>
        public async Task<WeatherDataset> GetWeather(WaxServiceRequest _request)
        {
           // WeatherDataset _myresponse = new();

            // TODO: Refactor this to use the _request object Office / Station values 
            
            // run the three weather queries
            // place the results into the weather dataset object
            
            double latitude = (double)(_request._location.Latitude ?? throw new Exception("Latitude is null"));
            double longitude = (double)(_request._location.Longitude ?? throw new Exception("Longitude is null"));


            // Determine if we need to look up the weather or use the Debug Data
            if (_request.WXDebug == false)
            {
                await _WeatherServiceAPI.GetForecast(latitude, longitude);

                await _WeatherServiceAPI.GetObservations(latitude, longitude);

                _myresponse = _WeatherServiceAPI._weatherDataset
                    ?? throw new InvalidOperationException("The weather service returned no forecast data.");

                return _myresponse;
            }
            else 
            {
                //debug path, return empty weatherdataset object
                // why is the weatherdataset object empty?

                WeatherDataset _weatherDataset = new();
                ForecastData _forecastdata = new();
                ObservationProperties _observationProperties = new();

                _weatherDataset.Forecast = _forecastdata;

                _weatherDataset.Observation = new List<ObservationProperties> { _observationProperties };
                _myresponse = _weatherDataset;  

                return _myresponse;

            }


        }


    }
}
