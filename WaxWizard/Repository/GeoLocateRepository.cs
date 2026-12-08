using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Interfaces;
using WaxWizard.Models;
 
using WaxWizard_Service.Request;



namespace WaxWizard.Repository
{
    public class GeoLocateRepository : IGeoLocateRepository
    {
        private readonly ApplicationDbContext _context;

        public GeoLocateRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<bool> LookUpGeoDataByCityState(WaxServiceRequest _request)
        {
            if (_request._location.City is null || _request._location.State is null)
            {
                throw new ArgumentNullException("City and State must not be null.");
            }

            string _city = _request._location.City.ToUpper();
            string _state = _request._location.State.ToUpper();

            var GeoData = await _context.GeoCode
                         .Where(E => E.City.ToUpper() == _city
                                && E.StateNameShort.ToUpper() == _state
                                ).FirstOrDefaultAsync();

            if (GeoData != null)
            {
                _request._location.Longitude = GeoData.Longitude;
                _request._location.Latitude = GeoData.Latitude;
                _request._location.SkiAreaTimeZone = GeoData.TimeZone;
                _request._location.WXStation = GeoData.WXStation;
                _request._location.WXOffice = GeoData.WXOffice;

                return true;
            }

            throw new Exception("Look up of Latitue and Longitude on supplied City and State failed, check spelling of CITY and STATE, no data found in database.");
        }


        public async Task<bool> LookUpGeoDataByZipCode(WaxServiceRequest _request)
        {
            string _zip = _request._location.Zip ?? "";

            var GeoData = await _context.GeoCode
                          .Where(E => E.ZipCode == _zip
                          ).FirstOrDefaultAsync();

            if (GeoData != null)
            {
                // The recommendation continues as a city and state search, so record where this zip code is.
                _request._location.City = GeoData.City;
                _request._location.State = GeoData.StateNameShort;
                _request._location.Longitude = GeoData.Longitude;
                _request._location.Latitude = GeoData.Latitude;
                _request._location.SkiAreaTimeZone = GeoData.TimeZone;
                _request._location.WXStation = GeoData.WXStation;
                _request._location.WXOffice = GeoData.WXOffice;

                return true;
            }

            throw new Exception("Look up of Latitue and Longitude on supplied City and State failed, not found in database.");
        }


        public async Task<bool> LookUpGeoDataSkiAreaID(GeoCode _GeoCode)
        {

            var GeoData = await _context.GeoCode
                                 .Where(E => E.City.ToUpper() == _GeoCode.City.ToUpper()
                                        && E.StateNameShort.ToUpper() == _GeoCode.StateNameShort.ToUpper()
                                        ).FirstOrDefaultAsync();

            if (GeoData != null)
            {
                _GeoCode.Longitude = GeoData.Longitude;
                _GeoCode.Latitude = GeoData.Latitude;
                _GeoCode.TimeZone = GeoData.TimeZone;
                _GeoCode.WXStation = GeoData.WXStation;
                _GeoCode.WXOffice = GeoData.WXOffice;

                return true;
            }

            throw new Exception("Look up of Latitue and Longitude on supplied City and State failed, not found in database.");


        }

    }
}
