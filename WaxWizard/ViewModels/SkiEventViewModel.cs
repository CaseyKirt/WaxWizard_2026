using System.ComponentModel.DataAnnotations;
using WaxWizard.Models;

namespace WaxWizard.ViewModels
{
    public class SkiEventViewModel
    {
        public int EventId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string SubName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateOnly Date { get; set; }

        [DataType(DataType.Time)]
        public TimeOnly StartTime { get; set; }

        [Display(Name = "Event Discipline")]
        public int EventDisciplineId { get; set; }

        [Display(Name = "Event Type")]
        public int EventTypeId { get; set; }

        [Display(Name = "Ski Area")]
        public int SkiAreaId { get; set; }

        [DataType(DataType.Text)]
        public string? Comments { get; set; }


        public virtual EventDisciplines? EventDiscipline { get; set; }
        public virtual EventTypes? EventType { get; set; }
        public virtual SkiAreas? SkiArea { get; set; }
    }
}
