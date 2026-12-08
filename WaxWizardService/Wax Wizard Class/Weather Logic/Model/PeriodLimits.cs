namespace WaxRequest.Weather
{
    /// <summary>
    /// Contains values used in logic calculations. 
    /// Logic calculations will need analysis for
    /// 3 days, 2 days, 1 day, Event Day, Event End Hour will use WeatherPeriodLimits
    /// Event Start Hour  will use CurrentWeather
    /// </summary>
    /// <returns>A CurrentConditionsResponse containing current weather data conditions.</returns>
    public class PeriodLimits
    {
        public PeriodLimit _Day3;
        public PeriodLimit _Day2;
        public PeriodLimit _Day1;
        public PeriodLimit _upToEventStart;
        public PeriodLimit _afterEventStart;


        public PeriodLimits()
        {
            _Day3 = new PeriodLimit();
            _Day2 = new PeriodLimit();
            _Day1 = new PeriodLimit();
            _upToEventStart = new PeriodLimit();
            _afterEventStart = new PeriodLimit();
            
        }

        public string SkyCoverInWords(int SkyCoverAtStart)
        {

            switch (SkyCoverAtStart)
            {
                case >= 0 and < 10:
                    return "clear";

                case >= 10 and < 30:
                    return "mostly sunny";

                case >= 30 and < 50:
                    return "partly cloudy";

                case >= 50 and < 70:
                    return "cloudy";

                case >= 70 and < 90:
                    return "mostly cloudy";

                case >= 90 and <= 100:
                    return "overcast";
                default:
                    return "no data";
            }

        }

        public string WindDirectionInWords(int WindDirection)
        {
            if(WindDirection == 0)
            { return "No Wind"; }

            switch (WindDirection)
            {
                case >= 350 or < 15:
                    return "North";
                case >= 15 and < 45:
                    return "North, North East";
                case >= 45 and < 75:
                    return "North East";
                case >= 75 and < 105:
                    return "East";
                case >= 105 and < 135:
                    return "South East";
                case >= 135 and < 165:
                    return "South, South East";
                case >= 165 and < 195:
                    return "South";
                case >= 195 and < 225:
                    return "South West";
                case >= 225 and < 255:
                    return "West, South West";
                case >= 255 and < 285:
                    return "West";
                case >= 285 and < 315:
                    return "North West";
                case >= 315 and < 350:
                    return "North, North West";
                
            }
        }

        public string ChanceInWords(int SkyCover)
        {
            switch (SkyCover)
            {
                case >= 0 and < 30:
                    return "no chance";
                case >= 30 and < 50:
                    return "slight chance";
                case >= 30 and < 60:
                    return "chance";
                case >= 60 and < 80:
                    return "likely";
                case >= 80 and <= 100:
                    return "definie";
                default:
                    return "no data";
            }
        }

        public string PrecipitationIntensityInWords(int PrecipitationIntensity)
        {
            switch (PrecipitationIntensity)
            {
                case >= 0 and < 30:
                    return "no chance";
                case >= 30 and < 50:
                    return "slight chance";
                case >= 30 and < 60:
                    return "chance";
                case >= 60 and < 80:
                    return "likely";
                case >= 80 and <= 100:
                    return "definite";
                default:
                    return "no data";
            }
        }



    }



    public class PeriodLimit
    {

        public Temperature _temperature;
        public Humidity _humidity;
        public WindSpeed _windSpeed;
        public WindGust _windGust;
        public DewPoint _dewPoint;
        public IceAmount _iceamount;
        public ProbabilityOfPrecipitation _probabilityofprecipitation;
        public PrecipitationAmount _precipitationamount;
        public SnowFallAmount _snowfallamount;
        public SkyCover _skycover;
        public WindChillData _windchill;
        public WindDirection _winddirection;

        public PeriodLimit()
        {
            _temperature        = new Temperature();
            _humidity           = new Humidity();
            _windSpeed          = new WindSpeed();
            _windGust           = new WindGust();
            _dewPoint           = new DewPoint(); 
            _iceamount          = new IceAmount();
            _probabilityofprecipitation = new ProbabilityOfPrecipitation();
            _precipitationamount = new PrecipitationAmount();
            _snowfallamount     = new SnowFallAmount();
            _skycover           = new SkyCover();
            _windchill          = new WindChillData();
            _winddirection      = new WindDirection();

        }

    }

    public class Temperature() : PeriodLimitsBase
    {
        //public int? HoursAboveFreezing { get; set; } = 0;
        
     
    }

    public class Humidity() : PeriodLimitsBase
    {
  
        public int? HumidityPeriodsAbove50 { get; set; } = 0;
        public int? HumidityPeriodsAbove75 { get; set; } = 0;
       
    }

    public class WindSpeed() : PeriodLimitsBase
    { 
        public int? WindSpeedAbove20 { get; set; } = 0;
        public int? WindSpeedAbove35 { get; set; } = 0;

        /// <summary>
        /// Count the hours that wind is above 15 mph 
        /// </summary>
        public int? WindSpeedHours { get; set; } = 0;
    }

    public class WindGust : PeriodLimitsBase
    {
       
                /// <summary>
                /// Count the hours that wind is above 15 mph 
                /// </summary>
                public int? WindGustHours { get; set; } = 0;
    }

    public class DewPoint : PeriodLimitsBase
    {
        // Add custom values here

    }

    public class IceAmount : PeriodLimitsBase
    {
        // Add custom values here

    }

    public class ProbabilityOfPrecipitation : PeriodLimitsBase
    { 
    
    }

    public class PrecipitationAmount : PeriodLimitsBase
    { 
    
    }

    public class SnowFallAmount : PeriodLimitsBase
    {

    }

    public class SkyCover : PeriodLimitsBase
    {
        public int ClearNightPeriods = 0;  
        public int ClearSkyPeriodsBeforeRace= 0;
        public int ClearSkyPeriodsDuringRace = 0;
    }

    public class WindChillData : PeriodLimitsBase
    { 
    
    }

    public class WindDirection : PeriodLimitsBase
    {

    }



}

