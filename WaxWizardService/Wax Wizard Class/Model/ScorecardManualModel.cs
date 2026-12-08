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
        
        public int SnowDuringEvent { get; set; }

        public int Snow4HoursBefore {  get; set; }

        public int Snow8to4HoursBefore { get; set; }

        public int Snow24to8HoursBefore { get; set; }

        public int Snow48to25HoursBefore { get; set; }

        public int Snow72to48HoursBefore { get; set; }

        public eTempTrend TempSwing { get; set; }

        public int ColdestTemp8HoursBefore { get; set; }


    }
}
