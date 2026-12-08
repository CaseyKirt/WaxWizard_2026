 
using Wax_Wizard.Model;

namespace Wax_Wizard_Class.Wax_Logic
{
    /// <summary>
    /// This class is to be passed to the wax series logic blocks for processing
    /// it should contain the values required to make a wax selection
    /// </summary>

    public class WaxScorecardResults
    {

        public int TempAtStart = 0;

        public int waxmodifier = 0;

        public int humiditymodifier = 0;

        public int snowmodifier = 0;

        public int transformedsnowmodifier = 0;

        public int additivemodifier = 0;

        public int electrostaticmodifier = 0;

        public EventTypes eventType = EventTypes.Nordic;

        public RaceDisciplines disciplines = RaceDisciplines.Nordic;

        public eTempTrend TempSwing { get; set; } = eTempTrend.stable;

        public eAdditveType AdditiveType { get; set; } = eAdditveType.none;

        public WaxRecType waxrectype { get; set; } = WaxRecType.amateur;

        public WaxSeriesBase WaxSeriesToUse { get; set; }
    }



}
