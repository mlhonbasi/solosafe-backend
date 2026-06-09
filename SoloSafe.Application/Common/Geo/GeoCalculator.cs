using SoloSafe.Domain.ValueObjects;

namespace SoloSafe.Application.Common.Geo
{
    public static class GeoCalculator
    {
        public static BoundingBox GetBoundingBox(double radiusKm, double lat, double lon)
        {
            var delta = radiusKm / 111;

            return new BoundingBox(lat - delta, lat + delta, lon - delta, lon + delta);
        }

        public static double DistanceKm(double lat1, double lng1, double lat2, double lng2)
        {
            var R = 6371;
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLng = (lng2 - lng1) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }
    }
}
