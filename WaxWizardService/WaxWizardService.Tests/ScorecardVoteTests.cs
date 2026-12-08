using Scorecard.Model;
using Wax_Wizard.Model;
using Wax_Wizard_Class.Wax_Logic;
using WaxWizard_Service.Request;
using Wax_Wizard_Class.Wax_Logic.Wax;
using Xunit;

namespace WaxWizardService.Tests;

public class ScorecardVoteTests
{
    private static WaxScorecardResults Run(Action<ScorecardManualModel> setup)
    {
        var request = new WaxServiceRequest { GetWeatherdata = WaxServiceRequest.RetrieveWeatherData.simulation };
        request.SimulationData = new ScorecardManualModel { Temperature = 25, TemperatureDuringEvent = 25, Humidity = 65, TempSwing = eTempTrend.stable, SimulationDate = new DateOnly(2027, 1, 15) };
        setup(request.SimulationData);
        return new WaxScorecard(request).MapLimitsToScorecard()._scorecardResults;
    }

    [Theory]
    [InlineData(-4, -1)] // votes alone never reach two steps colder
    [InlineData(-3, -1)]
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
        Assert.Equal(-1 - 2, Run(m => { m.SustainedWind = true; m.Snow4HoursBefore = 1; }).waxvotes);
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
    public void Two_steps_colder_needs_lower_edge_a_crash_and_a_non_temperature_reason()
    {
        // HS 30 is picked from 25°F. 28°F is on the lower edge; a 20° crash; fresh snow on top.
        Assert.Equal(-2, Run(m => { m.Temperature = 28; m.TemperatureDuringEvent = 8; m.TempSwing = eTempTrend.sinking; m.Snow4HoursBefore = 2; }).waxmodifier);

        // Not on the lower edge (32°F is 7° above the HS 30 bottom).
        Assert.Equal(-1, Run(m => { m.Temperature = 32; m.TemperatureDuringEvent = 10; m.TempSwing = eTempTrend.sinking; m.Snow4HoursBefore = 2; }).waxmodifier);

        // A 19° drop is not more than 19.
        Assert.Equal(-1, Run(m => { m.Temperature = 28; m.TemperatureDuringEvent = 9; m.TempSwing = eTempTrend.sinking; m.Snow4HoursBefore = 2; }).waxmodifier);

        // Only temperature reasons (the crash itself, a clear night).
        Assert.Equal(-1, Run(m => { m.Temperature = 28; m.TemperatureDuringEvent = 8; m.TempSwing = eTempTrend.sinking; m.ClearNightBefore = true; }).waxmodifier);

        // Environmental friction counts as a non-temperature reason.
        Assert.Equal(-2, Run(m => { m.Temperature = 28; m.TemperatureDuringEvent = 8; m.TempSwing = eTempTrend.sinking; m.EnvironmentalFriction = true; }).waxmodifier);
    }

    [Theory]
    [InlineData(15, WaxSeriesBase.Twenty, 20, true)]
    [InlineData(18, WaxSeriesBase.Twenty, 20, true)]
    [InlineData(19, WaxSeriesBase.Twenty, 20, false)] // 4° above the bottom (15)
    [InlineData(36, WaxSeriesBase.Forty, 25, true)]
    [InlineData(5, WaxSeriesBase.Ten, 25, false)]     // nothing two steps below HS 10
    public void Lower_edge_rule(int temp, WaxSeriesBase series, int drop, bool expected)
        => Assert.Equal(expected, WaxScorecard.TwoStepsColder(temp, series, drop, true));

    [Theory]
    [InlineData(12, SunSeason.EarlySeason, false)]
    [InlineData(1, SunSeason.Midwinter, false)]
    [InlineData(3, SunSeason.Spring, false)]
    [InlineData(4, SunSeason.Spring, false)]
    [InlineData(7, SunSeason.Midwinter, true)] // off-season counts as midwinter
    public void Season_comes_from_the_month(int month, SunSeason expected, bool outOfSeason)
    {
        Assert.Equal(expected, SunSeasons.For(new DateOnly(2027, month, 10), out bool off));
        Assert.Equal(outOfSeason, off);
    }

    [Fact]
    public void Early_season_sun_does_not_vote_or_transform_snow()
    {
        var dec = new DateOnly(2026, 12, 10);
        Assert.Equal(0, Run(m => { m.Sky = SkyCondition.Clear; m.SimulationDate = dec; }).waxvotes);
        Assert.Equal(-2, Run(m => { m.Sky = SkyCondition.Clear; m.Snow4HoursBefore = 2; m.SimulationDate = dec; }).waxvotes);
    }

    [Fact]
    public void Spring_sun_votes_from_18F_and_partly_sunny_counts()
    {
        var mar = new DateOnly(2027, 3, 10);
        Assert.Equal(1, Run(m => { m.Temperature = 19; m.TemperatureDuringEvent = 19; m.Sky = SkyCondition.Clear; m.SimulationDate = mar; }).waxvotes);
        Assert.Equal(0, Run(m => { m.Temperature = 19; m.TemperatureDuringEvent = 19; m.Sky = SkyCondition.Clear; }).waxvotes); // midwinter needs 22F
        Assert.Equal(1, Run(m => { m.Sky = SkyCondition.PartlyCloudy; m.SimulationDate = mar; }).waxvotes);
    }

    [Fact]
    public void Wind_only_matters_with_loose_snow_and_counts_once()
    {
        Assert.Equal(0, Run(m => m.SustainedWind = true).waxvotes);                                  // nothing to move
        Assert.Equal(0, Run(m => { m.SustainedWind = true; m.WindGusts = true; }).waxvotes);
        Assert.Equal(-3, Run(m => { m.SustainedWind = true; m.WindGusts = true; m.Snow4HoursBefore = 1; }).waxvotes); // -2 snow, -1 wind once
        Assert.Equal(-1, Run(m => { m.WindGusts = true; m.Snow24to8HoursBefore = 1; }).waxvotes);     // groomed-in, 25F: not loose
        Assert.Equal(-2, Run(m => { m.Temperature = 10; m.TemperatureDuringEvent = 10; m.WindGusts = true; m.Snow24to8HoursBefore = 1; }).waxvotes); // cold keeps it loose
    }

    [Fact]
    public void Man_made_snow_is_now_read_from_the_simulator()
        => Assert.Equal(-2, Run(m => m.ManMadeSnow = true).waxvotes);
}

public class WaxRangeTests
{
    private static readonly Wax_Wizard_Class.Wax_Logic.Wax.WaxDataBase Db = new();

    [Fact]
    public void Stated_ranges_are_the_name_plus_or_minus_10()
    {
        Assert.Equal((-10, 10), (Db.HS0Min_Card, Db.HS0Max_Card));
        Assert.Equal((0, 20), (Db.HS10Min_Card, Db.HS10Max_Card));
        Assert.Equal((10, 30), (Db.HS20Min_Card, Db.HS20Max_Card));
        Assert.Equal((20, 40), (Db.HS30Min_Card, Db.HS30Max_Card));
        Assert.Equal((30, 50), (Db.HS40Min_Card, Db.HS40Max_Card));
    }

    [Theory]
    [InlineData(-10, 0)] [InlineData(4, 0)] [InlineData(5, 10)] [InlineData(14, 10)] [InlineData(15, 20)]
    [InlineData(24, 20)] [InlineData(25, 30)] [InlineData(34, 30)] [InlineData(35, 40)] [InlineData(50, 40)]
    public void The_picked_wax_is_the_one_whose_name_is_nearest(int temp, int series)
    {
        var picked = temp < Db.HS0Max ? 0 : temp < Db.HS10Max ? 10 : temp < Db.HS20Max ? 20 : temp < Db.HS30Max ? 30 : 40;
        Assert.Equal(series, picked);
        // and the temperature is always inside the picked wax's stated range (within the ski range)
        Assert.InRange(temp, series - 10, series + 10);
    }

    [Fact]
    public void Each_confidence_table_covers_its_whole_band()
    {
        Assert.Equal(Db.HS10Max - Db.HS10Min + 1, Db.Series10confidenceLevels.Length);
        Assert.Equal(Db.HS20Max - Db.HS20Min + 1, Db.Series20confidenceLevels.Length);
        Assert.Equal(Db.HS30Max - Db.HS30Min + 1, Db.Series30confidenceLevels.Length);
    }
}
