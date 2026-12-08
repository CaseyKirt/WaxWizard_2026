using Scorecard.Model;
using Wax_Wizard.Model;
using Wax_Wizard_Class.Wax_Logic;
using WaxWizard_Service.Request;
using Xunit;

namespace WaxWizardService.Tests;

public class ScorecardVoteTests
{
    private static WaxScorecardResults Run(Action<ScorecardManualModel> setup)
    {
        var request = new WaxServiceRequest { GetWeatherdata = WaxServiceRequest.RetrieveWeatherData.simulation };
        request.SimulationData = new ScorecardManualModel { Temperature = 25, TemperatureDuringEvent = 25, Humidity = 65, TempSwing = eTempTrend.stable };
        setup(request.SimulationData);
        return new WaxScorecard(request).MapLimitsToScorecard()._scorecardResults;
    }

    [Theory]
    [InlineData(-4, -2)]
    [InlineData(-3, -2)]
    [InlineData(-2, -1)]
    [InlineData(-1, -1)]
    [InlineData(0, 0)]
    [InlineData(1, 0)] // a lone warmer reason is not enough: lean cold
    [InlineData(2, 1)]
    public void Votes_are_banded_with_a_cold_bias(int votes, int expected)
        => Assert.Equal(expected, WaxScorecard.BandVotes(votes));

    [Fact]
    public void Plain_day_stays_at_temp()
    {
        var r = Run(_ => { });
        Assert.Equal(0, r.waxvotes);
        Assert.Equal(0, r.waxmodifier);
    }

    [Fact]
    public void Full_sun_in_the_mid_twenties_goes_softer_only_with_a_second_reason()
    {
        Assert.Equal(0, Run(m => m.Sky = SkyCondition.Clear).waxmodifier);
        Assert.Equal(1, Run(m => { m.Sky = SkyCondition.Clear; m.TempSwing = eTempTrend.rising; }).waxmodifier);
    }

    [Theory]
    [InlineData(7, 0, false)]   // 07–11: only 1 h of strong sun
    [InlineData(8, 0, true)]    // 08–12: 2 h
    [InlineData(10, 0, true)]
    [InlineData(13, 0, true)]   // 13–17: 2 h
    [InlineData(13, 30, false)] // 13:30–17:30: 1.5 h
    public void Race_in_high_sun_needs_half_the_race_between_10_and_15(int h, int m, bool expected)
        => Assert.Equal(expected, WaxScorecard.RaceInHighSun(new TimeOnly(h, m)));

    [Fact]
    public void Early_start_gets_no_sun_vote()
    {
        Assert.Equal(1, Run(m => { m.Sky = SkyCondition.Clear; m.EventStartTime = new TimeOnly(11, 0); }).waxvotes);
        Assert.Equal(0, Run(m => { m.Sky = SkyCondition.Clear; m.EventStartTime = new TimeOnly(6, 30); }).waxvotes);
    }

    [Fact]
    public void Shade_cancels_the_sun()
    {
        var r = Run(m => { m.Sky = SkyCondition.Clear; m.ShadedCourse = true; m.TempSwing = eTempTrend.rising; });
        Assert.Equal(1, r.waxvotes);
        Assert.Equal(0, r.waxmodifier);
    }

    [Fact]
    public void Sun_softens_the_new_snow_penalty()
    {
        Assert.Equal(-2, Run(m => m.Snow4HoursBefore = 2).waxvotes);
        Assert.Equal(-1 + 1, Run(m => { m.Snow4HoursBefore = 2; m.Sky = SkyCondition.Clear; }).waxvotes);
    }

    [Fact]
    public void Several_snow_windows_count_once()
        => Assert.Equal(-2, Run(m => { m.Snow4HoursBefore = 1; m.Snow8to4HoursBefore = 1; m.SnowDuringEvent = 1; }).waxvotes);

    [Fact]
    public void Groomed_in_snow_counts_less_than_snow_on_top()
    {
        Assert.Equal(-2, Run(m => m.Snow8to4HoursBefore = 3).waxvotes);   // fell after grooming
        Assert.Equal(-1, Run(m => m.Snow24to8HoursBefore = 3).waxvotes);  // milled in
        Assert.Equal(-1, Run(m => m.Snow48to25HoursBefore = 3).waxvotes); // milled in
        // With sun rounding it off, groomed-in snow adds nothing beyond the sun's own vote.
        Assert.Equal(Run(m => m.Sky = SkyCondition.Clear).waxvotes,
                     Run(m => { m.Snow24to8HoursBefore = 3; m.Sky = SkyCondition.Clear; }).waxvotes);
    }

    [Fact]
    public void Snow_48_to_72_hours_old_counts_only_when_cold()
    {
        Assert.Equal(0, Run(m => m.Snow72to48HoursBefore = 3).waxvotes);
        Assert.Equal(-1, Run(m => { m.Temperature = 5; m.Snow72to48HoursBefore = 3; }).waxvotes);
    }

    [Fact]
    public void High_humidity_leans_warmer_and_dry_air_leans_colder()
    {
        Assert.Equal(1, Run(m => m.Humidity = 90).waxvotes);
        Assert.Equal(0, Run(m => m.Humidity = 90).waxmodifier); // humidity alone does not move you warmer
        Assert.Equal(1, Run(m => { m.Humidity = 90; m.Sky = SkyCondition.Clear; }).waxmodifier);
        Assert.Equal(-1, Run(m => m.Humidity = 30).waxmodifier);
    }

    [Fact]
    public void Forecast_factors_can_be_simulated()
    {
        Assert.Equal(-1, Run(m => m.SustainedWind = true).waxvotes);
        Assert.Equal(-1, Run(m => m.WindGusts = true).waxvotes);
        Assert.Equal(-1, Run(m => m.ClearNightBefore = true).waxvotes);
        Assert.Equal(1, Run(m => m.RainDuringEvent = true).waxvotes);
        Assert.Equal(-2, Run(m => m.IcyTrack = true).waxvotes);
    }

    [Fact]
    public void A_recent_thaw_softens_fresh_snow()
    {
        Assert.Equal(-2, Run(m => m.Snow4HoursBefore = 2).waxvotes);
        Assert.Equal(-1, Run(m => { m.Snow4HoursBefore = 2; m.WarmestTemp72HoursBefore = 36; }).waxvotes);
    }

    [Fact]
    public void Man_made_snow_is_now_read_from_the_simulator()
        => Assert.Equal(-2, Run(m => m.ManMadeSnow = true).waxvotes);
}
