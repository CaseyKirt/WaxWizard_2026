using WaxRequest;
using Wax_Wizard.Model;
 

namespace WaxRequest
{

    public class Event
        
    {
        // Items to be passed in from caller

        public int EventId { get; set; } = 0;
        public EventTypes EventType { get; set; } = EventTypes.CrossCountry;
        public WaxRecType RecType { get; set; } = WaxRecType.amateur;
        public RaceDisciplines Discipline { get; set; } = RaceDisciplines.Nordic;
        public string? Name { get; set; } = string.Empty;
        public string? SubName {  get; set; } = string.Empty;
        public string? EventTypeName { get; set; } = string.Empty;
        public string? DisciplineName { get; set; } = string.Empty;
        public bool? ArtificalSnow { get; set; } = false;
        public bool? DirtySnow { get; set; } = false;
        public bool? UsePasteWax { get; set; } = false;
 
        /// <summary>
        /// DateTime representing a DateTime object which is the start of the event
        /// </summary>
        public DateTime? EventDateTime {  get; set; }

        /// <summary>
        /// Start time of the event in HH:MM TIMEONLY
        /// </summary>
        public DateOnly? EventDate => EventDateTime.HasValue ? DateOnly.FromDateTime(EventDateTime.Value) : (DateOnly?)null;
        
        /// <summary>
        /// TimeOnly Start time of the event in HH:MM 24:00 Clock
        /// </summary>
        public TimeOnly? EventStartTime => EventDateTime.HasValue ? TimeOnly.FromDateTime(EventDateTime.Value) : (TimeOnly?)null;

        /// <summary>
        ///  TimeOnly representing a point in time 4 hours into the event in HH:MM 24:00 Clock
        /// </summary>
        public TimeOnly? EventEndTime
        {
            get => EventStartTime.HasValue ? EventStartTime.Value.AddHours(4) : null; // Assuming 4 hours after start
        }





    }

    
}
