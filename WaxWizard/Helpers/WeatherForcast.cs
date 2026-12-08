using NWS.Model;
using System.Threading.Tasks;
using WaxWizard.ViewModels;


namespace WaxWizard.Helpers
{
    public class WeatherForecast
    {

        private NWS.WeatherDataService.WeatherDataService _WeatherServiceAPI;
        
        public WeatherForecast()
        {
            _WeatherServiceAPI = new NWS.WeatherDataService.WeatherDataService();
        }

        public async Task<NWSDataRoot>GetHourlyForecast(LocationViewModel _location)
        {

            // Connect NWS and return a series of weather values
            NWSDataRoot _forecastHourly = await _WeatherServiceAPI.GetForecastHourlyAsync(_location.Latitude, _location.Longitude);
            
            return _forecastHourly;

        }

        public async Task<CurrentConditionsResponse> GetCurrentConditions(LocationViewModel _location)
        {
            // Connect to NWS and return a single period of weather
            CurrentConditionsResponse _currentConditions = await _WeatherServiceAPI.GetCurrentConditionsAsync(_location.Latitude, _location.Longitude);

            return _currentConditions;

        }

    }
}
