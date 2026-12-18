using EmployeeDigitalZone.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class CEOMeet : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            Session["geturl"] = System.Web.HttpContext.Current.Request.Url.OriginalString;
            if (user!=null && user.DomainID!= null)
            {
                // string likvideos = "./video/CEO-Connect-Jan-2021_1.mp4"; //
                string likvideos = System.Configuration.ConfigurationManager.AppSettings["ceovideo"];
                ltlVideo.Text = "<video height=350,width=800, Controls controlsList='nodownload'><Source src=" + likvideos + " type=video/mp4></video>";
            }
            else
            {
                Session["UserInfo"] = null;
                Response.Redirect("Login.aspx", true);
            }

        }
        //protected void btnBack_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect("CEODashboard.aspx", true);
        //}
    }
}