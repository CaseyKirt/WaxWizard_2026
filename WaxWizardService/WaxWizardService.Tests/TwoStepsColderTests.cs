using Wax_Wizard;
using Wax_Wizard.Model;
using Wax_Wizard.Wax_Logic;
using Wax_Wizard_Class.Wax_Logic;
using Wax_Wizard_Class.Wax_Logic.Wax;
using Xunit;

namespace WaxWizardService.Tests;

public class TwoStepsColderTests
{
    // Confidence each series (00, 10, 20, 30, 40) gives for a start temperature, its series and a wax modifier.
    private static int[] Confidences(int temp, WaxSeriesBase series, int modifier)
    {
        var card = new WaxScoreCardModel
        {
            _scorecardResults = new WaxScorecardResults
            {
                TempAtStart = temp,
                WaxSeriesToUse = series,
                waxmodifier = modifier,
                disciplines = RaceDisciplines.Nordic,
            },
        };
        const WaxRecType pro = WaxRecType.pro;
        return new[]
        {
            new Series00Wax().Series00WaxRec(card, pro).Confidence ?? 0,
            new Series10Wax().Series10WaxRec(card, pro).Confidence ?? 0,
            new Series20Wax().Series20WaxRec(card, pro).Confidence ?? 0,
            new Series30Wax().Series30WaxRec(card, pro).Confidence ?? 0,
            new Series40Wax().Series40WaxRec(card, pro).Confidence ?? 0,
        };
    }

    private static int Leader(int[] c) => Array.IndexOf(c, c.Max());

    [Fact]
    public void One_step_colder_from_30_leads_with_20()
        => Assert.Equal(2, Leader(Confidences(30, WaxSeriesBase.Thirty, -1)));

    [Fact]
    public void Two_steps_colder_from_30_leads_with_10_and_keeps_20_as_fallback()
    {
        var c = Confidences(30, WaxSeriesBase.Thirty, -2);
        Assert.Equal(1, Leader(c));     // HS10 leads
        Assert.True(c[2] > 0);          // HS20 is the fallback
        Assert.Equal(0, c[3]);          // HS30 drops out
    }

    [Fact]
    public void Two_steps_colder_from_40_leads_with_20()
    {
        var c = Confidences(38, WaxSeriesBase.Forty, -2);
        Assert.Equal(2, Leader(c));
        Assert.True(c[3] > 0);
        Assert.Equal(0, c[4]);
    }

    [Fact]
    public void Two_steps_colder_from_10_stops_at_00()
    {
        var c = Confidences(8, WaxSeriesBase.Ten, -2);
        Assert.Equal(0, Leader(c));
        Assert.Equal(0, c[1]);
    }

    [Fact]
    public void Going_warmer_from_30_no_longer_gives_20_full_confidence()
    {
        var c = Confidences(30, WaxSeriesBase.Thirty, 1);
        Assert.Equal(4, Leader(c)); // HS40
        Assert.Equal(0, c[2]);      // HS20 used to get 100 here
    }
}
