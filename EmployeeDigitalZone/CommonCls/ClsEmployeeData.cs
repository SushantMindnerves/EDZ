using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeDigitalZone.CommonCls
{
    public class ClsEmployeeData
    {
        public string DomainId { get; set; }
        public string MobileNo { get; set; }
        public string AadhaarNo { get; set; }
        public Boolean IsApproved { get; set; }
        public Boolean IsPosted { get; set; }
        
        public string EmpName { get; set; }
        public string EmpCode { get; set; }

        //public int TempEmpCode { get; set; }
        public string EmailId { get; set; }
        public string AadhaarFile { get; set; }
        public string DateOfBirth { get; set; }
        public string WhatsappNo { get; set; }
        /*
       ,EmpName
      ,EmpCode
      ,DomainId
      ,EmailId
      ,MobileNo
      ,AadhaarNo
      ,AadhaarFile
      ,PanNo
      ,PanFile
      ,DateOfBirth
         */
    }

    public class ClsEmployeeDataExcel
    {
        public int TempEmpCode { get; set; }
        public Boolean ActiveStatus { get; set; }

    }
 }