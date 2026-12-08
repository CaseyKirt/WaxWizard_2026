using Scorecard.Model;
using Wax_Wizard.Model;
using Wax_Wizard_Class.Wax_Logic;
using WaxWizard_Service.Request;
using Xunit;

namespace WaxWizardService.Tests;

public class SnowAmountTests
{
    private static WaxScorecardResults Run(Action<ScorecardManualModel> setup)
    {
        var request = new WaxServiceRequest { GetWeatherdata = WaxServiceRequest.RetrieveWeatherData.simulation };
        request.SimulationData = new ScorecardManualModel { Temperature = 25, TemperatureDuringEvent = 25, Humidity = 65, TempSwing = eTempTrend.stable, SimulationDate = new DateOnly(2027, 1, 15) };
        setup(request.SimulationData);
        return new WaxScorecard(request).MapLimitsToScorecard()._scorecardResults;
    }

    [Theory]
    [InlineData(0.125)]
    [InlineData(0.1)]
    public void A_trace_of_snow_is_ignored(double inches)
        => Assert.Equal(0, Run(m => m.Snow4HoursBefore = (decimal)inches).waxvotes);

    [Fact]
    public void A_quarter_inch_counts()
        => Assert.Equal(-2, Run(m => m.Snow4HoursBefore = 0.25m).waxvotes);

    [Fact]
    public void Sun_softens_light_race_snow_but_not_heavy_race_snow()
    {
        // Sunny, so new snow counts as transforming: light snow is -1 (plus the sun's own vote).
        int sunOnly = Run(m => m.Sky = SkyCondition.Clear).waxvotes;
        Assert.Equal(sunOnly - 1, Run(m => { m.Sky = SkyCondition.Clear; m.SnowDuringEvent = 1m; }).waxvotes);
        // 2 inches during the race stays -2: it keeps arriving and has to be pushed aside.
        Assert.Equal(sunOnly - 2, Run(m => { m.Sky = SkyCondition.Clear; m.SnowDuringEvent = 2m; }).waxvotes);
    }
}

public class ForecastUnitTests
{
    [Theory]
    [InlineData(25.4, 1.0)]
    [InlineData(50.8, 2.0)]
    [InlineData(3.175, 0.125)]
    [InlineData(0, 0)]
    public void Forecast_millimetres_become_inches(double mm, double inches)
        => Assert.Equal((decimal)inches, Wax_Wizard_Class.Wax_Logic.WaxScorecard.MillimetresToInches(mm));

    [Fact]
    public void Missing_forecast_amount_is_no_snow()
        => Assert.Equal(0m, Wax_Wizard_Class.Wax_Logic.WaxScorecard.MillimetresToInches(null));
}

public class ForecastSnowWindowTests
{
    private static readonly DateTime Start = new(2026, 12, 8, 10, 0, 0);

    // 6 mm/h from 02:00 to 05:59, then 3 mm/h from 06:00 to 11:59.
    private static List<Weatherdata.Forecast.ValueAtTimeDouble> Hourly()
    {
        var list = new List<Weatherdata.Forecast.ValueAtTimeDouble>();
        for (int h = 2; h < 6; h++) list.Add(new() { ValidTime = Start.Date.AddHours(h), Value = 6 });
        for (int h = 6; h < 12; h++) list.Add(new() { ValidTime = Start.Date.AddHours(h), Value = 3 });
        return list;
    }

    [Fact]
    public void Windows_are_summed_separately_from_the_start()
    {
        var w = Hourly();
        // 0–4 h before (06:00–09:59): 4 × 3 mm = 12 mm
        Assert.Equal(0.472m, Wax_Wizard_Class.Wax_Logic.WaxScorecard.SnowfallBetween(w, Start.AddHours(-4), Start));
        // 4–8 h before (02:00–05:59): 4 × 6 mm = 24 mm
        Assert.Equal(0.945m, Wax_Wizard_Class.Wax_Logic.WaxScorecard.SnowfallBetween(w, Start.AddHours(-8), Start.AddHours(-4)));
        // During (10:00–13:59): 2 × 3 mm = 6 mm
        Assert.Equal(0.236m, Wax_Wizard_Class.Wax_Logic.WaxScorecard.SnowfallBetween(w, Start, Start.AddHours(4)));
    }
}
