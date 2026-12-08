using WaxWizard.Models;
using WaxWizard.ViewModels;
using WaxWizard_Service.Request;

namespace WaxWizard.Interfaces
{
    public interface IResultsCache
    {
        public Task<bool>CacheJsonData(WaxServiceRequest _request, string jsonData);

        public Task<string>QueryCache(WaxServiceRequest _request);

        public Task<IList<ResultsCacheViewModel>> CacheStatus();



    }
}
