using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeDigitalZone.Models
{
    public class ClsResponse
    {
        public bool IsSuccess { get; set; }
        public string Msg { get; set; }
        public bool IsWarn { get; set; }
        public bool IsInfo { get; set; }
        public dynamic sData { get; set; }

    }
}