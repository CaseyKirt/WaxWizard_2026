using WaxRequest.Weather;

namespace Wax_Wizard_Class.Helpers
{
    public class WeatherHelper
    {
        public String SkyCoverInWords(int SkyCover)
        {
            string _retval = string.Empty;

            switch (SkyCover)
            {
                case (>= 0 and < 10):
                    _retval = "Clear";
                    break;
                case >= 10 and < 30:
                    _retval = "Mostly sunnny";
                    break;
                case >= 30 and < 50:
                    _retval = "Partly clouds";
                    break;
                case >= 50 and < 70:
                    _retval = "Cloudy";
                    break;
                case >= 70 and < 90:
                    _retval = "Mostly cloudy";
                    break;
                case >= 90 and <= 100:
                    _retval = "Solid overcast";
                    break;
            }
            return _retval;
        }


        public String WindDirectionInWords(int WindDirection)
        {
            string _retval = string.Empty;

            switch (WindDirection)
            {
                case >= 350 or < 15:
                    _retval = "North";
                    break;
                case >= 15 and < 45:
                    _retval = "North, North Easterly";
                    break;
                case >= 45 and < 75:
                    _retval = "North Easterly";
                    break;
                case >= 75 and < 105:
                    _retval = "Easterly";
                    break;
                case >= 105 and < 135:
                    _retval = "South Easterly";
                    break;
                case >= 135 and < 165:
                    _retval = "South, South Easterly";
                    break;
                case >= 165 and < 195:
                    _retval = "South";
                    break;
                case >= 195 and < 225:
                    _retval = "South Westerly";
                    break;
                case >= 225 and < 255:
                    _retval = "Westerly, South Westerly";
                    break;
                case >= 255 and < 285:
                    _retval = "Westerly";
                    break;
                case >= 285 and < 315:
                    _retval = "North Westerly";
                    break;
                case >= 315 and < 350:
                    _retval = "North, North Westerly";
                    break;
            }
            return _retval;

        }
 

    }
}