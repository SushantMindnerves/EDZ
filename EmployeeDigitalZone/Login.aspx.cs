
using System;
using System.Configuration;

namespace EmployeeDigitalZone
{
    public partial class Login : System.Web.UI.Page
    {       

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect(ConfigurationManager.AppSettings["Login"].ToString(), false);
        }
        
    }
}