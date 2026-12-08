namespace WaxWizard.Repository
{
    public class DistanceFromRepository
    {
        private const double EarthRadiusMiles = 3958.8; // Radius of the earth in miles

        public static double CalculateDistance(decimal Shoplat, decimal Shoplon, decimal Eventlat, decimal Eventlon)
        {
            // Convert latitude and longitude from degrees to radians
            var lat1Rad = DegreesToRadians((double)Shoplat);
            var lon1Rad = DegreesToRadians((double)Shoplon);
            var lat2Rad = DegreesToRadians((double)Eventlat);
            var lon2Rad = DegreesToRadians((double)Eventlon);

            // Haversine formula
            var dlat = lat2Rad - lat1Rad;
            var dlon = lon2Rad - lon1Rad;

            var a = Math.Sin(dlat / 2) * Math.Sin(dlat / 2) +
                    Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                    Math.Sin(dlon / 2) * Math.Sin(dlon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            // Calculate the distance
            return EarthRadiusMiles * c;
        }

        private static double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }


    }
}
