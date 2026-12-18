using BAL;
using EmployeeDigitalZone.CommonCls;
using EmployeeDigitalZone.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class CallList_CorpCom : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            //-->LoginMode
            //0)AdminUser
            //1)AssigneeUser
            //2)AffectedUser

            if (!Page.IsPostBack)
            {
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                    //ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                    //SessionUserCls.LoginMode = "AffectedUser";
                    //Session["User"] = SessionUserCls;
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Login.aspx", false);
                }
            }
        }

        public string GetData()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string data = string.Empty;
            if (!Page.IsPostBack)
            {
                BAL_SSD ObjBAL = new BAL_SSD();
                DataTable dt = new DataTable();
                try
                {
                    if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                    {
                        data += "<tr><td colspan='7'>No record found! </td></tr>";
                        ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                        string LoginMode = "AffectedUser";
                        if (!string.IsNullOrEmpty(LoginMode))
                        {
                            string LoginUserDomainID = Convert.ToString(user.DomainID);
                            dt = ObjBAL.GetGrdViewTicketsSummary_Corp(LoginUserDomainID, LoginMode);
                            if (dt != null && dt.Rows.Count > 0)
                            {
                                data = string.Empty;
                                int iCount = 0;
                                foreach (DataRow drr in dt.Rows)
                                {
                                    string RequestID = Convert.ToString(drr["Request"]);
                                    if (!string.IsNullOrEmpty(RequestID))
                                    {
                                        iCount++;
                                        RequestID = EmployeeDigitalZone.CommonCls.Function.Encrypt(RequestID);
                                        string link = string.Format("NewCall_Corp.aspx?RequestID={0}&Action={1}", RequestID, "View");
                                        string htmllink = @"<a href=" + link + ">View</a>";

                                        data += "<tr><td>" + iCount + "</td><td>" + Convert.ToString(drr["Request"]) + "</td><td>" + Convert.ToString(drr["Status"]) +
                                            "</td><td>" + Convert.ToString(drr["OpenDate"]) + "</td><td>" + Convert.ToString(drr["Group"]) + "</td><td>" +
                                            Convert.ToString(drr["Contact"]) + "</td><td style='font-size: larger !important;'>" + htmllink + "</td></tr>";
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception exp)
                {
                    throw exp;
                }
                finally
                {
                    if (dt != null)
                        dt.Dispose();
                    ObjBAL = null;
                }

            }
            return data;
        }

        protected void lnkMyRequest_Click(object sender, EventArgs e)
        {
            if (Session["User"] != null)
            {

                ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                SessionUserCls.LoginMode = "AffectedUser";
                Session["User"] = SessionUserCls;
                Response.Redirect("CallList_CorpCom.aspx", false);
            }
            else
            {
                Session.Clear();
                Session.Abandon();
                Response.Redirect("Login.aspx", false);
            }
        }

        protected void lnkCreateNewRequest_Click(object sender, EventArgs e)
        {
            if (Session["User"] != null)
            {

                ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                SessionUserCls.LoginMode = "AffectedUser";
                Session["User"] = SessionUserCls;
                Response.Redirect("NewCall_Corp.aspx", false);
            }
            else
            {
                Session.Clear();
                Session.Abandon();
                Response.Redirect("Login.aspx", false);
            }
        }
    }
}