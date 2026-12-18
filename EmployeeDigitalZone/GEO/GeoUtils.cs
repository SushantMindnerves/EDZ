using EmployeeDigitalZone.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeDigitalZone.GEO
{

    public static class GeoUtils
    {
        private const double EarthRadiusMeters = 6371008.8; // WGS84 mean Earth radius in meters

        /// <summary>
        /// Returns great-circle distance between two points in meters using Haversine.
        /// </summary>

        private static readonly List<GeoPoint> AllowedCenters = new UserInfoDAL().GetGeoFencingDetails() ?? new List<GeoPoint>();

        public static double HaversineMeters(double lat1, double lon1, double lat2, double lon2)
        {
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a =
                Math.Pow(Math.Sin(dLat / 2), 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Pow(Math.Sin(dLon / 2), 2);

            double c = 2 * Math.Asin(Math.Sqrt(a));
            return EarthRadiusMeters * c;
        }

    


        public static bool IsWithinRadiusMeters(double lat, double lon, double centerLat, double centerLon, double radiusMeters)
        {
            double dLat = HaversineMeters(lat, lon, centerLat, centerLon);

            return dLat <= radiusMeters;
        }

        private static double ToRadians(double deg) => (Math.PI / 180.0) * deg;


        public static GeoRangeResult IsInRange(double userLat, double userLon, double radiusMeters = 100.0)
        {
            var result = new GeoRangeResult
            {
                InRange = false,
                NearestPoint = null,
                NearestDistanceMeters = null
            };

            // Basic sanity check
            if (userLat < -90 || userLat > 90 || userLon < -180 || userLon > 180)
                return result;

            // Fetch allowed points
            var allowedPoints = new UserInfoDAL().GetGeoFencingDetails() ?? new List<GeoPoint>();
            if (allowedPoints.Count == 0)
                return result;

            // Compute distances and find nearest
            var nearest = allowedPoints
                .Select(p => new
                {
                    Point = p,
                    Distance = GeoUtils.HaversineMeters(userLat, userLon, p.Latitude, p.Longitude)
                })
                .OrderBy(x => x.Distance)
                .FirstOrDefault();

            if (nearest != null)
            {
                result.NearestPoint = nearest.Point;
                result.NearestDistanceMeters = nearest.Distance;
                result.InRange = nearest.Distance <= radiusMeters;
            }

            //foreach ( var point in allowedPoints)
            //{
            //    bool check= IsWithinRadiusMeters(userLat, userLon, point.Latitude, point.Longitude, 2000);

            //    if (check)
            //    {
            //        Console.WriteLine("In Range");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Out of Range");
            //    }
            //}

            return result;
        }


        /// <summary>
        /// Returns true if user is within 'radiusMeters' of ANY allowed center.
        /// </summary>
        public static bool IsUserWithinAnyAllowedCenter(double userLat, double userLon, double radiusMeters = 500.0)
        {
            foreach (GeoPoint point in AllowedCenters)
            {
                double d = HaversineDistanceMeters(userLat, userLon, point.Latitude, point.Longitude);
                if (d <= radiusMeters) return true;
            }
            return false;
        }


        public static GeoPoint ClosestAllowedCenter(double userLat, double userLon)
        {
            (double lat, double lon, double dist)? best = null;
            GeoPoint closestPoint = null;
            foreach (GeoPoint point in AllowedCenters)
            {
                double d = HaversineDistanceMeters(userLat, userLon, point.Latitude, point.Longitude);
                if (best == null || d < best.Value.dist)
                {
                    best = (point.Latitude, point.Longitude, d);
                    closestPoint=point;
                    closestPoint.distance = d;
                }
            }
            return closestPoint;
        }


        // Haversine distance in meters
        public static double HaversineDistanceMeters(double lat1, double lon1, double lat2, double lon2)
        {
            double ToRad(double angle) => angle * Math.PI / 180.0;

            double dLat = ToRad(lat2 - lat1);
            double dLon = ToRad(lon2 - lon1);

            double a =
                Math.Pow(Math.Sin(dLat / 2), 2) +
                Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) * Math.Pow(Math.Sin(dLon / 2), 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return EarthRadiusMeters * c;
        }
    }



}



