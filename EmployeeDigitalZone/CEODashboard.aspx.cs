using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class CEODashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void imgbuttonceovideo_Click(object sender, ImageClickEventArgs e)
        {
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "OpenWindow", "window.open('" + System.Configuration.ConfigurationManager.AppSettings["ceovideopath"].ToString() + "','_newtab','height=350,width=710,top=150,left=150,status=no,toolbar=no,menubar=no,location=no,scrollbars=no,resizable=no,copyhistory=false');", true);
            Response.Redirect("CEOMeet.aspx", true);
        }

        protected void btnquetionandsugg_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("CEOQuesSugg.aspx", true);
        }
    }
}