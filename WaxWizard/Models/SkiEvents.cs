using System.ComponentModel.DataAnnotations;
using WaxWizard.Data.Enum;

namespace WaxWizard.Models
{
    public class SkiEvents
    {
        [Key]
        public  int EventId { get; set; }

        public  string Name { get; set; } = string.Empty;
     
        public  string SubName { get; set; } =  string.Empty ;

        public DateTime CreateDate { get; set; }

        /// <summary>
        /// Date of the event in MMDDYYYY DATEONLY
        /// </summary>
        [DataType(DataType.Date)]
        public  DateOnly Date { get; set; }

        /// <summary>
        /// Start time of the event in HH:MM TIMEONLY
        /// </summary>
        [DataType(DataType.Time)]
        public  TimeOnly StartTime { get; set; }
             
        
        [Display(Name = "Event Discipline")]
        public  int EventDisciplineId { get; set; }

        //  a local variable to store the human readable name of the type
        //  a navigation property to show the orm what data to show
        public string? EventDisciplineName => EventDiscipline?.Name;

        //  1:1 relationship to Discipline model
        public virtual EventDisciplines? EventDiscipline { get; set; }



        [Display(Name = "Event Type")]
        public int EventTypeId { get; set; }

        //  a local variable to store the human readable name of the type
        //  a navigation property to show the orm what data to show
        public string? EventTypeName => EventType?.Name.ToString();

        //  1:1 relationship back to eventtypess model
        public virtual EventTypes? EventType { get; set; }




        [Display(Name = "Ski Area")]
        public  int SkiAreaId { get; set; }

        [DataType(DataType.Text)]
        public string? Comments { get; set; } = "";

        //  1:1 relationship back to skievents model
        public virtual SkiAreas? SkiArea { get; set; }

        //  1:1 relationship back to skievents model
        public virtual SkiAreaTypes? SkiAreaTypes { get; set; }

        public Guid EventGuid { get; set; } 

    }
}
