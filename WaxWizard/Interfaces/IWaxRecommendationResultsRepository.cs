using WaxWizard.Models;
using WaxWizard.ViewModels;
using WaxWizard_Service.Request;

namespace WaxWizard.Interfaces
{
    public interface IWaxRecommendationResultsRepository
    {
        /*
          Define the public interface endpoint to be accessable via the api
          
            Pass in the Event Id that you want the wax recommendation for
            We will pass back a massive view model containing all items required
            to render the desired Web UI

            This is a single record so no need to enumerate

        */

        Task<WaxRecommendationViewModel> WaxRecByEventId(int EventId);


        Task<WaxRecommendationViewModel> WaxRecByCityState(string City, string State, string SearchDate);


        Task<WaxRecommendationViewModel> WaxRecByZipCode(string ZipCode, string SearchDate);

        Task<EventQueryViewModel?> QueryEventDataEventID(int EventId);


    }
}
