using Geocoding.Google;
using WaxWizard.ViewModels;
using System.Web;
using Geocoding;

namespace WaxWizard.Helpers
{
    public class GeoLocate
    {

        public IEnumerable<Address> _addresses;

        public GeoLocate()
        {
            _addresses = new List<Address>();
        }

        public async Task<LocationViewModel> GetLongitudeLatitude(LocationViewModel _locationmodel)
        {
            string locationquery = string.Empty;
            decimal _latitude = 0;
            decimal _longitude = 0;

            // Assemble geocode search
            locationquery = _locationmodel.City + ' ' + _locationmodel.State;

            // Use google to geocode the city and state 
            Geocoding.IGeocoder geocoder = new GoogleGeocoder() { ApiKey = "AIzaSyC6RxH1bZMbCuWy83umfw2LlwKqndfI9eQ" };

            // Pull the first set of coords from collection
            _addresses = await geocoder.GeocodeAsync(locationquery);

            // place the long and lat into the Location Object
            _locationmodel.strLatitude = _addresses.First().Coordinates.Latitude.ToString();
            _locationmodel.strLongitude = _addresses.First().Coordinates.Longitude.ToString();


            // do we have valid latitude and longitude data

            while (string.IsNullOrEmpty(_locationmodel.strLatitude) || _locationmodel.Latitude == 0)
            {
                if (decimal.TryParse(_locationmodel.strLatitude, out _latitude) == true)
                { _locationmodel.Latitude = _latitude; };

                if (string.IsNullOrEmpty(_locationmodel.strLatitude) || _locationmodel.Latitude == 0)
                {
                    break;
                }
            }

            while (string.IsNullOrEmpty(_locationmodel.strLongitude) || _locationmodel.Longitude == 0)
            {
                if (decimal.TryParse(_locationmodel.strLongitude, out _longitude) == true) ;
                { _locationmodel.Longitude = _longitude; }

                if (string.IsNullOrEmpty(_locationmodel.strLongitude) || _locationmodel.Longitude == 0)
                {
                    Console.WriteLine("Invalid longitude! Try again.");
                }
            }

            return _locationmodel;

        }

    }
}
