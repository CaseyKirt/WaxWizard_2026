using System.ComponentModel.DataAnnotations;
using WaxWizard.Models;

namespace WaxWizard.ViewModels
{
    public class EventListDetailsViewModel
    {
        public int EventId { get; set; }

        public string EventName { get; set; }

        public string EventSubName { get; set; }

        public DateTime CreateDate { get; set; }

        [DataType(DataType.Date)]
        public DateOnly Date { get; set; }

        [DataType(DataType.Time)]
        public TimeOnly StartTime { get; set; }

        [Display(Name = "Ski Area")]
        public int SkiAreaId { get; set; }

        [DataType(DataType.Text)]
        public string? Comments { get; set; } = "";

        public string EventDisciplineName { get; set; } 

        public string EventTypeName { get; set; }

        








    }
}
