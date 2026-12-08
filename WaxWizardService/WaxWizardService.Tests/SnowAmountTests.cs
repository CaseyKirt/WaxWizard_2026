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
        request.SimulationData = new ScorecardManualModel { Temperature = 25, TemperatureDuringEvent = 25, Humidity = 65, TempSwing = eTempTrend.stable };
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
