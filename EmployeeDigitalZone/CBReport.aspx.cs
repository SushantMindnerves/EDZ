using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BAL;
using System.Data;
using EmployeeDigitalZone.CommonCls;
using System.Text;
using EmployeeDigitalZone.Models;

namespace EmployeeDigitalZone
{
    public partial class CBReport : System.Web.UI.Page
    {
        DataTable dt = null;
        CarBooking_BAL ObjBAL = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (Session["User"] == null)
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
                txtFromDate.Attributes.Add("readonly", "readonly");
                txtToDate.Attributes.Add("readonly", "readonly");

                //txtFromDate.Text = DateTime.Now.AddMonths(-1).Date.ToString("d-MMM-yyyy");
                //txtToDate.Text = Convert.ToString(DateTime.Now.Date.ToString("dd-MMMM-yyyy"));

                txtFromDate.Text = DateTime.Now.AddMonths(-1).Date.ToString("dd-MMM-yyyy");
                txtToDate.Text = Convert.ToString(DateTime.Now.Date.ToString("dd-MMM-yyyy"));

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

        public void GenerateReport()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string FromDate = txtFromDate.Text.Trim();
            string ToDate = txtToDate.Text.Trim();
            //   string txtStatus = Convert.ToString(ddlStatus.SelectedValue);

            dt = new DataTable();
            ObjBAL = new CarBooking_BAL();
            gvViewReport.DataSource = null;
            gvViewReport.DataBind();
            ViewState["dtReport"] = null;
            try
            {
                if (user!=null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                    string DomainId = Convert.ToString(user.DomainID);
                    string LoginMode = string.Empty;

                    if (Session["User"] != null)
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

                        string Id = string.Empty;
                        string StatusId = ddlStatus.SelectedValue;
                        dt = ObjBAL.GetCBReport(Id, FromDate, ToDate, StatusId);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            gvViewReport.DataSource = dt;
                            gvViewReport.DataBind();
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

        protected void lnkExportReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["dtReport"] != null)
                {
                    dt = new DataTable();
                    dt = (DataTable)(ViewState["dtReport"]);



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



        private void GetStatus()
        {
            ObjBAL = new CarBooking_BAL();
            dt = new DataTable();
            dt = ObjBAL.GetCBStatus();
            if (dt != null && dt.Rows.Count > 0)
            {
                ListItem lstItem = new ListItem();
                lstItem.Value = "0";
                lstItem.Text = "- Select All -";

                ddlStatus.DataSource = dt;
                ddlStatus.DataTextField = "Status";
                ddlStatus.DataValueField = "StatusId";
                ddlStatus.DataBind();
                ddlStatus.Items.Insert(0, lstItem);

            }
            if (dt != null)
                dt.Dispose();
            ObjBAL = null;
        }
    }
}