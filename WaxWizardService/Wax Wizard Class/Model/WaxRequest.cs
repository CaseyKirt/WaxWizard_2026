using Scorecard.Model;
using Wax_Wizard_Class.Model;
using Wax_Wizard_Class.Wax_Logic;
using Weatherdata.Dataset;

namespace WaxWizard_Service.Request
{
    
    /// <summary>
    /// Contains all of the data to process the request
    /// </summary>
    public class WaxServiceRequest : Event_Location
    {
        
        public WeatherDataset _weather;

        public bool WXDebug { get; set; } = false;
        public RetrieveWeatherData GetWeatherdata = RetrieveWeatherData.live;
        public ScorecardManualModel SimulationData = new ScorecardManualModel();  
        public WaxScorecardResults SimulationResults = new WaxScorecardResults();

        public WaxServiceRequest()
        {
            _weather = new WeatherDataset(); 
        }

        public enum RetrieveWeatherData {test, live, simulation}

    }
}
