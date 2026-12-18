using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeDigitalZone.CommonCls
{
    public class ClsUser
    {
        /*
         * Admin
         * Assignee
         * Employee
         */
        public string LoginRole { get; set; }


        /*
         * Login As Requester
         * Login As Assignee
         */
        public string LoginMode { get; set; }

        public string VerticalId { get; set; }
        
    }
}