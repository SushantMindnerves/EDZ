using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeDigitalZone.Models
{
    public class UserInfoModel
    {

        //[Required(ErrorMessage = "Please enter password ")]
        public string Password { get; set; }
        public string EMailId { get; set; }
        public string Name { get; set; }
        public string Roles { get; set; }
        //[Display(Name = "User Name")]
        //[Required(ErrorMessage = "Please enter user name ")]
        public string DomainID { get; set; }
        public string Designation { get; set; }
        public string Manager { get; set; }
        public string Mobile { get; set; }
        public string Department { get; set; }
        public string Grade { get; set; }
        public string EmpCode { get; set; }
        public string Telephone { get; set; }
        public string location { get; set; }
        public string CompanyName { get; set; }
        public string DateOfBirth { get; set; }        
        public decimal BasicSalary { get; set; }
        public int ManagerCount { get; set; }
        public string VorS { get; set; }
        public string UserType { get; set; }
        public bool IsSuznitiAccessToVendor { get; set; } = false;
        public bool IsValidate { get; set; } = false;
    }
}