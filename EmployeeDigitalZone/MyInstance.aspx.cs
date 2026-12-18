using BAL;
using EmployeeDigitalZone.Models;
using System;
using System.Data;
using System.Web.UI;

namespace EmployeeDigitalZone
{
    public partial class MyInstance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public string GetMyTimesheetRecords()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string data = string.Empty;
            if (!Page.IsPostBack)
            {
                TimesheetBAL ObjBAL = new TimesheetBAL();
                DataTable dt = new DataTable();
                try
                {
                    if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                    {
                        data += "<tr><td colspan='6'>No record found! </td></tr>";
                        string LoginUserDomainID = Convert.ToString(user.DomainID);
                        dt = ObjBAL.GetMyTimesheetRecord(LoginUserDomainID);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            data = string.Empty;
                            int iCount = 0;
                            foreach (DataRow drr in dt.Rows)
                            {
                                string TaskDate = drr["TaskDate"].ToString();
                                if (!string.IsNullOrEmpty(TaskDate))
                                {
                                    iCount++;
                                    string DomainId = CommonCls.Function.Encrypt(LoginUserDomainID);
                                    TaskDate = CommonCls.Function.Encrypt(TaskDate);
                                    string link = string.Format("Timesheet.aspx?DomainId={0}&TaskDate={1}", DomainId, TaskDate);
                                    string htmllink = @"<a href=" + link + ">View</a>";

                                    data += "<tr><td>" + iCount + "</td><td>" + Convert.ToDateTime(drr["TaskDate"]).ToString("dd-MMM-yyyy") + "</td><td>" + drr["InTime"].ToString() +
                                        "</td><td>" + drr["OutTime"].ToString() + "</td><td>" + drr["Status"].ToString() + "</td>" +
                                        "<td style='font-size: larger !important;'>" + htmllink + "</td></tr>";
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