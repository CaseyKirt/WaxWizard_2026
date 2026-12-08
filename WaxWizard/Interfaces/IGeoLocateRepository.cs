using WaxWizard_Service.Request;
using WaxWizard.Models;
 

namespace WaxWizard.Interfaces
{
    public interface IGeoLocateRepository
    {

        public Task<bool> LookUpGeoDataByCityState(WaxServiceRequest _request);

        public Task<bool> LookUpGeoDataByZipCode(WaxServiceRequest _request);

        public Task<bool> LookUpGeoDataSkiAreaID(GeoCode _GeoCode);

    }
}
