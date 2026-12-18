using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeDigitalZone.Models
{
    public class SuzlonUserApiResult
    {
        public bool IsActive { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string EmailId { get; set; } = string.Empty;
        public string EmpCode { get; set; } = string.Empty;
    }
}