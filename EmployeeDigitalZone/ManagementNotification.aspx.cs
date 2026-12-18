using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class ManagementNotification : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["sMessage"] != null && Convert.ToString(Session["sMessage"]) != "")
                lbl1.Text = Convert.ToString(Session["sMessage"]);

            //Session.Abandon();
            //Session.Clear();
            //Session.RemoveAll();

        }
    }
}