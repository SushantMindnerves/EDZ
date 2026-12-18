using BAL;
using EmployeeDigitalZone.CommonCls;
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
    public partial class Reports : System.Web.UI.Page
    {
        DataTable dt = null;
        BAL_SSD ObjBAL = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (Session["__userDetails"] == null)
            {
                Session.Clear();
                Session.Abandon();
                Response.Redirect("Login.aspx", false);
            }
            else
            {
                ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                if (SessionUserCls.LoginRole == "2")
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Login.aspx", false);
                }
            }

            if (!Page.IsPostBack)
            {
                FromDate.Attributes.Add("readonly", "readonly");
                ToDate.Attributes.Add("readonly", "readonly");
                FromDate.Text = DateTime.Now.AddMonths(-1).Date.ToString("dd-MMMM-yyyy");
                ToDate.Text = Convert.ToString(DateTime.Now.Date.ToString("dd-MMMM-yyyy"));

                GetStatus();
            }
        }


        protected void lnkViewReport_Click(object sender, EventArgs e)
        {
            try
            {
                GenerateReport();
            }
            catch (Exception exp)
            {
                throw exp;
            }
            finally
            {
                if (dt != null)
                    dt.Dispose();
            }
        }


        private void GetStatus()
        {
            ObjBAL = new BAL_SSD();
            dt = new DataTable();
            dt = ObjBAL.GetStatus();
            if (dt != null && dt.Rows.Count > 0)
            {
                ListItem lstItem = new ListItem();
                lstItem.Value = "0";
                lstItem.Text = "- Select All -";

                ddlStatus.DataSource = dt;
                ddlStatus.DataTextField = "Name";
                ddlStatus.DataValueField = "ID";
                ddlStatus.DataBind();
                ddlStatus.Items.Insert(0, lstItem);

            }
            if (dt != null)
                dt.Dispose();
            ObjBAL = null;
        }


        public void GenerateReport()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string txtFromDate = FromDate.Text.Trim();
            string txtToDate = ToDate.Text.Trim();
            string txtStatus = Convert.ToString(ddlStatus.SelectedValue);

            dt = new DataTable();
            ObjBAL = new BAL_SSD();
            grdViewReport.DataSource = null;
            grdViewReport.DataBind();
            ViewState["dtReport"] = null;
            try
            {
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                    string DomainId = Convert.ToString(user.DomainID);
                    string LoginMode = string.Empty;

                    if (Session["__userDetails"] != null)
                    {
                        ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                        if (SessionUserCls.LoginRole == "0")
                        {
                            LoginMode = "AdminUser";
                        }
                        else
                        {
                            LoginMode = "AssigneeUser";
                        }

                        dt = ObjBAL.GetRequestDetailsReport(DomainId, txtFromDate, txtToDate, txtStatus, LoginMode);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            grdViewReport.DataSource = dt;
                            grdViewReport.DataBind();
                            ViewState["dtReport"] = dt;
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




        private void Export(System.Data.DataTable dt)
        {
            string RptTime = DateTime.Now.ToString("dd.MMM.yyyy");
            Response.Clear();
            Response.ClearContent();
            Response.ClearHeaders();

            Response.Buffer = true;
            Response.ContentType = "application/vnd.ms-excel";
            Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            Response.AddHeader("content-disposition", "attachment;filename=RequestReport_" + RptTime + ".xls");

            Response.ContentEncoding = Encoding.UTF8;
            Response.Charset = "";

            //Set Fonts
            Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            Response.Write("<BR><BR><BR>");

            //Sets the table border, cell spacing, border color, font of the text, background,
            //foreground, font height
            Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; width:80%'> <TR>");
            Response.Write("<TR>");
            Response.Write("<Td colspan=17>");
            Response.Write("<B>");
            Response.Write("REQUESTS REPORT");
            Response.Write("</B>");
            Response.Write("</Td>");
            Response.Write("</TR>");

            // Check not to increase number of records more than 65k according to excel,03
            if (dt.Rows.Count <= 65536)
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

        protected void lnkExportReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["dtReport"] != null)
                {
                    dt = new DataTable();
                    dt = (DataTable)(ViewState["dtReport"]);

                    ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                    if (SessionUserCls != null)
                    {
                        if (SessionUserCls.VerticalId.Trim() == "2")// 2 ==> Corporate communication Services
                        {
                            dt.Columns.Remove("EstimatedCost");
                            if (dt.Columns.Contains("IsTicketViolated"))
                            {
                                dt.Columns["IsTicketViolated"].ColumnName = "TAT Adherence";
                            }
                            dt.AcceptChanges();
                        }
                    }

                    Export(dt);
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
            }
        }
    }
}