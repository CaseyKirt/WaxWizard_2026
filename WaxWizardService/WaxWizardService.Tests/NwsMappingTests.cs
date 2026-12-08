using System.Text.Json.Nodes;
using Wax_Wizard_Class.WeatherDataService.Model.json;
using WaxWizard_Service.Helpers;
using Xunit;

namespace WaxWizardService.Tests;

/// <summary>
/// Checks the NWS gridpoint JSON against the classes it is mapped into, using a saved real response.
/// If NWS changes field names, units or formats, these tests fail instead of the wax logic quietly getting wrong data.
/// </summary>
public class NwsMappingTests
{
    private const string Chicago = "America/Chicago";

    private static JsonNode Grid() => JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "gridpoint-MPX.json")))!;

    // Every value of a field in the raw JSON, expanded to hours when the mapper expands them.
    private static List<(DateTimeOffset Start, double Value)> Raw(JsonNode grid, string field, bool hourly) =>
        grid["properties"]![field]!["values"]!.AsArray().OfType<JsonObject>()
            .Where(v => v["value"] is not null)
            .SelectMany(v =>
            {
                var (start, length) = NwsValidTime.Parse(v["validTime"]!.GetValue<string>());
                var hours = hourly ? Math.Max(1, (int)Math.Round(length.TotalHours)) : 1;
                return Enumerable.Range(0, hours).Select(h => (start.AddHours(h), v["value"]!.GetValue<double>()));
            }).ToList();

    private static DateTime Local(DateTimeOffset time) =>
        DateTime.SpecifyKind(TimeZoneInfo.ConvertTime(time, TimeZoneInfo.FindSystemTimeZoneById(Chicago)).DateTime, DateTimeKind.Unspecified);

    [Fact]
    public void Fixture_uses_the_field_names_and_units_the_mapper_expects()
    {
        var properties = Grid()["properties"]!.AsObject();
        foreach (var (field, unit) in JSONtoClass.ExpectedUnits)
        {
            Assert.True(properties[field] is JsonObject, $"NWS response has no '{field}' field.");
            Assert.Equal(unit, (string?)properties[field]!["uom"]);
        }
    }

    [Fact]
    public void Temperatures_are_converted_to_fahrenheit_without_losing_precision_and_expanded_to_hours()
    {
        var grid = Grid();
        var forecast = new JSONtoClass(grid, Chicago).JSONProcessingEngine();
        var raw = Raw(grid, "temperature", hourly: true);

        Assert.Equal(raw.Count, forecast._properties._Temperature.Count);
        for (var i = 0; i < raw.Count; i++)
        {
            Assert.Equal(Local(raw[i].Start), forecast._properties._Temperature[i].ValidTime);
            Assert.Equal(Math.Round(raw[i].Value * 9 / 5 + 32, 1), forecast._properties._Temperature[i].Value);
        }
        // Expanded to one entry per hour with no gaps.
        var times = forecast._properties._Temperature.Select(t => t.ValidTime).ToList();
        Assert.All(times.Zip(times.Skip(1)), pair => Assert.Equal(TimeSpan.FromHours(1), pair.Second - pair.First));
    }

    [Theory]
    [InlineData("dewpoint")]
    [InlineData("windChill")]
    public void Other_temperatures_are_converted_the_same_way(string field)
    {
        var grid = Grid();
        var p = new JSONtoClass(grid, Chicago).JSONProcessingEngine()._properties;
        var mapped = field == "dewpoint" ? p._DewPoint : p._WindChill;
        var raw = Raw(grid, field, hourly: true);
        Assert.Equal(raw.Select(r => Math.Round(r.Value * 9 / 5 + 32, 1)), mapped.Select(m => m.Value!.Value));
    }

    [Fact]
    public void Ice_accumulation_goes_into_its_own_list_not_dew_point()
    {
        var grid = Grid();
        var p = new JSONtoClass(grid, Chicago).JSONProcessingEngine()._properties;
        Assert.Equal(Raw(grid, "iceAccumulation", hourly: false).Count, p._IceAccumulation.Count);
        Assert.Equal(Raw(grid, "dewpoint", hourly: true).Count, p._DewPoint.Count);
    }

    [Fact]
    public void Amounts_keep_their_decimals_and_are_stored_once_per_span()
    {
        var grid = Grid();
        var p = new JSONtoClass(grid, Chicago).JSONProcessingEngine()._properties;
        Assert.Equal(Raw(grid, "snowfallAmount", hourly: false).Select(r => r.Value), p._SnowFallAmount.Select(s => s.Value!.Value));
        Assert.Equal(Raw(grid, "quantitativePrecipitation", hourly: false).Select(r => r.Value), p._QuantitativePrecipitation.Select(s => s.Value!.Value));
    }

    [Fact]
    public void Wind_speeds_are_converted_to_mph_and_percentages_stay_whole_numbers()
    {
        var grid = Grid();
        var p = new JSONtoClass(grid, Chicago).JSONProcessingEngine()._properties;
        Assert.Equal(Raw(grid, "windSpeed", hourly: true).Select(r => Math.Round(r.Value / 1.609, 2)), p._WindSpeed.Select(w => w.Value!.Value));
        Assert.Equal(Raw(grid, "relativeHumidity", hourly: true).Select(r => (int)r.Value), p._Humidity.Select(h => h.Value!.Value));
        Assert.Equal(Raw(grid, "probabilityOfPrecipitation", hourly: true).Count, p._ProbabilityOfPrecipitation.Count);
    }

    [Fact]
    public void Decimal_snowfall_and_missing_values_are_handled()
    {
        var json = JsonNode.Parse("""
            { "properties": {
                "snowfallAmount": { "uom": "wmoUnit:mm", "values": [
                    { "validTime": "2026-12-08T06:00:00+00:00/PT6H", "value": 5.08 },
                    { "validTime": "2026-12-08T12:00:00+00:00/PT6H", "value": null } ] },
                "temperature": { "uom": "wmoUnit:degC", "values": [
                    { "validTime": "2026-12-08T06:00:00+00:00/PT2H", "value": -1.6666666666666667 },
                    { "validTime": "2026-12-08T08:00:00+00:00/PT1H", "value": null } ] } } }
            """);
        var p = new JSONtoClass(json, Chicago).JSONProcessingEngine()._properties;

        Assert.Equal(5.08, Assert.Single(p._SnowFallAmount).Value);
        // -1.67°C is 29°F; the old code returned 31°F. The missing hour is skipped, not read as 0°F.
        Assert.Equal(new[] { 29.0, 29.0 }, p._Temperature.Select(t => t.Value!.Value));
        Assert.Equal(new DateTime(2026, 12, 8, 0, 0, 0), p._Temperature[0].ValidTime); // 06:00 UTC is midnight in Chicago
    }

    [Fact]
    public void An_unexpected_unit_is_rejected()
    {
        var json = JsonNode.Parse("""
            { "properties": { "temperature": { "uom": "wmoUnit:degF", "values": [
                { "validTime": "2026-12-08T06:00:00+00:00/PT1H", "value": 30 } ] } } }
            """);
        var ex = Assert.Throws<InvalidDataException>(() => new JSONtoClass(json, Chicago).JSONProcessingEngine());
        Assert.Contains("temperature", ex.Message);
    }

    [Theory]
    [InlineData("2026-12-08T03:00:00+00:00/PT1H", 1)]
    [InlineData("2026-12-08T03:00:00+00:00/PT13H", 13)]
    [InlineData("2026-12-08T03:00:00+00:00/P1DT15H", 39)]
    public void Valid_times_read_the_duration_not_a_time_zone(string validTime, int hours)
    {
        var (start, length) = NwsValidTime.Parse(validTime);
        Assert.Equal(new DateTimeOffset(2026, 12, 8, 3, 0, 0, TimeSpan.Zero), start);
        Assert.Equal(TimeSpan.FromHours(hours), length);
    }

    [Theory]
    [InlineData(2.2222222222222223, 36)]
    [InlineData(-1.6666666666666667, 29)]
    [InlineData(-40, -40)]
    [InlineData(0, 32)]
    public void Whole_number_fahrenheit_rounds_instead_of_truncating(double celsius, int fahrenheit) =>
        Assert.Equal(fahrenheit, new Conversion_Utilities().ConvertCelsiusToFahrenheit(celsius));
}
