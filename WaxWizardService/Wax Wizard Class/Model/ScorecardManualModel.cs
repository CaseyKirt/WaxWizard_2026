using Wax_Wizard.Model;
 
namespace Scorecard.Model
{
    public class ScorecardManualModel
    {

        public EventTypes EventType { get; set; }

        public RaceDisciplines Discipline {  get; set; }

        public WaxRecType RecType { get; set; }

        public int Temperature { get; set; }

        public int Humidity { get; set; }

        public bool EnvironmentalFriction { get; set; }

        public int TemperatureDuringEvent { get; set; }

        public bool EventSize {  get; set; }

        public bool ManMadeSnow {  get; set; }
        
        public decimal SnowDuringEvent { get; set; }

        public decimal Snow4HoursBefore { get; set; }

        public decimal Snow8to4HoursBefore { get; set; }

        public decimal Snow24to8HoursBefore { get; set; }

        public decimal Snow48to25HoursBefore { get; set; }

        public decimal Snow72to48HoursBefore { get; set; }

        public eTempTrend TempSwing { get; set; }

        public int ColdestTemp8HoursBefore { get; set; }

        public SkyCondition Sky { get; set; } = SkyCondition.Overcast;

        public bool ShadedCourse { get; set; }

        // Local start time of the event. The race is assumed to run 4 hours from here.
        public TimeOnly EventStartTime { get; set; } = new TimeOnly(10, 0);

        // Factors the live forecast calculates, entered by hand for a simulation.
        public int WarmestTemp72HoursBefore { get; set; }

        public bool SustainedWind { get; set; }

        public bool WindGusts { get; set; }

        public bool ClearNightBefore { get; set; }

        public bool RainDuringEvent { get; set; }

        public bool IcyTrack { get; set; }

        // The day the simulation is run; a hypothetical race is assumed to be within two weeks of it.
        // Null means today. Not on the form: it sets the sun season, not an event date.
        public DateOnly? SimulationDate { get; set; }

    }

    // How strong the sun is at this time of the ski season (northern hemisphere).
    public enum SunSeason
    {
        EarlySeason = 0,   // November–December: low sun, little effect
        Midwinter = 1,     // January–February
        Spring = 2,        // March–April: high sun, strong effect
    }

    public static class SunSeasons
    {
        /// <summary>
        /// Season for a date. May–October is outside the ski season: it counts as midwinter, the most neutral setting,
        /// and <paramref name="outOfSeason"/> is set so the Reasons table can say so.
        /// </summary>
        public static SunSeason For(DateOnly date, out bool outOfSeason)
        {
            outOfSeason = false;
            switch (date.Month)
            {
                case 11: case 12: return SunSeason.EarlySeason;
                case 1: case 2: return SunSeason.Midwinter;
                case 3: case 4: return SunSeason.Spring;
                default: outOfSeason = true; return SunSeason.Midwinter;
            }
        }

        public static string Label(this SunSeason season) => season switch
        {
            SunSeason.EarlySeason => "Early season (Nov–Dec)",
            SunSeason.Spring => "Spring (Mar–Apr)",
            _ => "Midwinter (Jan–Feb)",
        };
    }

    // Sky cover in the standard meteorological categories (eighths of the sky covered by cloud, "oktas").
    // Sun warms the snow surface above the air temperature, so the clearer the sky the more it matters.
    public enum SkyCondition
    {
        Clear = 0,          // Sunny / clear,        0/8
        MostlyClear = 1,    // Mostly sunny,         1–2/8
        PartlyCloudy = 2,   // Partly sunny/cloudy,  3–4/8
        MostlyCloudy = 3,   // Mostly cloudy,        5–7/8
        Overcast = 4,       // Cloudy / overcast,    8/8
    }

    public static class SkyConditionText
    {
        public static string Label(this SkyCondition sky) => sky switch
        {
            SkyCondition.Clear => "Sunny / clear (0/8)",
            SkyCondition.MostlyClear => "Mostly sunny (1–2/8)",
            SkyCondition.PartlyCloudy => "Partly sunny (3–4/8)",
            SkyCondition.MostlyCloudy => "Mostly cloudy (5–7/8)",
            _ => "Overcast (8/8)",
        };

        /// <summary>
        /// Converts a forecast cloud-cover percentage to a sky category by rounding to eighths (oktas):
        /// 0-6% clear, 7-31% mostly clear, 32-56% partly cloudy, 57-93% mostly cloudy, 94-100% overcast.
        /// No data counts as overcast, so a missing forecast never adds a warmer vote.
        /// </summary>
        public static SkyCondition FromCloudPercent(double? percent)
        {
            if (percent is null) return SkyCondition.Overcast;
            int oktas = (int)Math.Round(Math.Clamp(percent.Value, 0, 100) / 12.5, MidpointRounding.AwayFromZero);
            return oktas switch
            {
                0 => SkyCondition.Clear,
                <= 2 => SkyCondition.MostlyClear,
                <= 4 => SkyCondition.PartlyCloudy,
                <= 7 => SkyCondition.MostlyCloudy,
                _ => SkyCondition.Overcast,
            };
        }

        // Full sun on the snow: clear or mostly clear.
        public static bool IsSunny(this SkyCondition sky) => sky <= SkyCondition.MostlyClear;

        // Enough sun to round off new crystals: partly cloudy or clearer.
        public static bool HasSun(this SkyCondition sky) => sky <= SkyCondition.PartlyCloudy;

    }
}
