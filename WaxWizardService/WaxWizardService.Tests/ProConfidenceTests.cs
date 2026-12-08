using Wax_Wizard;
using Wax_Wizard.Model;
using Xunit;

namespace WaxWizardService.Tests;

public class ProConfidenceTests
{
    private static WaxRecRecord Wax(int? confidence) => new() { Confidence = confidence };

    [Fact]
    public void Glide_waxes_share_exactly_100_percent()
    {
        var waxes = new[] { Wax(0), Wax(0), Wax(90), Wax(95), Wax(0) };
        Recommendation.ShareConfidence(waxes);
        Assert.Equal(new int?[] { 0, 0, 49, 51, 0 }, waxes.Select(x => x.Confidence));
    }

    [Fact]
    public void Rounding_still_totals_100()
    {
        var waxes = new[] { Wax(10), Wax(10), Wax(10) };
        Recommendation.ShareConfidence(waxes);
        Assert.Equal(100, waxes.Sum(x => x.Confidence));
        Assert.All(waxes, x => Assert.InRange(x.Confidence!.Value, 33, 34));
    }

    [Fact]
    public void A_single_scored_wax_gets_100_and_no_scores_are_left_alone()
    {
        var one = new[] { Wax(80), Wax(0), Wax(null) };
        Recommendation.ShareConfidence(one);
        Assert.Equal(new int?[] { 100, 0, 0 }, one.Select(x => x.Confidence));

        var none = new[] { Wax(0), Wax(null) };
        Recommendation.ShareConfidence(none);
        Assert.Equal(new int?[] { 0, null }, none.Select(x => x.Confidence));
    }
}
