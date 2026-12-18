using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeDigitalZone.GEO
{
    public class GeoRangeResult
    {
        public bool InRange { get; set; }
        public GeoPoint NearestPoint { get; set; }
        public double? NearestDistanceMeters { get; set; }

    }
}