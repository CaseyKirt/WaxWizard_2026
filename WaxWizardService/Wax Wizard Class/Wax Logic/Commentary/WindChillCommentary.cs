using WaxWizard_Service.Request;

namespace Wax_Wizard.Wax_Logic.Commentary
{

    public partial class CommentaryDetails
    {
        public string WindChillCommentary(int randomComment, WaxServiceRequest request)
        {
            int windChill = (int)(request._weather.Forecast._periodLimits._upToEventStart._windchill.EndValue ?? 0);

            if (windChill < -10 && windChill > -100)
            {
                return $"Be prepared for extreme and possibly dangerous wind chill values. Expect to see wind chill temps as low as {windChill} °F.";
            }
            else if (windChill >= -10 && windChill < 10)
            {
                return $"Wind chill values are going to be chilly, expect to see wind chill temps as low as {windChill} °F.";
            }
            else if (windChill >= 10 && windChill < 25)
            {
                return $"Wind chill values are going to be about average wintertime values, expect to see wind chill temps as low as {windChill} °F.";
            }
            else if (windChill >= 25 && windChill < 35)
            {
                return $"Wind chill values are going to be around the freezing mark, with wind chill temps as warm as {windChill} °F.";
            }
            else
            {
                return $"Wind chill value of {windChill} °F.";
            }
        }

    }
}