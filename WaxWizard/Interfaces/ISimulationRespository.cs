using Scorecard.Model;
using WaxWizard.ViewModels;


namespace WaxWizard.Interfaces
{
    public interface ISimulationRespository
    {
        Task<WaxRecommendationViewModel> WaxRecSimulation(ScorecardManualModel _model);

    }
}
