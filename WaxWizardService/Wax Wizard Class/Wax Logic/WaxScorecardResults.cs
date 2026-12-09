
using Wax_Wizard;
using Wax_Wizard.Model;
using Wax_Wizard_Class.Wax_Logic.Wax;


namespace Wax_Wizard_Class.Wax_Logic
{
    /// <summary>
    /// This class is to be passed to the wax series logic blocks for processing
    /// it should contain the values required to make a wax selection
    /// </summary>

    public class WaxScorecardResults 
    {

        public int TempAtStart { get; set; } = 0;
        public int? TempAtEnd { get; set; }
         
        public int waxmodifier { get; set; } = 0;


        // Sum of the weighted colder (-) and warmer (+) votes before they are banded into waxmodifier.
        public int waxvotes { get; set; } = 0;

        public int humiditymodifier { get; set; } = 0;

        public int snowmodifier { get; set; } = 0;

        public int transformedsnowmodifier { get; set; } = 0;

        public int additivemodifier { get; set; } = 0;

        public int electrostaticmodifier { get; set; } = 0;

        public EventTypes eventType { get; set; } = EventTypes.CrossCountry;

        public RaceDisciplines disciplines { get; set; } = RaceDisciplines.Nordic;

        public eTempTrend TempSwing { get; set; } = eTempTrend.stable;

        public eAdditiveType AdditiveType { get; set; } = eAdditiveType.none;

        public WaxRecType waxrectype { get; set; } = WaxRecType.amateur;

        public WaxSeriesBase WaxSeriesToUse { get; set; }

        public IList<Reasoning> Reasons = new List<Reasoning>();
        

    }

 public class Reasoning
 {
        public string Value { get; set; }
        public string Description { get; set; }
        public string Effect { get; set; }
        public int EffectScore { get; set; }

        // Which way this reason pushes the wax, and by how much (-2, -1, +1). Notes have weight 0.
        public ReasonKind Kind { get; set; } = ReasonKind.Note;
        public int Weight { get; set; }

        // A few words for the one-line verdict, e.g. "fresh snow on top of the track".
        public string? Label { get; set; }

        // Parameter names match the properties so System.Text.Json can rebuild this from cached results
        public Reasoning(string value, string description, string effect, int effectScore)
        {
             Value = value;
             Description = description;
             Effect = effect;
             EffectScore = effectScore;
        }
 }

}

namespace Wax_Wizard_Class.Wax_Logic
{
    // Checked: a factor the Wizard looked at that did not move the pick, shown as "Also checked" on the results.
    public enum ReasonKind { Note = 0, Colder = 1, Warmer = 2, Total = 3, Checked = 4 }
}
