using EmployeeDigitalZone.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class CEO : System.Web.UI.MasterPage
    {
        public UserInfoModel user;
        protected void Page_Load(object sender, EventArgs e)
        {
            user = (UserInfoModel)Session["__userDetails"];
            if (user == null || string.IsNullOrEmpty(user.EmpCode))
            {
                //  Response.Redirect("Login.aspx", false);
                //   Response.Redirect("CallList.aspx", false);
            }
          
            if (!Page.IsPostBack)
            {
            }
        }

        //protected void lnkLogout_Click(object sender, EventArgs e)
        //{
        //    Session.Clear();
        //    Session.Abandon();
        //    Response.Redirect("Login.aspx?signasdifusr=true", false);
        //}
    }
}