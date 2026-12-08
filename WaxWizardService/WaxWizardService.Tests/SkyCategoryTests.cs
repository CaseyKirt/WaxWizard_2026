using Scorecard.Model;
using Xunit;

namespace WaxWizardService.Tests;

public class SkyCategoryTests
{
    [Theory]
    [InlineData(0, SkyCondition.Clear)]
    [InlineData(6, SkyCondition.Clear)]
    [InlineData(7, SkyCondition.MostlyClear)]
    [InlineData(31, SkyCondition.MostlyClear)]
    [InlineData(32, SkyCondition.PartlyCloudy)]
    [InlineData(56, SkyCondition.PartlyCloudy)]
    [InlineData(57, SkyCondition.MostlyCloudy)]
    [InlineData(93, SkyCondition.MostlyCloudy)]
    [InlineData(94, SkyCondition.Overcast)]
    [InlineData(100, SkyCondition.Overcast)]
    public void Cloud_percent_maps_to_oktas(double percent, SkyCondition expected)
        => Assert.Equal(expected, SkyConditionText.FromCloudPercent(percent));

    [Fact]
    public void Missing_cloud_data_counts_as_overcast()
        => Assert.Equal(SkyCondition.Overcast, SkyConditionText.FromCloudPercent(null));
}
