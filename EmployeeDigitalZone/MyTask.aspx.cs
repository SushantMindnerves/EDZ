using BAL;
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
    public partial class MyTask : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public string GetData()
        {
           
            string data = string.Empty;
            if (!Page.IsPostBack)
            {
                UserInfoModel user = (UserInfoModel)Session["__userDetails"];
                TimesheetBAL ObjBAL = new TimesheetBAL();
                DataTable dt = new DataTable();
                try
                {
                    if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                    {
                        data += "<tr><td colspan='6'>No record found! </td></tr>";
                        string LoginUserDomainID = Convert.ToString(user.DomainID);
                        dt = ObjBAL.GetPendingTimesheet(LoginUserDomainID);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            data = string.Empty;
                            int iCount = 0;
                            foreach (DataRow drr in dt.Rows)
                            {
                                string DomainId = Convert.ToString(drr["DomainId"]);
                                if (!string.IsNullOrEmpty(DomainId))
                                {
                                    iCount++;
                                    DomainId = CommonCls.Function.Encrypt(DomainId);
                                    string TaskDate = CommonCls.Function.Encrypt(drr["TaskDate"].ToString());
                                    string link = string.Format("Timesheet.aspx?DomainId={0}&TaskDate={1}", DomainId,TaskDate);
                                    string htmllink = @"<a href=" + link + ">View</a>";

                                    data += "<tr><td>" + iCount + "</td><td>" + Convert.ToString(drr["DomainId"]) + "</td><td>" + Convert.ToString(drr["EmpName"]) +
                                        "</td><td>" + Convert.ToDateTime(drr["TaskDate"]).ToString("dd-MMM-yyyy") + "</td><td>" + Convert.ToString(drr["EmailId"]) + "</td>" +
                                        "<td style='font-size: larger !important;'>" + htmllink + "</td></tr>";
                                }
                            }
                        }
                    }
                }
                catch (Exception exp)
                {
                    Response.Redirect("Login.aspx", false);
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