using BAL;
using EmployeeDigitalZone.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class TimesheetRpt : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                UserInfoModel user = (UserInfoModel)Session["__userDetails"];
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                    TimesheetBAL objTimesheet = new TimesheetBAL();
                    this.CheckstmsAdminRights(user.DomainID);
                    DataTable dt = objTimesheet.GetRportingEmployees(user.DomainID);
                    ddlEmployee.DataSource = dt;
                    ddlEmployee.DataBind();
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Login.aspx", false);
                }
            }
        }
        private void CheckstmsAdminRights(string DomainId)
        {
            Reports_BAL ObjBAL = new Reports_BAL();
            try
            {
                Session["WorkFlowReport"] = null;
                TskRpt.Visible = false;
                var dt = ObjBAL.GetVPFAdminRights(DomainId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (dr["WorkFlowName"].ToString().ToLower() == "stmsreport")
                        {
                            TskRpt.Visible = true;
                        }
                    }
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        protected void lnkExportTimesheetReports_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            TimesheetBAL objDb = new TimesheetBAL();
            if (!(string.IsNullOrEmpty(txtFromDate.Text) || string.IsNullOrEmpty(txtToDate.Text)))
            {
                DateTime FromDate = Convert.ToDateTime(txtFromDate.Text);
                DateTime ToDate = Convert.ToDateTime(txtToDate.Text);
                
                dt = objDb.GetTimesheetReport(FromDate, ToDate);
                if (dt.Rows.Count > 0)
                {
                    Export(dt, "Timesheet");
                }
                else {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No record found.');", true);
                }
            }
            else {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('start and end date required');", true);
            }

            if (dt != null)
                dt.Dispose();
            objDb = null;
        }

        private void Export(System.Data.DataTable dt, string ReportName)
        {
            string RptTime = DateTime.Now.ToString("dd-MMM-yyyy");
            Response.Clear();
            Response.ClearContent();
            Response.ClearHeaders();
            int columnCount = dt.Columns.Count;
            Response.Buffer = true;
            Response.ContentType = "application/vnd.ms-excel";
            Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            Response.AddHeader("content-disposition", "attachment;filename=" + ReportName + "_Report_" + RptTime + ".xls");

            Response.ContentEncoding = Encoding.UTF8;
            Response.Charset = "";

            //Set Fonts
            Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            Response.Write("<BR><BR><BR>");

            //Sets the table border, cell spacing, border color, font of the text, background,
            //foreground, font height
            Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; width:20%'> <TR>");
            Response.Write("<TR>");
            Response.Write("<Td colspan=" + columnCount.ToString() + ">");
            Response.Write("<B>");
            Response.Write(ReportName + " REPORT");
            Response.Write("</B>");
            Response.Write("</Td>");
            Response.Write("</TR>");

            // Check not to increase number of records more than 65k according to excel,03
            if (dt.Rows.Count > 0)
            {
                // Get DataTable Column's Header
                foreach (DataColumn column in dt.Columns)
                {
                    //Get column headers  and make it as bold in excel columns
                    Response.Write("<Td style='background-color: #FFFF99;'>");
                    Response.Write("<B>");
                    Response.Write(column);
                    Response.Write("</B>");
                    Response.Write("</Td>");
                }

                Response.Write("</TR>");

                int rowsLength = dt.Rows.Count;
                int columnsLength = dt.Columns.Count;

                for (int j = 0; j < rowsLength; j++)
                {
                    //Write in new row
                    Response.Write("<TR>");
                    if (j < rowsLength) //if (j < rowsLength - 1)
                    {
                        for (int i = 0; i < columnsLength; i++)
                        {
                            Response.Write("<Td>");
                            Response.Write(dt.Rows[j][i].ToString());
                            Response.Write("</Td>");
                        }
                    }
                    Response.Write("</TR>");
                }

            }

            Response.Write("</Table>");
            Response.Write("</font>");
            Response.Flush();
            Response.End();
        }

        protected void lnkMgrRpt_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            DataTable dt = new DataTable();
            TimesheetBAL objDb = new TimesheetBAL();
            if (!(string.IsNullOrEmpty(txtRptFromDate.Text) || string.IsNullOrEmpty(txtRptToDate.Text)))
            {
                string MgrDomain = user.DomainID;
                DateTime FromDate = Convert.ToDateTime(txtRptFromDate.Text);
                DateTime ToDate = Convert.ToDateTime(txtRptToDate.Text);

                dt = objDb.GetMgrReport(MgrDomain, FromDate, ToDate, ddlEmployee.SelectedValue);
                if (dt.Rows.Count > 0)
                {
                    Export(dt, "Timesheet");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No record found.');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('start and end date required');", true);
            }

            if (dt != null)
                dt.Dispose();
            objDb = null;
        }
    }
}