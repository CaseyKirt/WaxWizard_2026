using Weatherdata.Forecast;

using Weatherdata.Current;

namespace Weatherdata.Dataset
{
    /// <summary> Weather Response
    /// 
    /// An object that contains all of the weather data both past and present for a National
    /// Weather service reporting station.
    /// 
    /// All responses are in C
    /// Documentation   : 
    /// Request URL     : 
    /// Schema          : 
    /// 
    /// </summary>
    /// 
    public class WeatherDataset

    {
        public WeatherDataset()
        {
           
            Observation = new List<ObservationProperties>();
            Forecast = new ForecastData();

        }

        public IList<ObservationProperties> Observation { get; set; }

        public ObservationProperties EventStart { get; set; } = new ObservationProperties();
          
        public ForecastData Forecast { get; set; }

    }



}
