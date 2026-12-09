using WaxWizard_Service.Request;
using WaxWizard.ViewModels;
using Wax_Wizard_Class.Helpers;
using WaxWizard_Service.Response;


namespace WaxWizard.Repository
{
    public class ResultsToViewModelMap
    {
        
        public ResultsToViewModelMap()
        {
     
        }

        public void MapEventData(EventQueryViewModel _eventdataset, WaxServiceRequest _request, WaxRecommendationViewModel _WaxRecModel)
        {
    
            _request._location.Event ??= new global::WaxRequest.Event();

            //    <------ Copy data into WaxWizard so it has the data it needs to run
            //    WAXWIZARD                                         DATASET
            _request._location.Event.EventDateTime = _eventdataset.EventDate.ToDateTime(_eventdataset.EventTime);
            _request._location.Name = _eventdataset.SkiAreaName;
            _request._location.Event.Name = _eventdataset.EventName;
            _request._location.Event.SubName = _eventdataset.EventNameSub;
            _request._location.City = _eventdataset.SkiAreaCity; 
            _request._location.State = _eventdataset.SkiAreaState;
            _request._location.Event.DisciplineName = _eventdataset.EventDiscipline;
            _request._location.Event.EventTypeName = _eventdataset.EventTypeName;
            _request._location.WXStation = _eventdataset.WXStation;
            _request._location.Longitude = _eventdataset.Longitude;
            _request._location.Latitude = _eventdataset.Latitude;
            _request._location.SkiAreaTimeZone = _eventdataset.SkiAreaTimeZone;

            //return viewmodel
       
            _WaxRecModel.EventName = _request._location.Event.Name;
            _WaxRecModel.EventDate = _request._location.Event.EventDate.ToString() ?? DateTime.Now.ToString();
            _WaxRecModel.EventTime = (_request._location.Event.EventStartTime ?? new TimeOnly(12,0,0)).ToString("h:mm tt");
            _WaxRecModel.EventNameSub = _request._location.Event.SubName;
            _WaxRecModel.SkiAreaCity = _request._location.City + " , "; ;
            _WaxRecModel.SkiAreaState = _request._location.State;
            _WaxRecModel.SkiAreaName = _request._location.Name;
            _WaxRecModel.EventDiscipline = _request._location.Event.DisciplineName;
            _WaxRecModel.EventTypeName = _request._location.Event.EventTypeName + " | ";

        }

        public void MapAdHocEventData(EventQueryViewModel _eventdataset, WaxServiceRequest _request, WaxRecommendationViewModel _WaxRecModel)
        {
            MapDateTimes(_request);
            _request._location.Event ??= new global::WaxRequest.Event();

            // Go pull Long, Lat, time zone, WXStation from the GeoData Table
            //    <------ Copy data into WaxWizard so it has the data it needs to run
            //    WAXWIZARD                                         DATASET

            _request._location.Event.EventId = 0000;
            _request._location.Name = "Ad-Hoc Query";  // This string triggers weather code in class BuildWaxRecommendation
            _request._location.Event.Name = _request._location.City; // set in caller
            _request._location.Event.SubName = _request._location.State; // set in caller
            _request._location.Event.DisciplineName = "";
            _request._location.Event.EventTypeName = "";

            //return viewmodel
            _WaxRecModel.EventName = _request._location?.City ?? "Not Set"; // set in caller;
            _WaxRecModel.EventNameSub = _request._location?.State ?? "Not Set"; // set in caller;
            _WaxRecModel.EventDate = _request._location?.Event.EventDate.ToString() ?? string.Empty;
            _WaxRecModel.EventTypeName = "Custom";
            _WaxRecModel.EventDiscipline = "Recommendation";
            _WaxRecModel.SkiAreaCity = "Weather Forecast As Of";
            _WaxRecModel.AsOfUtc = DateTime.UtcNow;   // shown in the visitor's time zone
            _WaxRecModel.SkiAreaState = DateTime.Now.ToString("MMM d, h:mm tt");   // fallback without JavaScript
            // No date searched: the race is "now", so show that in the visitor's time zone too.
            if (string.IsNullOrWhiteSpace(_request._adhocsearch)) _WaxRecModel.EventTimeUtc = DateTime.UtcNow;
 
        }
 
        public void MapWeatherData(WaxServiceRequest _request, WaxRecommendationViewModel _WaxRecModel)
        {
            WeatherHelper _WeatherHelper = new WeatherHelper();
 
            int _winddir = (int)Math.Round(_request._weather.Forecast._periodLimits._upToEventStart._winddirection?.EndValue ?? 0);
            int _cloudcov = (int)Math.Round(_request._weather.Forecast._periodLimits._upToEventStart._skycover?.EndValue ?? 0 );
            int _wind = (int)Math.Round(_request._weather.Forecast._periodLimits._upToEventStart._windSpeed?.EndValue ?? 0);
            int _humid = (int)Math.Round(_request._weather.Forecast._periodLimits._upToEventStart._humidity?.EndValue ?? 0);
            int _temp = (int)Math.Round(_request._weather.Forecast._periodLimits._upToEventStart._temperature?.EndValue ?? 0);
            int _snowamt = (int)Math.Round(_request._weather.Forecast._periodLimits._upToEventStart._snowfallamount?.EndValue ?? 0);
 
            _WaxRecModel.EventWeatherForecast.TempInF = _temp.ToString();
            _WaxRecModel.EventWeatherForecast.Humidity = _humid.ToString() + " %";
            _WaxRecModel.EventWeatherForecast.WindSpeed = _wind.ToString() + " mph";
            _WaxRecModel.EventWeatherForecast.WindDirection = _WeatherHelper.WindDirectionInWords(_winddir); ;
            _WaxRecModel.EventWeatherForecast.CloudCoverage = _WeatherHelper.SkyCoverInWords(_cloudcov); ;
            _WaxRecModel.EventWeatherForecast.SnowFallAmount = _snowamt.ToString() + " in";
        }

        public void MapWaxData(EventWaxRecResults Data4VM, WaxRecommendationViewModel _WaxRecModel)
        { 
            _WaxRecModel.EventComments = Data4VM.Commentary;

            _WaxRecModel.EventTime = (Data4VM._location?.Event?.EventStartTime ?? new TimeOnly(12,0,0)).ToString("h:mm tt");
          
            _WaxRecModel.EventWaxRecommendationRecreationalLevel.Name_0 = Data4VM.Recreational.SeriesBasePrep.Name ?? "Base Prep";
            _WaxRecModel.EventWaxRecommendationRecreationalLevel.URL_0 = Data4VM.Recreational.SeriesBasePrep.URL ?? "Not Set";

            if (Data4VM.Recreational.Series00.ContainsData == true)
            {
                _WaxRecModel.EventWaxRecommendationRecreationalLevel.Name_1 = Data4VM.Recreational.Series00.Name ?? "Not Set";
                _WaxRecModel.EventWaxRecommendationRecreationalLevel.URL_1 = Data4VM.Recreational.Series00.URL ?? "Not Set";
            }
            else if (Data4VM.Recreational.Series10.ContainsData == true)
            {
                _WaxRecModel.EventWaxRecommendationRecreationalLevel.Name_1 = Data4VM.Recreational.Series10.Name ?? "Not Set";
                _WaxRecModel.EventWaxRecommendationRecreationalLevel.URL_1 = Data4VM.Recreational.Series10.URL ?? "Not Set";
            }
            else if (Data4VM.Recreational.Series20.ContainsData == true)
            {
                _WaxRecModel.EventWaxRecommendationRecreationalLevel.Name_1 = Data4VM.Recreational.Series20.Name ?? "Not Set";
                _WaxRecModel.EventWaxRecommendationRecreationalLevel.URL_1 = Data4VM.Recreational.Series20.URL ?? "Not Set";
            }
            else if (Data4VM.Recreational.Series30.ContainsData == true)
            {
                _WaxRecModel.EventWaxRecommendationRecreationalLevel.Name_1 = Data4VM.Recreational.Series30.Name ?? "Not Set";
                _WaxRecModel.EventWaxRecommendationRecreationalLevel.URL_1 = Data4VM.Recreational.Series30.URL ?? "Not Set";
            }
            else 
            {
                _WaxRecModel.EventWaxRecommendationRecreationalLevel.Name_1 = Data4VM.Recreational.Series40.Name ?? "Not Set";
                _WaxRecModel.EventWaxRecommendationRecreationalLevel.URL_1 = Data4VM.Recreational.Series40.URL ?? "Not Set";
            }


            _WaxRecModel.EventWaxRecommendationProLevel.Name_0 = Data4VM.Pro.SeriesBasePrep?.Name ?? "Base Prep";
            _WaxRecModel.EventWaxRecommendationProLevel.Confidence_0 = Data4VM.Pro.SeriesBasePrep?.Confidence;
            _WaxRecModel.EventWaxRecommendationProLevel.URL_0 = Data4VM.Pro.SeriesBasePrep?.URL ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Description_0 = Data4VM.Pro.SeriesBasePrep?.Description ?? "Base Prep";

            _WaxRecModel.EventWaxRecommendationProLevel.Name_1 = Data4VM.Pro.Series00?.Name ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Confidence_1 = Data4VM.Pro.Series00?.Confidence;
            _WaxRecModel.EventWaxRecommendationProLevel.URL_1 = Data4VM.Pro.Series00?.URL ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Description_1 = Data4VM.Pro.Series00?.Description ?? "Not Set";

            _WaxRecModel.EventWaxRecommendationProLevel.Name_2 = Data4VM.Pro.Series10?.Name ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Confidence_2 = Data4VM.Pro.Series10?.Confidence;
            _WaxRecModel.EventWaxRecommendationProLevel.URL_2 = Data4VM.Pro.Series10?.URL ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Description_2 = Data4VM.Pro.Series10?.Description ?? "Not Set";

            _WaxRecModel.EventWaxRecommendationProLevel.Name_3 = Data4VM.Pro.Series20?.Name ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Confidence_3 = Data4VM.Pro.Series20?.Confidence;
            _WaxRecModel.EventWaxRecommendationProLevel.URL_3 = Data4VM.Pro.Series20?.URL ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Description_3 = Data4VM.Pro.Series20?.Description ?? "Not Set";

            _WaxRecModel.EventWaxRecommendationProLevel.Name_4 = Data4VM.Pro.Series30?.Name ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Confidence_4 = Data4VM.Pro.Series30?.Confidence;
            _WaxRecModel.EventWaxRecommendationProLevel.URL_4 = Data4VM.Pro.Series30?.URL ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Description_4 = Data4VM.Pro.Series30?.Description ?? "Not Set";

            _WaxRecModel.EventWaxRecommendationProLevel.Name_5 = Data4VM.Pro.Series40?.Name ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Confidence_5 = Data4VM.Pro.Series40?.Confidence;
            _WaxRecModel.EventWaxRecommendationProLevel.URL_5 = Data4VM.Pro.Series40?.URL ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Description_5 = Data4VM.Pro.Series40?.Description ?? "Not Set";

            _WaxRecModel.EventWaxRecommendationProLevel.Name_6 = Data4VM.Pro.Additive?.Name ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Confidence_6 = Data4VM.Pro.Additive?.Confidence;
            _WaxRecModel.EventWaxRecommendationProLevel.URL_6 = Data4VM.Pro.Additive?.URL ?? "Not Set";
            _WaxRecModel.EventWaxRecommendationProLevel.Description_6 = Data4VM.Pro.Additive?.Description ?? "Not Set";


        }

        public void MapDateTimes(WaxServiceRequest _request)
        {

            _request._location.Event ??= new global::WaxRequest.Event();

            // Set the date on the EventDateTime Property
            if (string.IsNullOrWhiteSpace(_request._adhocsearch))
            {
                // No SearchDate passed in
                _request._location.Event.EventDateTime = DateTime.Now; // no date passed in  
            }
            else
            {
             _request._location.Event.EventDateTime = DateTime.Parse(_request._adhocsearch.ToString());
             
            }

            // Set the time on the EventDateTime Property
            if (_request._location.Event.EventStartTime == TimeOnly.MinValue)
            {
                // No time included in the DateSearch String set to noon
                _request._location.Event.EventDateTime = _request._location.Event.EventDateTime.Value.AddHours(12);
            }
 
        }

    }
}
