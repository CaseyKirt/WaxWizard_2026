using Wax_Wizard.Commentary;
using Xunit;
using Xunit.Abstractions;

namespace WaxWizardService.Tests;

public class CommentaryTests(ITestOutputHelper output)
{
    [Fact]
    public void Every_condition_gets_a_complete_paragraph()
    {
        var writer = new WaxSelectionCommentary(new Random(1));
        foreach (var t in Enumerable.Range(-40, 100))
        foreach (var h in new[] { 0, 30, 49, 50, 64, 65, 79, 80, 100 })
        foreach (var (wind, chill) in new[] { (0, t), (10, t - 8), (25, t - 25) })
        {
            var text = writer.Compose(new CommentaryConditions(t, h, 40, wind, wind + 10, 300, chill));
            Assert.DoesNotContain("not in range", text);
            Assert.DoesNotContain("  ", text);
            Assert.Contains($"{t} °F", text);
            Assert.Contains($"{h}%", text);
            Assert.True(text.Split(". ").Length >= 3, text);
        }
    }

    [Fact]
    public void Wind_chill_is_only_mentioned_when_it_feels_colder()
    {
        var writer = new WaxSelectionCommentary(new Random(1));
        Assert.DoesNotContain("feel", writer.Compose(new CommentaryConditions(20, 50, 0, 12, 0, 0, 18)));
        Assert.Contains("feel more like 8 °F", writer.Compose(new CommentaryConditions(20, 50, 0, 12, 0, 0, 8)));
        Assert.Contains("Frostbite", writer.Compose(new CommentaryConditions(-5, 50, 0, 20, 0, 0, -30)));
    }

    [Fact]
    public void Samples()
    {
        var writer = new WaxSelectionCommentary(new Random(7));
        foreach (var c in new[]
        {
            new CommentaryConditions(-12, 35, 5, 18, 30, 315, -34),
            new CommentaryConditions(18, 45, 20, 4, 0, 180, 18),
            new CommentaryConditions(31, 85, 95, 9, 20, 200, 24),
            new CommentaryConditions(42, 90, 15, 7, 0, 225, 40),
        })
            output.WriteLine(writer.Compose(c) + "\n");
    }
}
