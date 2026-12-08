using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WaxWizard.Models;
using System.Globalization;

namespace WaxWizard.ViewModels
{
    public class EventListViewModel : EventListDetailsViewModel
    {
        public EventListViewModel()
        {
            
        }

        //public int SkiAreaId { get; set; }

        public string Name { get; set; } = string.Empty;


        public string? Address { get; set; } = null;

        public string? City { get; set; } = null;

        public string? State { get; set; } = null;

        public string EventDateForDisplay { get => MakeDate(); }
        public string EventMonthForDisplay { get => MakeMonth(); }

        [DataType(DataType.PostalCode)]
        public string Zip { get; set; } = string.Empty;

        [DataType(DataType.Url)]
        public string? Url { get; set; } = null;

        public string? SkiAreaTypeName { get; set; }

        //  many to one relationship with ski events, a ski area may have zero or many events
        //  need this to be its own view model
        //public ICollection<SkiEvents> Events { get; set; } = new List<SkiEvents>();

        private string MakeDate()
        {
            //DateOnly _date = Date;
            string _date = string.Empty;

            _date = Date.Day.ToString();

            return _date; 

        }
        private string MakeMonth()
        {
            DateOnly _date = Date;

            return _date.ToString("MMM", CultureInfo.CreateSpecificCulture("en-us"));

        }

    }
}
