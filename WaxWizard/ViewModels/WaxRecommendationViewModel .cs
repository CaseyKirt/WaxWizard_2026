 
using Wax_Wizard_Class.Wax_Logic;
 

namespace WaxWizard.ViewModels
{
    public class WaxRecommendationViewModel
    {

        public WaxRecommendationViewModel()
        {
            EventWeatherForecast = new EventWeatherForecastViewModel();
            EventWaxRecommendationRecreationalLevel = new EventWaxRecommendationRecreationalLevel();
            EventWaxRecommendationProLevel = new EventWaxRecommendationProLevel();
            ScorecardResults = new WaxScorecardResults();
        }

        public int EventID { get; set; }
        public string SkiAreaName { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;
        public string EventNameSub { get; set; } = string.Empty; 
        public string EventTypeName { get; set; } = string.Empty;
        public string EventDiscipline { get; set; } = string.Empty;
        public string SkiAreaCity { get; set; } = string.Empty;
        public string SkiAreaState { get; set; } = string.Empty;
        public string EventDate { get; set; } = string.Empty;
        public  string EventDateForDisplay { get => MakeDate(); }
        public string EventTime { get; set; } = string.Empty;
        /// <summary>When set, the start time is "now" and the page shows it in the visitor's own time zone.</summary>
        public DateTime? EventTimeUtc { get; set; }
        /// <summary>When the forecast was fetched (ad-hoc searches); shown in the visitor's own time zone.</summary>
        public DateTime? AsOfUtc { get; set; }
        public string EventComments { get; set; } = string.Empty;
        public string WaxCommentary { get; set; } = string.Empty;

        public EventWeatherForecastViewModel EventWeatherForecast { get; set; }

        public EventWaxRecommendationRecreationalLevel EventWaxRecommendationRecreationalLevel { get; set; }

        public EventWaxRecommendationProLevel EventWaxRecommendationProLevel { get; set; }

        public WaxScorecardResults ScorecardResults;

        public string MakeDate()
        {
            DateOnly _date = DateOnly.Parse(EventDate);
                
            return _date.ToString("MMM dd").ToUpper();
      
        }



    }


}
