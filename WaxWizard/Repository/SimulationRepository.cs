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
        public async Task<WaxRecommendationViewModel> WaxRecSimulation(ScorecardManualModel _model)
        {
            var waxRecModel = new WaxRecommendationViewModel();  // Data to pass back to UI

            var request = new WaxServiceRequest
            {
                // copy the Simulation data into the model so we can pass it along
                SimulationData = _model,

                // Set simulation flag so we can skip the weather look up
                GetWeatherdata = WaxServiceRequest.RetrieveWeatherData.simulation
            };

            // run the request data through the wax logic.
            // This is a simulation so no event, geodata or weather data required
            var waxwizardservice = new ServiceEntry(request);
            EventWaxRecResults results = await waxwizardservice.CreateRecomendation(request);

            // Map wax recommendation to the return view model
            new ResultsToViewModelMap().MapWaxData(results, waxRecModel);

            // Add scorecard data to view model output
            waxRecModel.ScorecardResults = request.SimulationResults;

            return waxRecModel;
        }
    }
}
