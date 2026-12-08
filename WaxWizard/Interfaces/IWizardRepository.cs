using WaxWizard.Models;
using WaxWizard.ViewModels;
using WaxWizard_Service.Request;

namespace WaxWizard.Interfaces
{
    public interface IWizardRepository

    {
        //
        //  Define the public interface endpoint to be accessable via a HTTP GET
        //

        Task<IEnumerable<EventListViewModel>> GetEventList7Days();

        Task<IEnumerable<EventListViewModel>> GetShopEventList(Guid ShopGuid);

        Task<SkiShop?> GetShopDetails(Guid ShopGuid);

        Task<WaxRecommendationViewModel> WaxRecommendationByEventId(int EventId);

        Task<WaxRecommendationViewModel> WaxRecommendationByCityState(string City, string State, string SearchDate);

        Task<WaxRecommendationViewModel> WaxRecommendationByZipCode(string ZipCode, string SearchDate);
        
        Task<WaxServiceRequest> WaxRecByCityStateDebug(string City, string State, string SearchDate);

        Task<bool> CityStateExist(string _city, string _state);
        Task<bool> ZipCodeExist(string zipCode);

    }

}