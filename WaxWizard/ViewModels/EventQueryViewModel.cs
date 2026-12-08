using Microsoft.EntityFrameworkCore;

namespace WaxWizard.ViewModels
{
    public class EventQueryViewModel
    {
        public EventQueryViewModel()
        {
        }

        public int EventID { get; set; }
        public string SkiAreaName { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;
        public string EventNameSub { get; set; } = string.Empty;
        public string EventTypeName { get; set; } = string.Empty;
        public string EventDiscipline { get; set; } = string.Empty;
        public string SkiAreaCity { get; set; } = string.Empty;
        public string SkiAreaState { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; }
        public TimeOnly EventTime { get; set; }

        public string? SkiAreaTimeZone { get; set; } = string.Empty;

        public string? WXStation { get; set; } = string.Empty;
        public string? WXOffice { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }


}
