using WaxWizard_Service.Request;

namespace Wax_Wizard.Commentary
{
    /// <summary>
    /// The weather conditions at the start of the event, as the commentary reads them.
    /// Temperatures and wind chill are °F, wind in mph, humidity and sky cover in percent.
    /// </summary>
    public record CommentaryConditions(
        int Temperature,
        int Humidity,
        int SkyCover,
        int WindSpeed,
        int WindGust,
        int WindDirection,
        int WindChill);

    /// <summary>
    /// Writes the short "color" paragraph shown with a wax recommendation: what the day will feel like,
    /// what the snow will do, and what that means for the wax. The paragraph is built from four parts
    /// (the day, the snow, the wind, a closing tip) that each read the conditions together, so it flows
    /// as one piece instead of five unrelated sentences. Wording varies between visits.
    /// </summary>
    public class WaxSelectionCommentary
    {
        private readonly Random _random;

        public WaxSelectionCommentary() : this(Random.Shared) { }

        /// <param name="random">Picks between equivalent phrasings; pass a seeded one for repeatable text.</param>
        public WaxSelectionCommentary(Random random) => _random = random;

        public string BuildCommentary(WaxServiceRequest request)
        {
            var start = request._weather?.Forecast?._periodLimits?._upToEventStart;
            if (start == null) return string.Empty;

            return Compose(new CommentaryConditions(
                Temperature: Round(start._temperature?.EndValue),
                Humidity: Round(start._humidity?.EndValue),
                SkyCover: Round(start._skycover?.EndValue),
                WindSpeed: Round(start._windSpeed?.EndValue),
                WindGust: Round(start._windGust?.EndValue),
                WindDirection: Round(start._winddirection?.EndValue),
                WindChill: Round(start._windchill?.EndValue ?? start._temperature?.EndValue)));
        }

        public string Compose(CommentaryConditions c) =>
            string.Join(" ", new[] { TheDay(c), TheSnow(c), TheWind(c), TheTip(c) }
                .Where(part => !string.IsNullOrWhiteSpace(part)));

        // ---- The day: temperature and sky together -------------------------------------------------

        private string TheDay(CommentaryConditions c)
        {
            var t = c.Temperature;
            var sky = Sky(c.SkyCover);

            return t switch
            {
                < -10 => Pick(
                    $"This is serious cold: {t} °F at the start, {sky}.",
                    $"Bitter cold is on the way, with the thermometer sitting at {t} °F {sky}."),
                < 5 => Pick(
                    $"It will be a frigid start at {t} °F, {sky}.",
                    $"Expect a deep-winter morning: {t} °F {sky}."),
                < 15 => Pick(
                    $"A crisp, cold one is on tap at {t} °F {sky}.",
                    $"Plan on {t} °F at the start, {sky}, a proper cold winter day."),
                < 25 => Pick(
                    $"Classic winter conditions are on the way: {t} °F {sky}.",
                    $"Look for {t} °F at the start {sky}, about as good as winter skiing gets."),
                < 30 => Pick(
                    $"It will be a mild winter day at {t} °F {sky}.",
                    $"Temperatures settle in around {t} °F {sky}, comfortable for skiers and kind to the snow."),
                < 34 => Pick(
                    $"It will hover right around freezing at {t} °F {sky}, the trickiest temperature for wax.",
                    $"At {t} °F {sky}, the snow is sitting right on the edge of freezing."),
                < 40 => Pick(
                    $"It's a spring-like {t} °F {sky}.",
                    $"Expect a soft, warm day: {t} °F {sky}."),
                _ => Pick(
                    $"It's a warm one: {t} °F {sky}, so the snow will be doing a lot of melting.",
                    $"At {t} °F {sky}, this is a slush day.")
            };
        }

        // ---- The snow: what temperature and humidity do to glide ------------------------------------

        private string TheSnow(CommentaryConditions c)
        {
            var t = c.Temperature;
            var h = c.Humidity;

            string text = (t, h) switch
            {
                ( < 15, < 50) => Pick(
                    $"With humidity at only {h}%, the snow will be dry and sharp-edged, and that kind of crystal grinds at a soft wax.",
                    $"The air is dry ({h}% humidity), so the snow stays sharp and abrasive, and dry friction is the enemy today."),
                ( < 15, _) => Pick(
                    $"Humidity is up at {h}%, which takes a little of the bite out of the cold snow, but it will still be abrasive.",
                    $"Even with {h}% humidity, snow this cold stays hard and abrasive."),
                ( < 28, < 50) => Pick(
                    $"Humidity sits at {h}%, so expect dry, fast-running snow that rewards a well-matched wax.",
                    $"At {h}% humidity, the snow should be dry and quick."),
                ( < 28, < 80) => Pick(
                    $"Humidity of {h}% means the snow carries some moisture, the sweet spot where the right wax really pays off.",
                    $"With {h}% humidity the snow has just enough moisture to run fast without getting sticky."),
                ( < 28, _) => Pick(
                    $"Humidity is high at {h}%, so even below freezing the snow will hold moisture and build a little suction under the ski.",
                    $"At {h}% humidity, expect damp, dense snow even though it's below freezing."),
                ( < 34, < 65) => Pick(
                    $"Humidity is a moderate {h}%, so the snow will be transitional: firm in the shade and softening wherever the sun hits.",
                    $"At {h}% humidity, the snow will be changing all day, dry one minute and grabby the next."),
                ( < 34, _) => Pick(
                    $"With humidity at {h}%, the snow will be wet and heavy and wants to stick, the classic recipe for suction and wet friction.",
                    $"Humidity of {h}% right at the freezing mark means wet, grabby snow, so water repellency matters more than anything."),
                (_, < 70) => Pick(
                    $"Humidity of {h}% keeps the air from being muggy, but above freezing the snow will soften into wet, corn-like spring snow.",
                    $"With {h}% humidity, expect soft, wet spring snow that gets heavier as the day warms up."),
                (_, _) => Pick(
                    $"With {h}% humidity, expect wet, slushy snow full of free water that will try to suction your skis to the track.",
                    $"The snow will be saturated (humidity {h}%), so you'll want a wax that sheds water fast.")
            };

            if (c.SkyCover < 30 && t >= 25)
                text += Pick(" Sun on the snow will speed up the softening.", " Expect sunny slopes to turn soft before the shaded ones.");

            return text;
        }

        // ---- The wind: speed, gusts and wind chill, only when they matter ---------------------------

        private string TheWind(CommentaryConditions c)
        {
            if (c.WindSpeed < 6)
                return Pick("Winds stay light, so there's little to worry about there.", "It should be a calm day with barely a breeze.");

            var gusts = c.WindGust >= c.WindSpeed + 8 ? $", gusting to {c.WindGust}," : "";
            var wind = c.WindSpeed < 15
                ? $"A {c.WindSpeed} mph breeze out of the {Compass(c.WindDirection)}{gusts}"
                : $"A stiff {c.WindSpeed} mph wind out of the {Compass(c.WindDirection)}{gusts}";

            if (c.WindChill > c.Temperature - 5)
                return $"{wind} will be noticeable but not a big factor.";

            return c.WindChill switch
            {
                < -20 => $"{wind} pushes the wind chill to {c.WindChill} °F. Frostbite can set in on exposed skin within minutes, so cover up completely.",
                < 0 => $"{wind} will make it feel like {c.WindChill} °F, so cover your face and fingers.",
                _ => $"{wind} will make it feel more like {c.WindChill} °F."
            };
        }

        // ---- The closing tip -------------------------------------------------------------------------

        private string TheTip(CommentaryConditions c) => (c.Temperature, c.Humidity) switch
        {
            ( < 15, _) => Pick(
                "Bottom line: go hard and cold, and give the wax time to cool fully before you scrape.",
                "A hard, cold wax will hold up best against snow this abrasive."),
            ( < 28, _) => Pick(
                "Bottom line: this is a forgiving window, so match your wax to the snow and you'll fly.",
                "Get the wax right today and you'll feel it on every flat."),
            ( < 34, < 65) => Pick(
                "Bottom line: pick a wax with some range, because the snow will change under you as the day goes on.",
                "A versatile wax is your friend in changing conditions like these."),
            _ => Pick(
                "Bottom line: go warm and water-repellent, and keep your structure open to move the water out.",
                "A warm-weather wax that sheds water is what keeps you gliding today.")
        };

        // ---- Helpers ---------------------------------------------------------------------------------

        private string Pick(params string[] options) => options[_random.Next(options.Length)];

        private static int Round(double? value) => (int)Math.Round(value ?? 0, MidpointRounding.AwayFromZero);

        private static string Sky(int cover) => cover switch
        {
            < 10 => "under clear blue skies",
            < 30 => "under mostly sunny skies",
            < 50 => "with a mix of sun and clouds",
            < 70 => "under cloudy skies",
            < 90 => "under mostly cloudy skies",
            _ => "under a gray, overcast sky"
        };

        private static string Compass(int degrees)
        {
            string[] points = { "north", "northeast", "east", "southeast", "south", "southwest", "west", "northwest" };
            return points[(int)Math.Round((((degrees % 360) + 360) % 360) / 45.0) % 8];
        }
    }
}
