using BAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using EmployeeDigitalZone.Models;

namespace EmployeeDigitalZone
{
    public partial class WorkFlowReports : System.Web.UI.Page
    {
        DBMethods objDB = new DBMethods();
        public static List<EMPRHDetail> lstEMPRHDetail;

        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            noData.Visible = false;
            lstEMPRHDetail = null;
            if (!Page.IsPostBack)
            {
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)) && Session["WorkFlowReport"] != null)
                {
                    fieldSetvfpDeclarationReport.Visible = false;
                    fieldSalaryReimbursementDeclarationReport.Visible = false;
                    fieldEmployeeSalaryReimbursementDeclarationReport.Visible = false;
                    FieldsetAadharCardDataReport.Visible = false;
                    FieldEmployeeDataUpload.Visible = false;
                    fieldSetSuPDeclarationReport.Visible = false;

                    List<WorkFlowReport> lstWorkFlow = (List<WorkFlowReport>)Session["WorkFlowReport"];
                    if (lstWorkFlow != null && lstWorkFlow.Count > 0)
                    {
                        PopulateReports(lstWorkFlow);
                    }

                    txtToDateESR.Attributes.Add("readonly", "readonly");
                    txtToDateESR.Text = DateTime.Now.AddMonths(-1).Date.ToString("dd-MMMM-yyyy");

                    txtFromDateESR.Attributes.Add("readonly", "readonly");
                    txtFromDateESR.Text = DateTime.Now.AddMonths(-1).Date.ToString("dd-MMMM-yyyy");

                    FromDate.Attributes.Add("readonly", "readonly");
                    FromDate.Text = DateTime.Now.AddMonths(-1).Date.ToString("dd-MMMM-yyyy");


                    FromDateNew.Attributes.Add("readonly", "readonly");
                    FromDateNew.Text = DateTime.Now.AddMonths(-1).Date.ToString("dd-MMMM-yyyy");


                    if (ddlReportType != null && ddlReportType.Items.Count > 0)
                    {
                        ddlReportType.SelectedValue = "MONTHLY";
                        divFromDate.Visible = true;
                    }


                    if (ddlSupReport != null && ddlSupReport.Items.Count > 0)
                    {
                        ddlReportType.SelectedValue = "MONTHLY";
                        divFromDateNew.Visible = true;
                    }

                    string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yyyy") : DateTime.Now.ToString("yyyy"));
                    string CurrentFIYear = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;
                    Session["CurrentFIYear"] = CurrentFIYear;

                    string prefyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.ToString("yyyy") : DateTime.Now.AddYears(-1).ToString("yyyy"));
                    string PreviousFIYear = Convert.ToString(Convert.ToInt16(prefyrYear) - 1) + "-" + prefyrYear;
                    Session["PreviousFIYear"] = PreviousFIYear;


                    DataTable dtAadhar = GetEmployeeAadharCardData();
                    if (dtAadhar != null && dtAadhar.Rows.Count > 0)
                    {
                        gdEmployeeDetail.DataSource = dtAadhar;
                        gdEmployeeDetail.DataBind();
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


        public DataTable GetEmployeeAadharCardData()
        {
            DataTable dtAadhar = null;
            if (Session["WorkFlowReport"] != null)
            {
                List<WorkFlowReport> lstWorkFlow = (List<WorkFlowReport>)Session["WorkFlowReport"];
                if (lstWorkFlow != null && lstWorkFlow.Count > 0)
                {
                    int ICount = lstWorkFlow.Where(n => n.WorkFlowName.Equals("EmployeeAadharCardDetails")).Count();
                    if (ICount != 0)
                    {
                        BAL.BAL_SSD ObjBAL = new BAL.BAL_SSD();
                        dtAadhar = new DataTable();
                        dtAadhar = ObjBAL.GetEmployeeAadharCardData();
                    }
                }
            }

            return dtAadhar;

        }


        protected void gdEmployeeDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (e.CommandName == "Select")
            {

                int rowIndex = int.Parse(e.CommandArgument.ToString());
                string EmpCode = Convert.ToString(this.gdEmployeeDetail.DataKeys[rowIndex]["EmpCode"]);
                if (!string.IsNullOrEmpty(Convert.ToString(user.DomainID)) && !string.IsNullOrEmpty(EmpCode))
                {
                    string AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["AadharAttachmentFolder"].ToString();
                    string sFileName = string.Format("{0}{1}", Convert.ToString(EmpCode), ".*");
                    if (Directory.Exists(AttachmentFolder))
                    {
                        string[] filePaths = Directory.GetFiles(AttachmentFolder, sFileName);
                        foreach (string filePath in filePaths)
                        {
                            Response.ContentType = ContentType;
                            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
                            Response.WriteFile(filePath);
                            Response.End();
                        }
                    }
                }
            }
        }


        protected void gdEmployeeDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                DataTable dtAadhar = GetEmployeeAadharCardData();
                if (dtAadhar != null && dtAadhar.Rows.Count > 0)
                {
                    gdEmployeeDetail.PageIndex = e.NewPageIndex;
                    gdEmployeeDetail.DataSource = dtAadhar;
                    gdEmployeeDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        private void PopulateReports(List<WorkFlowReport> lstWorkFlow)
        {
            foreach (var item in lstWorkFlow)
            {
                if (item.WorkFlowName == "VPFDeclaration")
                {
                    fieldSetvfpDeclarationReport.Visible = true;
                }
                else if (item.WorkFlowName == "SuperannuationDeclaration")
                {
                    fieldSetSuPDeclarationReport.Visible = true;
                }
                else if (item.WorkFlowName.ToUpper().Trim() == "SalaryReimbursementDeclaration".ToUpper().Trim())
                {
                    fieldSalaryReimbursementDeclarationReport.Visible = true;
                    fieldEmployeeSalaryReimbursementDeclarationReport.Visible = true;
                    FieldEmployeeDataUpload.Visible = true;
                  
                }

                else if (item.WorkFlowName.ToUpper().Trim() == "EmployeeAadharCardDetails".ToUpper().Trim())
                {
                    FieldsetAadharCardDataReport.Visible = true;
                }

                //FieldsetAadharCardDataReport

                //if (item.WorkFlowName == "OtherReport")
                //{
                //    fieldSetOtherReport.Visible = true;
                //}

            }
        }

        //protected void ddlReportType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlReportType != null && ddlReportType.SelectedValue != "")
        //    {
        //        string sValue = ddlReportType.SelectedValue.ToUpper();
        //        if (sValue == "MONTHLY")
        //            divFromDate.Visible = true;
        //        else
        //            divFromDate.Visible = false;
        //    }
        //}

        protected void lnkExportReport_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            DataTable dt = new DataTable();
            string txtFromDate = FromDate.Text.Trim();
            string ReportType = Convert.ToString(ddlReportType.SelectedValue);
            Reports_BAL ObjBAL = new Reports_BAL();
            try
            {
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                    string DomainId = Convert.ToString(user.DomainID);
                    string CurrentFIYear = Convert.ToString(Session["CurrentFIYear"]);
                    string PreviousFIYear = Convert.ToString(Session["PreviousFIYear"]);
                    dt = ObjBAL.GetVPFReport(PreviousFIYear, CurrentFIYear, txtFromDate, ReportType);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        string ReportName = "VPF " + ReportType;
                        Export(dt, ReportName);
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


        protected void lnkExportSuPReport_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            DataTable dt = new DataTable();
            string txtFromDateNew = FromDateNew.Text.Trim();
            string ReportType = Convert.ToString(ddlSupReport.SelectedValue);
            Reports_BAL ObjBAL = new Reports_BAL();
            try
            {
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                    string DomainId = Convert.ToString(user.DomainID);
                    string CurrentFIYear = Convert.ToString(Session["CurrentFIYear"]);
                    string PreviousFIYear = Convert.ToString(Session["PreviousFIYear"]);
                    dt = ObjBAL.GetSuperannuationReport(PreviousFIYear, CurrentFIYear, txtFromDateNew, ReportType);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        string ReportName = "Superannuation" + ReportType;
                        Export(dt, ReportName);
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


        private void Export(System.Data.DataTable dt, string ReportName)
        {
            string RptTime = DateTime.Now.ToString("dd.MMM.yyyy");
            Response.Clear();
            Response.ClearContent();
            Response.ClearHeaders();
            int columnCount = dt.Columns.Count;
            Response.Buffer = true;
            Response.ContentType = "application/vnd.ms-excel";
            Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            Response.AddHeader("content-disposition", "attachment;filename=" + ReportName + "_REPORT_" + RptTime + ".xls");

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

        protected void lnkExportSalaryReimbursementReports_Click(object sender, EventArgs e)
        {
            string excelName = string.Empty;
            DataTable dtResult = new DataTable();
            Reports_BAL objBAL = new Reports_BAL();

            DateTime RequestDateFrom = (txtFromDateESR.Text == string.Empty ? DateTime.MinValue : Convert.ToDateTime(txtFromDateESR.Text));
            DateTime RequestDateTo = (txtToDateESR.Text == string.Empty ? DateTime.MinValue : Convert.ToDateTime(txtToDateESR.Text));

            if (ddlSRDReportType.SelectedValue.Equals("ER", StringComparison.OrdinalIgnoreCase))
            {
                excelName = "EMPRhDetail_" + System.DateTime.Now.ToString("dd-MMM-yy") + ".xls";

                dtResult = objBAL.GetRHComponentForGrade(RequestDateFrom, RequestDateTo);
                if (dtResult != null && dtResult.Rows.Count > 0)
                {
                    Export(dtResult, excelName);
                }
            }
            else if (ddlSRDReportType.SelectedValue.Equals("Child Report", StringComparison.OrdinalIgnoreCase))
            {
                excelName = "EMPChildDetail_" + System.DateTime.Now.ToString("dd-MMM-yy") + ".xls";
                dtResult = objBAL.GetChildDetail(RequestDateFrom, RequestDateTo);
                if (dtResult != null && dtResult.Rows.Count > 0)
                {
                    Export(dtResult, excelName);
                }
            }

            if (dtResult != null)
                dtResult.Dispose();
            objBAL = null;
        }
        protected void SearchEmployeeSalaryReimbursementDeclarationByDomainId_Click(object sender, EventArgs e)
        {
            string EmployeeCode = EmpCode.Text;
            if (!string.IsNullOrEmpty(Convert.ToString(EmployeeCode)))
            {
                GetRHComponentForGradeReport(EmployeeCode);
            }

        }
        private void GetRHComponentForGradeReport(string EmpCode)
        {
            ManageRH_BAL objManageRH_BAL = new ManageRH_BAL();

            EMPRHDetailList objEMPRHDetailList = objManageRH_BAL.GetRHComponentForGradeReport(EmpCode);
            var a = objEMPRHDetailList;
            lstEMPRHDetail = objEMPRHDetailList.lstEMPRHDetail;
            if (lstEMPRHDetail.Count == 0)
            {
                noData.Visible = true;
            }
            else
            {
                noData.Visible = false;
            }

        }


        protected void UploadExcel_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (ExcelFileUpload.HasFile)
            //    {
            //        string extension = Path.GetExtension(ExcelFileUpload.PostedFile.FileName);
            //        if (extension.Trim() == ".xls" || extension.Trim() == ".xlsx")
            //        {
            //            string path = ConfigurationManager.AppSettings["AttachmentFolder"].ToString() + "\\EmpDataExcelFile";
            //            //if (!Directory.Exists(Server.MapPath("~/EmpDataExcelFile")))
            //            if (!Directory.Exists(Server.MapPath(path)))
            //            //if (!Directory.Exists(path))
            //            {
            //                //Directory.CreateDirectory(Server.MapPath("~/EmpDataExcelFile"));
            //                Directory.CreateDirectory(Server.MapPath(path));
            //            }
            //            else
            //            {
            //                //Array.ForEach(Directory.GetFiles(Server.MapPath("~/EmpDataExcelFile/")), File.Delete);
            //                Array.ForEach(Directory.GetFiles(Server.MapPath(path)), File.Delete);
            //                //Array.ForEach(Directory.GetFiles(path), File.Delete);
            //            }
            //            //string excelPath = string.Format("{0}/{1}", Server.MapPath("~/EmpDataExcelFile"), ExcelFileUpload.PostedFile.FileName);
            //            string excelPath = string.Format("{0}/{1}", Server.MapPath(path), ExcelFileUpload.PostedFile.FileName);
            //            // string excelPath = string.Format("{0}/{1}", path, ExcelFileUpload.PostedFile.FileName);
            //            ExcelFileUpload.SaveAs(excelPath);
            //            var existingFile = new FileInfo(excelPath);
            //            // Open and read the XlSX file.
            //            List<ClsEmployeeDataExcel> lstempdata = new List<ClsEmployeeDataExcel>();
            //            using (ExcelPackage package = new ExcelPackage(existingFile))
            //            {
            //                // Get the work book in the file
            //                ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
            //                int rows = worksheet.Dimension.Rows; // 20
            //                int columns = worksheet.Dimension.Columns; // 7
            //                if (columns == 2)
            //                {
            //                    // loop through the worksheet rows and columns
            //                    for (int i = 2; i <= rows; i++)
            //                    {
            //                        //for (int j = 1; j <= columns; j++)
            //                        //{
            //                        ClsEmployeeDataExcel cls = new ClsEmployeeDataExcel();
            //                        cls.TempEmpCode = Convert.ToInt32(worksheet.Cells[i, 1].Value.ToString());
            //                        //cls.ActiveStatus = Convert.ToBoolean(worksheet.Cells[i, 2].Value.ToString());
            //                        cls.ActiveStatus = Convert.ToBoolean(Convert.ToInt16(worksheet.Cells[i, 2].Value.ToString()));
            //                        lstempdata.Add(cls);
            //                        //}
            //                    }
            //                }
            //                var objJson = JsonConvert.SerializeObject(lstempdata);
            //                TimesheetDAL objDal = new TimesheetDAL();
            //                var res = objDal.InsertExcelData(objJson);
            //                if (res > 0)
            //                {
            //                    string message = "Excel Data Uploaded Successfully";
            //                    ShowScriptMessage(message);
            //                }
            //            }
            //        }

            //        else
            //        {
            //            string message = "Wrong File Uploaded";
            //            ShowScriptMessage(message);
            //        }
            //    }
            //    else
            //    {
            //        string message = "Please Upload The Excel File";
            //        ShowScriptMessage(message);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ShowScriptMessage(ex.Message);
            //}
        }
      

        public void ShowScriptMessage(string sMessage)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("<script type = 'text/javascript'>");
            sb.Append("window.onload=function(){");
            sb.Append("alert('");
            sb.Append(sMessage);
            sb.Append("')};");
            sb.Append("</script>");
            ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sb.ToString());
        }

        protected void DownloadExcel_Click(object sender, EventArgs e)
        {

            //var fileName = "EmployeeData.xlsx";
            //using (var package = new OfficeOpenXml.ExcelPackage(fileName))
            //{
            //    var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == "Attempts");
            //    worksheet = package.Workbook.Worksheets.Add("Assessment Attempts");
            //    worksheet.Row(1).Height = 20;

            //    worksheet.TabColor = Color.Gold;
            //    worksheet.DefaultRowHeight = 12;
            //    worksheet.Row(1).Height = 20;

            //    worksheet.Cells[1, 1].Value = "EmployeeCode";
            //    worksheet.Cells[1, 2].Value = "Active Status";

            //    var cells = worksheet.Cells["A1:J1"];
            //    worksheet.Column(1).AutoFit();
            //    worksheet.Column(2).AutoFit();


            //    package.Workbook.Properties.Title = "Attempts";
            //    this.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //    this.Response.AddHeader(
            //              "content-disposition",
            //              string.Format("attachment;  filename={0}", "EmployeeData.xlsx"));
            //    this.Response.BinaryWrite(package.GetAsByteArray());
            //}


        }
    }
}