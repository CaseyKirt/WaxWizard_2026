using System.Security.Principal;

namespace WaxWizard.ViewModels
{
    public class EventWeatherForecastViewModel
    {

        public string TempInF { get; set; } = string.Empty;
        public string Humidity { get; set; } = string.Empty;
        public string WindSpeed {  get; set; } = string.Empty;
        public string WindDirection { get; set; } = string.Empty;
        public string CloudCoverage { get; set; } = string.Empty;
        public string SnowFallAmount { get; set; } = string.Empty;
        public string WeatherComments {  get; set; } = string.Empty;

    }
}
