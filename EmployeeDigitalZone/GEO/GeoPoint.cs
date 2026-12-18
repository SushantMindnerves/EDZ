using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeDigitalZone.GEO
{
    public class GeoPoint
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double distance { get; set; }
        public string Name { get; set; } // optional label
    }
}