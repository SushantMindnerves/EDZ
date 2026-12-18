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
    public partial class CorpAssignee : System.Web.UI.Page
    {

        BCGBAL objBCGBAL = new BCGBAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];

            if (!Page.IsPostBack)
            {
                if (user!=null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {

                    if (!string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
                    {
                        if (!objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(user.EmpCode))) && !string.IsNullOrEmpty(user.EmpCode) )
                            Response.Redirect("BCGAcknowledgement.aspx");
                    }

                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Login.aspx", false);
                }
            }
        }



        public string GetCorpAssigneeData()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string data = string.Empty;
            string UserRole = string.Empty;
            if (!Page.IsPostBack)
            {
                BAL_SSD ObjBAL = new BAL_SSD();
                DataTable dt = new DataTable();
                try
                {
                    if (user!=null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                    {
                        data += "<tr><td colspan='8'>No record found! </td></tr>";
                        ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                        string LoginMode = SessionUserCls.LoginMode;

                        if (!string.IsNullOrEmpty(LoginMode))
                        {
                            string LoginUserDomainID = Convert.ToString(user.DomainID);
                            dt = ObjBAL.GetGrdViewCORPTicketsSummary(LoginUserDomainID, LoginMode);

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
                                        RequestID = CommonCls.Function.Encrypt(RequestID);
                                        string link = string.Format("NewCorpCall.aspx?RequestID={0}&Action={1}", RequestID, "View");
                                        string htmllink = @"<a href=" + link + ">View</a>";

                                        data += "<tr><td>" + iCount + "</td><td>" + Convert.ToString(drr["Request"]) + "</td><td>" + Convert.ToString(drr["Status"]) +
                                            "</td><td>" + Convert.ToString(drr["OpenDate"]) + "</td><td>" + Convert.ToString(drr["Group"]) + "</td><td>"
                                            + Convert.ToString(drr["Contact"]) + "</td><td style='font-size: larger !important;'>" + htmllink + "</td></tr>";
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


    }
}