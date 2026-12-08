using System.Globalization;
using System.Text.Json.Serialization;
using Wax_Wizard_Class.WeatherDataService.Model.json;
using WaxRequest.Weather;

/// <summary> Future Conditions
/// 
/// Represents a weather forecast for a defined period of time.
/// Looking foward 7 days for weather events from a NWS reporting station 
/// Most likely an airport close to Lat / Lon
/// All responses are in C
/// Documentation   : https://www.weather.gov/documentation/services-web-api#/default/station_observation_list
/// Request URL     : https://api.weather.gov/gridpoints/MPX/103,50/forecast/hourly?units=us
/// Schema          : GridpointForecastGeoJson
/// 
/// </summary>
/// 


namespace Weatherdata.Forecast
{

    public class ForecastData
    {
        public PeriodLimits _periodLimits;
        public Properties _properties;
        

        public ForecastData()
        {
            _periodLimits = new PeriodLimits();
            _properties = new Properties();
        }

    }

    public class Properties

    {
        public IList<ValueAtTimeDouble> _Temperature;
        public IList<ValueAtTimeDouble> _DewPoint;
        public IList<ValueAtTimeDouble> _IceAccumulation;
        public IList<ValueAtTimeDouble> _PrecipitationAmount;
        public IList<ValueAtTimePercentage> _Humidity;
        public IList<ValueAtTimePercentage> _SkyCover;
        public IList<ValueAtTimeDouble> _SnowFallAmount;
        // Snowfall spread evenly over each hour of its forecast span (mm per hour), so it can be summed for any window.
        public IList<ValueAtTimeDouble> _SnowFallHourly;
        public IList<ValueAtTimeDouble> _WindChill;
        public IList<ValueAtTimeInt> _WindDirection;
        public IList<ValueAtTimeDouble> _WindGust;
        public IList<ValueAtTimeDouble> _WindSpeed;
        public IList<ValueAtTimePercentage> _ProbabilityOfPrecipitation;
        public IList<ValueAtTimeDouble> _QuantitativePrecipitation;
        public IList<ValueAtTimeDouble> _MaxTemperature;
        public IList<ValueAtTimeDouble> _MinTemperature;

        public Properties()
        {
            _Temperature = new List<ValueAtTimeDouble>();
            _DewPoint = new List<ValueAtTimeDouble>();
            _IceAccumulation = new List<ValueAtTimeDouble>();
            _PrecipitationAmount = new List<ValueAtTimeDouble>();
            _Humidity = new List<ValueAtTimePercentage>();
            _SkyCover = new List<ValueAtTimePercentage>();
            _SnowFallAmount = new List<ValueAtTimeDouble>();
            _SnowFallHourly = new List<ValueAtTimeDouble>();
            _WindChill = new List<ValueAtTimeDouble>();
            _WindDirection = new List<ValueAtTimeInt>();
            _WindGust = new List<ValueAtTimeDouble>();
            _WindSpeed = new List<ValueAtTimeDouble>();
            _ProbabilityOfPrecipitation = new List<ValueAtTimePercentage>();
            _QuantitativePrecipitation = new List<ValueAtTimeDouble>();
            _MaxTemperature = new List<ValueAtTimeDouble>();
            _MinTemperature = new List<ValueAtTimeDouble>();
        }

    }


    public class ObservationProperties
    { 
 
        public DateTime Period { get; set; }
        public double? Temperature { get; set; } = 0;
        public double? DewPoint { get; set; } = 0;
        public double? IceAccumulation { get; set; } = 0;
        public double? PrecipitationAmount { get; set; } = 0;
        public int? RelativeHumidity { get; set; } = 0;
        public int? SkyCover { get; set; } = 0;
        public double? SnowFallAmount { get; set; } = 0;
        public double? WindChill { get; set; } = 0;
        public int? WindDirection { get; set; } = 0;
        public double? WindGust { get; set; } = 0;
        public double? WindSpeed { get; set; } = 0;
        public int? ProbabilityOfPrecipitation { get; set; } = 0;
        public double? QuantitativePrecipitation { get; set; } = 0;
        public double? PrecipitationLastHour { get; set; } = 0;

    }

    public class ValueAtTimeDouble
    {
        [JsonPropertyName("validTime")]
        public DateTime ValidTime { get; set; }

        [JsonPropertyName("value")]
        public double? Value { get; set; }
    }

    public class ValueAtTimeString
    {
        [JsonPropertyName("validTime")]
        public DateTime ValidTime { get; set; }

        [JsonPropertyName("value")]
        public string? Value { get; set; }
    }

    public class ValueAtTimePercentage
    {
        [JsonPropertyName("validTime")]
        public DateTime ValidTime { get; set; }

        [JsonPropertyName("value")]
        public Int32? Value { get; set; }
    }

    public class ValueAtTimeInt
    {
        [JsonPropertyName("validTime")]
        public DateTime ValidTime { get; set; }

        [JsonPropertyName("value")]
        public Int32? Value { get; set; }
    }





}
