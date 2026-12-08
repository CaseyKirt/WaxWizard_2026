using WaxWizard_Service.Request;
using Wax_Wizard_Class.Helpers;

namespace Wax_Wizard.Wax_Logic.Commentary
{

    public partial class CommentaryDetails
    {
        public string WindBasedCommentary(int randomComment, WaxServiceRequest request)
        {
            WeatherHelper weatherHelper = new WeatherHelper();

            int windDir = (int)(request._weather.Forecast._periodLimits._upToEventStart._winddirection.EndValue ?? 0);
            int windSpeed = (int)(request._weather.Forecast._periodLimits._upToEventStart._windSpeed.EndValue ?? 0);
            int windGust = (int)(request._weather.Forecast._periodLimits._upToEventStart._windGust.EndValue ?? 0);

            string windComments;

            if (windSpeed < 6)
            {
                windComments = $"Winds look to be calm, they will be out of the {weatherHelper.WindDirectionInWords(windDir)} at {windSpeed} mph. ";
            }
            else
            {
                windComments = $"Winds will be out of the {weatherHelper.WindDirectionInWords(windDir)} at {windSpeed} mph" +
                               (windGust > 0 ? $" and are forecast to gust up to {windGust} mph." : ". ");
            }

            return windComments;
        }

    }
}