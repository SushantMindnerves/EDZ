using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class EmployeeMaster
    {
        public string EMPCode { get; set; }
        public string EmpName { get; set; }
        public string DOB { get; set; }
        public string Grade { get; set; }
        public string Location { get; set; }
        public string Company { get; set; }
        public string DeptName { get; set; }
        public string EmailID { get; set; }
        public Boolean IsActive { get; set; }
        public Boolean IsHRAdmin { get; set; }
        public Decimal BasicSalary { get; set; } // Added by Manish Date 20-03-2019
        public string Emplocation { get; set; }
    }

    public class Attachment
    {
        public long? AttachId { get; set; }
        public string DomainId { get; set; }
        public string FileName { get; set; }
        public string RefName { get; set; }
        public string ActionBy { get; set; }
    }
}
