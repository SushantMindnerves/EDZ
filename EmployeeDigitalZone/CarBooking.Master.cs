using BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EmployeeDigitalZone.CommonCls;
using EmployeeDigitalZone.Models;

namespace EmployeeDigitalZone
{
    public partial class CarBookingMst : System.Web.UI.MasterPage
    {
       // BAL_SSD ObjBAL = null;
     //   DataTable dt = null;
        

        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];

            if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
            {
                //lnkDashboard.Visible = true;
            }
            else
            {
                //lnkDashboard.Visible = false;
            }

            if (!Page.IsPostBack)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(user.Name)))
                    //lblHEmpCode.Text = Convert.ToString(user.Name);

                lblFY.Text = DateTime.Now.ToString("yyyy");

               // ClsUser SessionUserCls = (ClsUser)(Session["User"]);

             //   ClsUser SessionUserCls = new ClsUser();
                string domainId = Convert.ToString(user.DomainID);

                if (this.IsAdmin(domainId))
                {
                    lnkAllBooking.Visible = true;
                    lnkCBRequestReport.Visible = true;
                }
                else
                {
                    lnkAllBooking.Visible = false;
                    lnkCBRequestReport.Visible = false;
                }

                //if (Session["User"] == null)
                //    GetAssigneeDetails();

                //if (Session["User"] != null)
                //{
                //    ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                //    if (SessionUserCls.LoginRole == "0")//Admin
                //    {
                //        lnkAssignee.Visible = true;
                //        lnkRequestReport.Visible = true;
                //    }
                //    else if (SessionUserCls.LoginRole == "1") //assignee
                //    {
                //        lnkAssignee.Visible = true;
                //        lnkRequestReport.Visible = true;
                //    }
                //    else if (SessionUserCls.LoginRole == "2")
                //    {
                //        lnkRequestReport.Visible = false;
                //        lnkAssignee.Visible = false;
                //    }
                //}
                //else
                //{
                //    lnkCreateNewRequest.Visible = false;
                //    lnkAssignee.Visible = false;
                //    lnkMyRequest.Visible = false;
                //    lnkRequestReport.Visible = false;
                //}
            }

        }

        private bool IsAdmin(string domainId)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            bool flag = false;
            CarBooking_BAL objCarBookingDetailsAdmin_BAL = new CarBooking_BAL();
            if (user!=null && user.DomainID != null)
            {
                DataTable dt = new DataTable();
                string cityId = "";
                dt = objCarBookingDetailsAdmin_BAL.GetCBAdminUser(domainId, cityId);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        flag = true;
                      //  var location = dt.Rows[0]["LOCATION"].ToString();
                       // Session["Location"] = location;
                    }
                }
            }
            return flag;
        }

        //private void GetAssigneeDetails()
        //{
        //    ClsUser SessionUserCls = new ClsUser();

        //    ObjBAL = new BAL_SSD();
        //    dt = new DataTable();
        //    try
        //    {
        //        string LoginDomainID = Convert.ToString(Session["domainId"]);
        //        dt = ObjBAL.GetAssigneeDetails(LoginDomainID);
        //        string Role = string.Empty;
        //        if (dt != null && dt.Rows.Count > 0)
        //        {
        //            SessionUserCls.VerticalId = Convert.ToString(dt.Rows[0]["VerticalId"]);

        //            if (dt.Rows[0]["IsAdmin"] != null)
        //            {
        //                Role = Convert.ToString(dt.Rows[0]["IsAdmin"]);
        //                if (!string.IsNullOrEmpty(Role) && Role.Trim() == "True")
        //                {
        //                    Role = "0";//Admin
        //                    SessionUserCls.LoginMode = "AdminUser";
        //                    //Session["LoginMode"] = "AdminUser";
        //                    lnkAssignee.Visible = true;
        //                }
        //                else
        //                {
        //                    Role = "1";//Assignee   
        //                    //Session["LoginMode"] = "AffectedUser";
        //                    SessionUserCls.LoginMode = "AffectedUser";
        //                    lnkAssignee.Visible = true;
        //                }
        //            }
        //            else
        //            {
        //                Role = "1";//Assignee
        //                SessionUserCls.LoginMode = "AffectedUser";
        //                //Session["LoginMode"] = "AffectedUser";
        //                lnkAssignee.Visible = true;
        //            }

        //            SessionUserCls.LoginRole = Role; ;
        //            Session["LoginRole"] = Role;
        //        }
        //        else
        //        {
        //            Role = "2";//Affected end User/Requester
        //            //Session["LoginMode"] = "AffectedUser";
        //            //Session["LoginRole"] = Role;
        //            SessionUserCls.LoginRole = Role;
        //            SessionUserCls.LoginMode = "AffectedUser";
        //            lnkRequestReport.Visible = false;
        //            lnkAssignee.Visible = false;
        //        }

        //        Session["User"] = SessionUserCls;

        //    }
        //    catch (Exception exp)
        //    {
        //        throw exp;
        //    }
        //    finally
        //    {
        //        if (dt != null)
        //            dt.Dispose();
        //        ObjBAL = null;
        //    }
        //}
        //protected void lnkLogout_Click(object sender, EventArgs e)
        //{
        //    Session.Clear();
        //    Session.Abandon();
        //    Response.Redirect("Login.aspx?signasdifusr=true", false);
        //}

        protected void lnkAssignee_Click(object sender, EventArgs e)
        {
        //    if (Session["User"] != null)
        //    {
        //        ClsUser SessionUserCls = (ClsUser)(Session["User"]);
        //        if (SessionUserCls.LoginRole == "0")
        //        {
        //            SessionUserCls.LoginMode = "AdminUser";
        //        }
        //        else
        //        {
        //            SessionUserCls.LoginMode = "AssigneeUser";
        //        }

        //        Session["User"] = SessionUserCls;
        //        Response.Redirect("Assignee.aspx", false);
        //    }
        //    else
        //    {
        //        Session.Clear();
        //        Session.Abandon();
        //        Response.Redirect("Login.aspx", false);
        //    }
        }

        protected void lnkMyRequest_Click(object sender, EventArgs e)
        {
        //    if (Session["User"] != null)
        //    {
        //        ClsUser SessionUserCls = (ClsUser)(Session["User"]);
        //        SessionUserCls.LoginMode = "AffectedUser";
        //        Session["User"] = SessionUserCls;
        //        Response.Redirect("CallList.aspx", false);
        //    }
        //    else
        //    {
        //        Session.Clear();
        //        Session.Abandon();
        //        Response.Redirect("Login.aspx", false);
        //    }
        }

        protected void lnkCreateNewRequest_Click(object sender, EventArgs e)
        {
        //    if (Session["User"] != null)
        //    {
        //        ClsUser SessionUserCls = (ClsUser)(Session["User"]);
        //        SessionUserCls.LoginMode = "AffectedUser";
        //        Session["User"] = SessionUserCls;
        //        Response.Redirect("NewCall.aspx", false);
        //    }
        //    else
        //    {
        //        Session.Clear();
        //        Session.Abandon();
        //        Response.Redirect("Login.aspx", false);
        //    }
        }

       

        protected void lnkAllBooking_Click(object sender, EventArgs e)
        {
            Response.Redirect("AllBooking.aspx", false);
        }

        protected void lnkMyBooking_Click(object sender, EventArgs e)
        {
            Response.Redirect("MyBooking.aspx", false);
        }

        protected void lnkCreateNewRequest_Click1(object sender, EventArgs e)
        {
            Response.Redirect("CarBooking.aspx", false);
        }

        protected void lnkCBRequestReport_Click1(object sender, EventArgs e)
        {
            Response.Redirect("CBReport.aspx", false);
        }
    }
}