using Wax_Wizard;
using Scorecard.Model;
using WaxWizard.Interfaces;
using WaxWizard.ViewModels;
using WaxWizard_Service.Request;
using WaxWizard_Service.Response;

namespace WaxWizard.Repository
{
    public class SimulationRepository : ISimulationRespository
    {
        public EventWaxRecResults Data4VM;         // Wax Recommendation Results
        public WaxRecommendationViewModel _WaxRecModel = new();  // Data to pass back to UI
        public WaxServiceRequest _request;  // Data for request
        public ServiceEntry _waxwizardservice;
        private ResultsToViewModelMap _vmmapper;
        
        public async Task<WaxRecommendationViewModel> WaxRecSimulation(ScorecardManualModel _model)
        {
            _request = new WaxServiceRequest();
            
            // copy the Simulation data into the model so we can pass it along
            _request.SimulationData = _model;

            // Set simulation flag so we can skip the weather look up
            _request.GetWeatherdata = WaxServiceRequest.RetrieveWeatherData.simulation;

            // run the _request data through the wax logic
             await ProcessSimulationRequest();

            // Add scorecard data to view model output
            _WaxRecModel.ScorecardResults = _request.SimulationResults;

            // View Model Data
            return _WaxRecModel;
        }

        private async Task ProcessSimulationRequest()
        {
            // This is a simulation so no event, geodata or weather data required

            // Create wax wizard service object to use
            _waxwizardservice = new ServiceEntry(_request);
            _vmmapper = new ResultsToViewModelMap();

            // Hand off processing to Wax Wizard Service
            Data4VM = await _waxwizardservice.CreateRecomendation(_request);
            
            // Map wax recommendation to the return view model                      
            _vmmapper.MapWaxData(Data4VM, _WaxRecModel);

        }


    }
}
