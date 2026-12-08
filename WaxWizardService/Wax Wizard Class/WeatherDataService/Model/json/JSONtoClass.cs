using System.Globalization;
using System.Text.Json.Nodes;
using System.Xml;
using WaxRequest.Weather;
using WaxWizard_Service.Helpers;
using Weatherdata.Forecast;

namespace Wax_Wizard_Class.WeatherDataService.Model.json
{
    /// <summary>
    /// Maps National Weather Service JSON (api.weather.gov) into the forecast and observation classes.
    ///
    /// Gridpoint forecast data ("/gridpoints/{office}/{x},{y}") lists each field as
    ///   properties.{field}.uom    the unit, e.g. "wmoUnit:degC"
    ///   properties.{field}.values [{ "validTime": "2026-12-08T03:00:00+00:00/PT3H", "value": 1.5 }]
    /// validTime is an ISO 8601 interval: a UTC start time and how long the value holds (PT3H = 3 hours).
    ///
    /// Every field's unit is checked before its values are used, so a change on the NWS side fails loudly
    /// instead of quietly producing wrong wax recommendations.
    /// </summary>
    public class JSONtoClass
    {
        internal JsonNode _NWSJson;
        internal ForecastData _forecastdata;
        internal IList<ObservationProperties> _observationProperties;
        internal Conversion_Utilities _conutil;
        internal Boolean _outputincelsius = false;
        private readonly TimeZoneInfo? _timeZone;

        // The units the conversions below are written for.
        public static readonly IReadOnlyDictionary<string, string> ExpectedUnits = new Dictionary<string, string>
        {
            ["temperature"] = "wmoUnit:degC",
            ["dewpoint"] = "wmoUnit:degC",
            ["maxTemperature"] = "wmoUnit:degC",
            ["minTemperature"] = "wmoUnit:degC",
            ["windChill"] = "wmoUnit:degC",
            ["relativeHumidity"] = "wmoUnit:percent",
            ["skyCover"] = "wmoUnit:percent",
            ["probabilityOfPrecipitation"] = "wmoUnit:percent",
            ["windDirection"] = "wmoUnit:degree_(angle)",
            ["windSpeed"] = "wmoUnit:km_h-1",
            ["windGust"] = "wmoUnit:km_h-1",
            ["iceAccumulation"] = "wmoUnit:mm",
            ["quantitativePrecipitation"] = "wmoUnit:mm",
            ["snowfallAmount"] = "wmoUnit:mm",
        };

        public JSONtoClass(JsonNode _Jobject) : this(_Jobject, null) { }

        /// <param name="json">The NWS response text.</param>
        /// <param name="timeZoneId">The forecast location's time zone; see the other constructor.</param>
        public JSONtoClass(string json, string? timeZoneId)
            : this(JsonNode.Parse(json) ?? throw new InvalidDataException("The NWS response was empty."), timeZoneId) { }

        /// <param name="_Jobject">The NWS response.</param>
        /// <param name="timeZoneId">
        /// The forecast location's time zone from the NWS points response (properties.timeZone, e.g. "America/Chicago").
        /// Times are converted to that zone so they line up with the event's local date and start time.
        /// When it is missing or unknown, times fall back to the server's own time zone (the previous behaviour).
        /// </param>
        public JSONtoClass(JsonNode _Jobject, string? timeZoneId)
        {
            _NWSJson = _Jobject;
            _forecastdata = new ForecastData();
            _conutil = new Conversion_Utilities();
            _observationProperties = new List<ObservationProperties>();
            _timeZone = FindTimeZone(timeZoneId);
        }

        public ForecastData JSONProcessingEngine()
        {
            var p = _forecastdata._properties;

            // Conditions that hold for a span of time are repeated for every hour of the span,
            // so hourly lookups (event start, hours above freezing, averages) see every hour.
            ReadHourly("temperature", Temperature, p._Temperature);
            ReadHourly("dewpoint", Temperature, p._DewPoint);
            ReadHourly("windChill", Temperature, p._WindChill);
            ReadHourly("windSpeed", Speed, p._WindSpeed);
            ReadHourly("windGust", Speed, p._WindGust);
            ReadHourlyPercent("relativeHumidity", p._Humidity);
            ReadHourlyPercent("skyCover", p._SkyCover);
            ReadHourlyPercent("probabilityOfPrecipitation", p._ProbabilityOfPrecipitation);
            foreach (var (time, value) in Values("windDirection", hourly: true))
                p._WindDirection.Add(new ValueAtTimeInt { ValidTime = time, Value = RoundToInt(value) });

            // Daily extremes and accumulated amounts are stored once, at the start of their span.
            // Amounts stay in millimetres here; the scorecard converts snowfall to inches (WaxScorecard.MillimetresToInches).
            ReadOnce("maxTemperature", Temperature, p._MaxTemperature);
            ReadOnce("minTemperature", Temperature, p._MinTemperature);
            ReadOnce("iceAccumulation", v => v, p._IceAccumulation);
            ReadOnce("quantitativePrecipitation", v => v, p._QuantitativePrecipitation);
            ReadOnce("snowfallAmount", v => v, p._SnowFallAmount);
            ReadSpread("snowfallAmount", p._SnowFallHourly);

            return _forecastdata;
        }

        public IList<ObservationProperties> JSONObservationProcessingEngine()
        {
            ProcessObservationData();

            return _observationProperties;
        }

        // Kept for callers of the individual steps.
        internal void TemperatureData() => ReadHourly("temperature", Temperature, _forecastdata._properties._Temperature);
        internal void DewPointData() => ReadHourly("dewpoint", Temperature, _forecastdata._properties._DewPoint);
        internal void IceAccumulationData() => ReadOnce("iceAccumulation", v => v, _forecastdata._properties._IceAccumulation);
        internal void SnowfallAmountData() => ReadOnce("snowfallAmount", v => v, _forecastdata._properties._SnowFallAmount);

        private double Temperature(double celsius) => _outputincelsius ? celsius : _conutil.ConvertCelsiusToFahrenheitD(celsius);
        private double Speed(double kph) => Math.Round(_conutil.ConvertKPHToMPH(kph), 2);
        private static int RoundToInt(double value) => (int)Math.Round(value, MidpointRounding.AwayFromZero);

        private void ReadHourly(string field, Func<double, double> convert, IList<ValueAtTimeDouble> target)
        {
            foreach (var (time, value) in Values(field, hourly: true))
                target.Add(new ValueAtTimeDouble { ValidTime = time, Value = convert(value) });
        }

        private void ReadHourlyPercent(string field, IList<ValueAtTimePercentage> target)
        {
            foreach (var (time, value) in Values(field, hourly: true))
                target.Add(new ValueAtTimePercentage { ValidTime = time, Value = RoundToInt(value) });
        }

        // An amount for a span of hours, divided evenly across those hours so the total is kept.
        private void ReadSpread(string field, IList<ValueAtTimeDouble> target)
        {
            foreach (var (time, value) in Values(field, hourly: true, spread: true))
                target.Add(new ValueAtTimeDouble { ValidTime = time, Value = value });
        }

        private void ReadOnce(string field, Func<double, double> convert, IList<ValueAtTimeDouble> target)
        {
            foreach (var (time, value) in Values(field, hourly: false))
                target.Add(new ValueAtTimeDouble { ValidTime = time, Value = convert(value) });
        }

        /// <summary>
        /// Reads one gridpoint field after checking its unit. Entries with no value are skipped rather than
        /// read as zero, which would look like 0°F or calm wind.
        /// </summary>
        private IEnumerable<(DateTime Time, double Value)> Values(string field, bool hourly, bool spread = false)
        {
            if (_NWSJson["properties"]?[field] is not JsonObject data) yield break;

            var unit = Text(data["uom"]);
            if (unit != ExpectedUnits[field])
                throw new InvalidDataException($"NWS field '{field}' uses unit '{unit ?? "(none)"}', but the wax logic expects '{ExpectedUnits[field]}'.");

            if (data["values"] is not JsonArray values) yield break;

            foreach (var entry in values.OfType<JsonObject>())
            {
                // A JSON null value arrives as a null node.
                if (Number(entry["value"]) is not double value) continue;

                var (start, length) = NwsValidTime.Parse(Text(entry["validTime"])
                    ?? throw new InvalidDataException($"NWS field '{field}' has a value without a validTime."));

                var hours = hourly ? Math.Max(1, (int)Math.Round(length.TotalHours)) : 1;
                var each = spread ? value / hours : value;
                for (var h = 0; h < hours; h++)
                    yield return (ToLocal(start.AddHours(h)), each);
            }
        }

        internal void ProcessObservationData()
        {
            // Helper local functions
            static double? GetNullableDouble(JsonObject? props, string parentName) => Number(props?[parentName]?["value"]);

            static int? GetNullableInt(JsonObject? props, string parentName)
            {
                var value = GetNullableDouble(props, parentName);
                return value.HasValue ? RoundToInt(value.Value) : null;
            }

            // Safely get features array
            var featuresArray = _NWSJson["features"] as JsonArray;
            if (featuresArray == null || featuresArray.Count == 0)
            {
                return;
            }

            foreach (var featureToken in featuresArray.OfType<JsonObject>())
            {
                var props = featureToken["properties"] as JsonObject;
                if (props == null) continue;

                ObservationProperties _ret = new();

                // Timestamp
                var ts = ReadTimestamp(props["timestamp"]);
                if (ts.HasValue)
                {
                    _ret.Period = ToLocal(ts.Value);
                }

                // Observations report missing readings as null; those stay null instead of becoming 0.
                var temp = GetNullableDouble(props, "temperature");
                _ret.Temperature = temp.HasValue ? Temperature(temp.Value) : null;

                var dew = GetNullableDouble(props, "dewpoint");
                _ret.DewPoint = dew.HasValue ? Temperature(dew.Value) : null;

                _ret.WindDirection = GetNullableInt(props, "windDirection");

                var wsp = GetNullableDouble(props, "windSpeed");
                _ret.WindSpeed = wsp.HasValue ? Speed(wsp.Value) : null;

                var wg = GetNullableDouble(props, "windGust");
                _ret.WindGust = wg.HasValue ? Speed(wg.Value) : null;

                var wch = GetNullableDouble(props, "windChill");
                _ret.WindChill = wch.HasValue ? Temperature(wch.Value) : null;

                _ret.RelativeHumidity = GetNullableInt(props, "relativeHumidity");

                // Was read from precipitationLast3Hours; this property is the last hour.
                var prec = GetNullableDouble(props, "precipitationLastHour");
                _ret.PrecipitationLastHour = prec.HasValue ? _conutil.ConvertMillimetersToInchesD(prec.Value) : null;

                _observationProperties.Add(_ret);
            }
        }

        private static DateTimeOffset? ReadTimestamp(JsonNode? token) =>
            Text(token) is { } text ? DateTimeOffset.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal) : null;

        /// <summary>A JSON string, or null when the node is missing, null or not a string.</summary>
        private static string? Text(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

        /// <summary>A JSON number, or null when the node is missing, null or not a number.</summary>
        private static double? Number(JsonNode? node) =>
            node is JsonValue value && value.TryGetValue<double>(out var number) ? number : null;

        /// <summary>Converts to the location's local time, with no time zone attached, to match the event's date and start time.</summary>
        private DateTime ToLocal(DateTimeOffset time) => _timeZone is null
            ? time.LocalDateTime
            : DateTime.SpecifyKind(TimeZoneInfo.ConvertTime(time, _timeZone).DateTime, DateTimeKind.Unspecified);

        private static TimeZoneInfo? FindTimeZone(string? id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException) { return null; }
        }
    }

    /// <summary>Parses an NWS validTime such as "2026-12-08T03:00:00+00:00/PT3H" or ".../P1DT15H".</summary>
    public static class NwsValidTime
    {
        public static (DateTimeOffset Start, TimeSpan Length) Parse(string validTime)
        {
            var parts = validTime.Split('/');
            if (!DateTimeOffset.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var start))
                throw new InvalidDataException($"NWS validTime '{validTime}' does not start with a date and time.");

            var length = TimeSpan.FromHours(1);
            if (parts.Length > 1)
            {
                try { length = XmlConvert.ToTimeSpan(parts[1]); }
                catch (FormatException) { throw new InvalidDataException($"NWS validTime '{validTime}' has an unreadable duration."); }
            }
            return (start, length);
        }
    }
}
