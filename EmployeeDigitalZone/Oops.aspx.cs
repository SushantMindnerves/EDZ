using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class Oops : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Get the exception object.
            Exception exc = (Exception)Application["Error"];
            if (exc != null) { lblErr.Text = exc.GetBaseException().Message; }
        }

        protected void lbtnLogout_Click(object sender, EventArgs e)
        {
            Session["UserInfo"] = null;
            Response.Redirect("Login.aspx");
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Session["UserInfo"] = null;
            Response.Redirect("Login.aspx");
        }
    }
}