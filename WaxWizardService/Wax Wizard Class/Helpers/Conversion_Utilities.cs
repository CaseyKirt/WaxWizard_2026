using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using WaxRequest.Weather;

// Just a bunch of helper functions to convert to US standards

namespace WaxWizard_Service.Helpers
{
    public class Conversion_Utilities
    {
        public DateTime NoTimeZoneDT(string NWSDateTimeFormat)
        {

            DateTime rtnDateTime = new DateTime();

            //2023-01-24T21:00:00+00:00/PT3H  -- Example time input format
            //ISO 8601 standard
            //PT3H = Pacific Time Zone
            //3H = 3 hour timeframe

            CultureInfo culture = CultureInfo.InvariantCulture;

            NWSDateTimeFormat = NWSDateTimeFormat.Substring(0, 19);

            rtnDateTime = DateTime.Parse(NWSDateTimeFormat, culture, DateTimeStyles.None);

            return rtnDateTime;
        }
        public DateTime NoTimeZoneJSON(string NWSDateTimeFormat)
        {
            //2023-01-24T21:00:00+00:00/PT3H  -- Example time input format
            //ISO 8601 interval: a start time, then a duration
            //PT3H = a period of 3 hours (not a time zone); see NwsValidTime for full parsing

            DateTime rtnDateTime = new DateTime();
            CultureInfo culture = CultureInfo.InvariantCulture;

            string[] datetimeparts = NWSDateTimeFormat.Split('/');

            NWSDateTimeFormat = datetimeparts[0];

            if (NWSDateTimeFormat.Length < 2)
            { throw new FormatException("Date length is incorrect"); }

            rtnDateTime = DateTime.Parse(NWSDateTimeFormat, culture, DateTimeStyles.None);

            return rtnDateTime;
        }

        public String NoTimeZoneStr(string NWSDateTimeFormat)
        {

            DateTime rtnDateTime = new DateTime();

            //2023-01-24T21:00:00+00:00/PT3H  -- Example time input format
            //ISO 8601 standard
            //PT3H = Pacific Time Zone
            //3H = 3 hour timeframe

            CultureInfo culture = CultureInfo.InvariantCulture;

            NWSDateTimeFormat = NWSDateTimeFormat.Substring(0, 19);

            rtnDateTime = DateTime.Parse(NWSDateTimeFormat, culture, DateTimeStyles.None);

            return rtnDateTime.ToString();
        }

        public DateTime NoTimeZone(DateTimeOffset _datetime)
        {

            DateTime rtnDateTime = new DateTime();

            //2023-01-24T21:00:00+00:00/PT3H  -- Example time input format
            //ISO 8601 standard
            //PT3H = Pacific Time Zone
            //3H = 3 hour timeframe

            CultureInfo culture = CultureInfo.InvariantCulture;

            //NWSDateTimeFormat = NWSDateTimeFormat.Substring(0, 19);
            rtnDateTime = _datetime.LocalDateTime;

            // rtnDateTime = DateTime.Parse(_datetime.UtcDateTime, culture, DateTimeStyles.None);

            return rtnDateTime;
        }

        public DateTime NoTimeZone(DateTime _datetime)
        {

            DateTime rtnDateTime = new DateTime();

            //2023-01-24T21:00:00+00:00/PT3H  -- Example time input format
            //ISO 8601 standard
            //PT3H = Pacific Time Zone
            //3H = 3 hour timeframe

            CultureInfo culture = CultureInfo.InvariantCulture;

            //NWSDateTimeFormat = NWSDateTimeFormat.Substring(0, 19);
            rtnDateTime = _datetime;

            // rtnDateTime = DateTime.Parse(_datetime.UtcDateTime, culture, DateTimeStyles.None);

            return rtnDateTime;
        }

        static bool IsDefaultTime(DateTime dateTime)
        {
            return dateTime.Hour == 0 && dateTime.Minute == 0 && dateTime.Second == 0 && dateTime.Millisecond == 0;
        }


        public Int32 ConvertCelsiusToFahrenheit(double? celsius)
        {
            if (celsius != null)
            {
                // Convert first, then round: casting before multiplying lost up to ~2°F.
                return (Int32)Math.Round(celsius.Value * 9 / 5 + 32, MidpointRounding.AwayFromZero);
            }
            return 0;
        }

        /// <summary>Celsius to Fahrenheit, keeping one decimal place.</summary>
        public double ConvertCelsiusToFahrenheitD(double celsius) => Math.Round(celsius * 9 / 5 + 32, 1);

        public decimal ConvertMetersPerSecondToMilesPerHour(decimal speed)
        {
            return speed * 2.23694m;
        }

        public decimal ConvertKilometersPerHourToMilesPerHour(decimal speed)
        {
            return speed / 1.609m;
        }

        public double? ConvertKilometersPerHourToMilesPerHourD(double? speed)
        {
            decimal? _localdecimal = ((decimal?)speed);

            _localdecimal = Math.Round((_localdecimal ?? 0) / 1.609m, 2);

            return (double)_localdecimal;
        }

        public decimal ConvertMetersToFeet(decimal meters)
        {
            //return a rounded number to the nearest foot
            return Math.Round(meters * 3.28084m, 0);
        }

        public decimal ConvertCentemetersToInches(decimal cm)
        {
            return cm / 2.54m;
        }


        public decimal ConvertMillimetersToInches(decimal mm)
        {
            return mm / 25.4m;
        }


        public double? ConvertMillimetersToInchesD(double? mm)
        {
            return mm / (double)25.4m;
        }

        public int TripletRandomizer()
        {
            int[] _randomoptions = { 1, 2, 3 };

            Random rand = new Random();

            // Get a random index between 1 and 4 (inclusive)
            int randomIndex = rand.Next(1, _randomoptions.Length);

            // Return the randomly selected option
            return _randomoptions[randomIndex];
        }

        public PrecipitationPeriod TimeToPeriod(TimeOnly _time)
        {
            TimeOnly _zero = new TimeOnly(0, 0, 0);
            TimeOnly _four = new TimeOnly(4, 0, 0);
            TimeOnly _nine = new TimeOnly(9, 0, 0);
            TimeOnly _fourteen = new TimeOnly(14, 0, 0);
            TimeOnly _nineteen = new TimeOnly(19, 0, 0);

            if (_time >= _zero && _time < _four)
            { return PrecipitationPeriod.P0P3; }

            else if (_time >= _four && _time < _nine)
            { return PrecipitationPeriod.P4P8; }

            else if (_time >= _nine && _time < _fourteen)
            { return PrecipitationPeriod.P9P13; }

            else if (_time >= _fourteen && _time < _nineteen)
            { return PrecipitationPeriod.P14P18; }

            else
            { return PrecipitationPeriod.P19P23; };

        }


        public double ConvertKPHToMPH(double speed)
        {
            return speed / (double)1.609m;
        }

    }
}

