using BAL;
using EmployeeDigitalZone.CommonCls;
using EmployeeDigitalZone.Models;
using Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class TimeSheet : System.Web.UI.Page
    {
        string domainId = string.Empty;
        long wfh_Limit = 0;
        TimesheetBAL objDb = new TimesheetBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
            {
                wfh_Limit = Convert.ToInt64(System.Configuration.ConfigurationManager.AppSettings["wfh_Limit"]);
                domainId = Convert.ToString(user.DomainID);
                string DomainId = Convert.ToString(Request.QueryString["DomainId"]);
                string TaskDate = Convert.ToString(Request.QueryString["TaskDate"]);
                Int64 iWFH = 0;
                bool IsAllowedWFH = false;
                string iWFH_Dates = string.Empty;
                ValidCommets.Visible = false;

                DataTable dtTasks = new DataTable();

                if (string.IsNullOrEmpty(DomainId))
                {
                    dtTasks = objDb.ValidateTask(user.DomainID);
                }
                else
                {
                    string Domain = Function.Decrypt(DomainId);
                    dtTasks = objDb.ValidateTask(Domain);
                }

                //txtTaskDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                if (dtTasks != null && dtTasks.Rows.Count > 0)
                {
                    lbl_Noofwfh.InnerText = Convert.ToString(dtTasks.Rows[0]["NoFWFH"]) + "  " + Convert.ToString(dtTasks.Rows[0]["NoFWFHDates"]);
                    
                    iWFH = Convert.ToInt64(dtTasks.Rows[0]["NoFWFH"]);
                    iWFH_Dates = Convert.ToString(dtTasks.Rows[0]["NoFWFHDates"]);
                    IsAllowedWFH = (string.IsNullOrEmpty(Convert.ToString(dtTasks.Rows[0]["IsAllowedWFH"])) ? false :
                        Convert.ToBoolean(dtTasks.Rows[0]["IsAllowedWFH"]));
                    
                }
                LoadData(DomainId, TaskDate, iWFH, iWFH_Dates, IsAllowedWFH);
            }
            else
            {
                Response.Redirect("Default.aspx");
            }
        }
        ////Ratan on 25_may_2022
        //[WebMethod]
        //public static string GetTimeSheetData(string DomainId)
        //{
        //    string _ResponeData = "";
        //    DataTable dtTasks = new DataTable();
        //    TimesheetBAL objDb = new TimesheetBAL();
        //    dtTasks = objDb.ValidateTask(DomainId);
        //    if (dtTasks != null && dtTasks.Rows.Count > 0)
        //    {
        //        _ResponeData = Convert.ToString(dtTasks.Rows[0]["NoFWFH"]) + " - " + Convert.ToString(dtTasks.Rows[0]["NoFWFHDates"]);
        //    }

        //    return _ResponeData;
        //}

        public void LoadData(string DomainId, string TaskDate, Int64 iWFH,string iWFH_Dates,bool IsAllowedWFH)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (user!=null && string.IsNullOrEmpty(DomainId) && string.IsNullOrEmpty(TaskDate))
            {
                DBMethods obj = new DBMethods();
                DataSet dsProfile = obj.GetEmployeeProfileByDomainId(Convert.ToString(user.DomainID));

                if (dsProfile != null && dsProfile.Tables.Count > 0)
                {
                    DataTable dtEmployeeBasic = dsProfile.Tables[0];

                    if (dtEmployeeBasic != null && dtEmployeeBasic.Rows.Count > 0)
                    {
                        string empGrade = dtEmployeeBasic.Rows[0]["EmpGrade"].ToString();
                        if (!string.IsNullOrEmpty(empGrade))
                        {
                            string[] skipEmpGrades = ConfigurationManager.AppSettings["SkipEmpGradeStmsAccess"].ToString().Split(',');
                            string[] allowEmpcode = ConfigurationManager.AppSettings["AllowStmsAccess"].ToString().Split(',');
                            if (skipEmpGrades.Contains(empGrade) && !(allowEmpcode.Contains(Convert.ToString(user.DomainID))))
                            {
                                Response.Redirect("MyTask.aspx");
                            }
                        }
                    }
                    else
                    {
                        Response.Redirect("AccessDenied.aspx");
                    }
                }
                BindData(iWFH, iWFH_Dates, IsAllowedWFH);
            }
            else
            {
                BindTimesheet(DomainId, TaskDate);
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            int rowCount = grdTimeRecSystem.Rows.Count;
            
        }

        protected void btnSave_Click(object sender,EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            Entity.Timesheet objTsheet = new Entity.Timesheet();
            objTsheet.DomainId = user.DomainID;
            objTsheet.ActionBy = user.DomainID;
            if (hndTaskId.Value.Length > 0)
                objTsheet.TaskId = Convert.ToInt64(hndTaskId.Value);
            var iDate = DateTime.Now;
            if (!DateTime.TryParse(txtTaskDate.Text, out iDate))
                iDate = DateTime.Now;
            objTsheet.TaskDate = iDate;
            objTsheet.StatusId = Convert.ToInt32(EnumCls.TimesheetStatus.Save);
            List<TimesheetEntry> lstTimesheet = new List<TimesheetEntry>();
            if (grdTimeRecSystem != null && grdTimeRecSystem.Rows.Count > 0)
            {
                foreach (GridViewRow gvr in grdTimeRecSystem.Rows)
                {
                    TextBox io = gvr.FindControl("txtTitle1") as TextBox;
                    if (io != null && io.Text.Trim().Length > 0)
                    {
                        TextBox desc = gvr.FindControl("txtDescriptions") as TextBox;
                        TextBox atype = gvr.FindControl("txtActivityType") as TextBox;
                        TextBox STime = gvr.FindControl("txtStartTime") as TextBox;
                        TextBox ETime = gvr.FindControl("txtEndTime") as TextBox;
                        HiddenField hfId = gvr.FindControl("hndTstId") as HiddenField;
                        if (!string.IsNullOrEmpty(io.Text.Trim()))
                        {
                            TimesheetEntry objTime = new TimesheetEntry();
                            objTime.Title = io.Text.Trim();
                            objTime.ActivityType = atype.Text;
                            objTime.Descriptions = desc.Text;
                            objTime.StartTime = STime.Text;
                            objTime.EndTime = ETime.Text;
                            if (hfId.Value.Length > 0)
                                objTime.Id = Convert.ToInt64(hfId.Value);
                            lstTimesheet.Add(objTime);
                        }
                    }
                }
            }
            if (lstTimesheet.Count > 0)
            {
                objTsheet.lsttimesheet = lstTimesheet;
                objDb.SubmitTimesheet(objTsheet);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Timesheet entries saved successfully!!');window.location ='Timesheet.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No entries made for submission.');window.location ='Timesheet.aspx';", true);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            Entity.Timesheet objTsheet = new Entity.Timesheet();
            objTsheet.DomainId = user.DomainID;
            objTsheet.ActionBy = user.DomainID;
            if (hndTaskId.Value.Length > 0)
                objTsheet.TaskId = Convert.ToInt64(hndTaskId.Value);
            var iDate = DateTime.Now;
            if (!DateTime.TryParse(txtTaskDate.Text, out iDate))
                iDate = DateTime.Now;
            objTsheet.TaskDate = iDate;
            objTsheet.StatusId = Convert.ToInt32(EnumCls.TimesheetStatus.Submitted);
            List<TimesheetEntry> lstTimesheet = new List<TimesheetEntry>();
            if (grdTimeRecSystem != null && grdTimeRecSystem.Rows.Count > 0)
            {
                foreach (GridViewRow gvr in grdTimeRecSystem.Rows)
                {
                    TextBox io = gvr.FindControl("txtTitle1") as TextBox;
                    if (io != null && io.Text.Trim().Length > 0)
                    {
                        TextBox desc = gvr.FindControl("txtDescriptions") as TextBox;
                        TextBox atype = gvr.FindControl("txtActivityType") as TextBox;
                        TextBox STime = gvr.FindControl("txtStartTime") as TextBox;
                        TextBox ETime = gvr.FindControl("txtEndTime") as TextBox;
                        HiddenField hfId = gvr.FindControl("hndTstId") as HiddenField;
                        if (!string.IsNullOrEmpty(io.Text.Trim()))
                        {
                            TimesheetEntry objTime = new TimesheetEntry();
                            objTime.Title = io.Text.Trim();
                            objTime.ActivityType = atype.Text;
                            objTime.Descriptions = desc.Text;
                            objTime.StartTime = STime.Text;
                            objTime.EndTime = ETime.Text;
                            if (hfId.Value.Length > 0)
                                objTime.Id = Convert.ToInt64(hfId.Value);
                            lstTimesheet.Add(objTime);
                        }
                    }
                }
            }
            if (lstTimesheet.Count > 0)
            {
                objTsheet.lsttimesheet = lstTimesheet;
                objDb.SubmitTimesheet(objTsheet);
                this.SendTimseheetMail((long)objTsheet.TaskId);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Timesheet entries submitted successfully!!');window.location ='Timesheet.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No entries made for submission.');window.location ='Timesheet.aspx';", true);
            }
        }

        protected void btnApprover_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(hndTaskId.Value))
            {
                if (!string.IsNullOrEmpty(txtRemark.Text))
                {
                    Timesheet objSheet = new Timesheet();
                    objSheet.TaskId = Convert.ToInt64(hndTaskId.Value);
                    objSheet.StatusId = Convert.ToInt32(EnumCls.TimesheetStatus.Approved);
                    objSheet.ActionBy = domainId;
                    objSheet.Remark = txtRemark.Text;
                    var res = objDb.ApproverActionTimesheet(objSheet);
                    this.SendTimseheetMail((long)objSheet.TaskId, txtRemark.Text);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Timesheet approved successfully!!');window.location ='MyTask.aspx';", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Remark is required to approve the timesheet!!');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Timesheet not approved due to insufficeint information!!');window.location ='MyTask.aspx';", true);
            }
        }

       
        private void BindData(Int64 iWFH,string iWFH_Dates,bool IsAllowedWFH)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = objDb.GetTimesheet(user.DomainID);
            dt1 = objDb.GetTask(user.DomainID);
            txtTaskDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            if (dt1.Rows.Count == 0)
            {
                if (IsAllowedWFH == true)
                {
                    var id = objDb.SaveTaskTime(user.DomainID, DateTime.Now, Convert.ToInt32(EnumCls.TimesheetStatus.Save));
                    hndTaskId.Value = id.ToString();
                    inTime.InnerText = DateTime.Now.ToString("hh:mm tt");
                    Session["IsPunchedToDay"] = "YES";
                }
                else if (iWFH < wfh_Limit)
                {
                    var id = objDb.SaveTaskTime(user.DomainID, DateTime.Now, Convert.ToInt32(EnumCls.TimesheetStatus.Save));
                    hndTaskId.Value = id.ToString();
                    inTime.InnerText = DateTime.Now.ToString("hh:mm tt");
                    Session["IsPunchedToDay"] = "YES";
                }
                else
                {
                    btnSubmitt.Visible = false;
                    btnAdd.Visible = false;
                    ValidCommets.Visible = true;
                }
            }
            else
            {
                hndTaskId.Value = dt1.Rows[0]["TaskId"].ToString();
                inTime.InnerText = Convert.ToDateTime(dt1.Rows[0]["CreatedOn"]).ToString("hh:mm tt");
                if (!string.IsNullOrEmpty(dt1.Rows[0]["ModifiedOn"].ToString()))
                {
                    outTimeDiv.Visible = true;
                    outTime.InnerText = Convert.ToDateTime(dt1.Rows[0]["ModifiedOn"]).ToString("hh:mm tt");
                }
            }

            if (dt != null && dt.Rows.Count < 15)
            {
                int prevCount = 15 - dt.Rows.Count;
                for (int i = 0; i < prevCount; i++)
                {
                    dt.Rows.Add(dt.NewRow());
                }
            }

            grdTimeRecSystem.DataSource = dt;
            grdTimeRecSystem.DataBind();
        }

        private void BindTimesheet(string DomainId,string TaskDate)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string Domain = Function.Decrypt(DomainId);
            DateTime TskDate = Convert.ToDateTime(Function.Decrypt(TaskDate));
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = objDb.GetTimesheet(Domain, TskDate);
            dt1 = objDb.GetTask(Domain, TskDate);
            outTimeDiv.Visible = true;
            UsrDomain.Visible = true;
            txtTaskDate.Text = TskDate.ToString("dd-MMM-yyyy");
            lblDomainId.InnerText = Domain;
            hndTaskId.Value = dt1.Rows[0]["TaskId"].ToString();
            inTime.InnerText = Convert.ToDateTime(dt1.Rows[0]["CreatedOn"]).ToString("HH:mm tt");
            outTime.InnerText = Convert.ToDateTime(dt1.Rows[0]["ModifiedOn"]).ToString("HH:mm tt");
            grdTimeRecSystem.DataSource = dt;
            grdTimeRecSystem.DataBind();
            btnAdd.Visible = false;
            btnSubmitt.Visible = false;
            divRemark.Visible = true;
            lnkMyInstance.Visible = false;
            lnkCancel.Visible = true;
            if (Convert.ToInt32(dt1.Rows[0]["StatusId"])== Convert.ToInt32(EnumCls.TimesheetStatus.SentBack))
            {
                txtRemark.Text = dt1.Rows[0]["ApprovalRemark"].ToString();
                divAmendment.Visible = true;
                btnResubmit.Visible = true;
            }
            else if(dt1.Rows[0]["DomainId"].ToString().ToLower() != user.DomainID.ToString().ToLower())
            {
                lnkCancel.Visible = false;
                btnApprove.Visible = true;
                btnAmendment.Visible = true;
                if(Convert.ToInt32(dt1.Rows[0]["StatusId"]) == Convert.ToInt32(EnumCls.TimesheetStatus.ReSubmitted))
                {
                    divAmendment.Visible = true;
                    txtInititorRemark.Text = dt1.Rows[0]["ReInitRemark"].ToString();
                }
            }else
            {
                txtRemark.Text = dt1.Rows[0]["ApprovalRemark"].ToString();
            }
        }

        private void SendTimseheetMail(long TaskId,string Remark=null)
        {
            string MailTo = string.Empty;
            string MailCC = string.Empty;
            string HtmlMailBody = string.Empty;
            DataTable dt = new DataTable();
            dt = objDb.GetMailTemplate(TaskId);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    HtmlMailBody = dr["MBody"].ToString();
                    HtmlMailBody = HtmlMailBody.Replace("#InititorName#", dr["Inititor"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#date#", Convert.ToDateTime(dr["TaskDate"]).ToString("dd-MMM-yyyy"));
                    HtmlMailBody = HtmlMailBody.Replace("#ApproverName#", dr["Approval"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#Remark#", Remark);
                    MailTo = dr["EmailTo"].ToString();
                    MailCC = dr["MailCC"].ToString();

                    if (ConfigurationManager.AppSettings["IsUatEnable"].ToString()=="1")
                    {
                        MailTo = ConfigurationManager.AppSettings["ToMail_UAT"].ToString();
                        MailCC = ConfigurationManager.AppSettings["UATMailCC"].ToString();
                    }
                    ClsMail objmail = new ClsMail();
                    objmail.SendMail(dr["Subject"].ToString(), HtmlMailBody, MailTo, MailCC, null, null, null);
                }
            }
        }

        protected void grdTimeRecSystem_PreRender(object sender, EventArgs e)
        {
            ClientScriptManager cs = Page.ClientScript;
            foreach (GridViewRow gvr in grdTimeRecSystem.Rows)
            {
                TextBox tt = gvr.FindControl("txtTitle1") as TextBox;
                TextBox desc = gvr.FindControl("txtDescriptions") as TextBox;
                TextBox atype = gvr.FindControl("txtActivityType") as TextBox;
                TextBox STime = gvr.FindControl("txtStartTime") as TextBox;
                TextBox ETime = gvr.FindControl("txtEndTime") as TextBox;

                cs.RegisterArrayDeclaration("grdTitle_txt", String.Concat("'", tt.ClientID, "'"));
                cs.RegisterArrayDeclaration("grdDescription_Txt", String.Concat("'", desc.ClientID, "'"));
                cs.RegisterArrayDeclaration("grdActivity_Txt", String.Concat("'", atype.ClientID, "'"));
                cs.RegisterArrayDeclaration("grdStartTime_Txt", String.Concat("'", STime.ClientID, "'"));
                cs.RegisterArrayDeclaration("grdEndTime_Txt", String.Concat("'", ETime.ClientID, "'"));
            }
        }

        protected void btnAmendment_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(hndTaskId.Value))
            {
                //Timesheet objSheet = new Timesheet();
                //objSheet.TaskId = Convert.ToInt64(hndTaskId.Value);
                //objSheet.StatusId = Convert.ToInt32(EnumCls.TimesheetStatus.SentBack);
                //objSheet.ActionBy = domainId;
                //objSheet.Remark = txtRemark.Text;
                //var res = objDb.ApproverActionTimesheet(objSheet);
                //this.SendTimseheetMail((long)objSheet.TaskId, txtRemark.Text);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Timesheet sent back to Initiator!!');window.location ='MyTask.aspx';", true);
            }
        }

        protected void btnResubmit_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            Timesheet objTsheet = new Timesheet();
            objTsheet.TaskId = Convert.ToInt64(hndTaskId.Value);
            objTsheet.DomainId = user.DomainID;
            objTsheet.Remark = txtInititorRemark.Text;
            objTsheet.ActionBy = objTsheet.DomainId = user.DomainID;
            var iDate = DateTime.Now;
            if (!DateTime.TryParse(txtTaskDate.Text, out iDate))
                iDate = DateTime.Now;
            objTsheet.TaskDate = iDate;
            objTsheet.StatusId = Convert.ToInt32(EnumCls.TimesheetStatus.ReSubmitted);
            List<TimesheetEntry> lstTimesheet = new List<TimesheetEntry>();
            if (grdTimeRecSystem != null && grdTimeRecSystem.Rows.Count > 0)
            {
                foreach (GridViewRow gvr in grdTimeRecSystem.Rows)
                {
                    TextBox io = gvr.FindControl("txtTitle1") as TextBox;
                    TextBox desc = gvr.FindControl("txtDescriptions") as TextBox;
                    TextBox atype = gvr.FindControl("txtActivityType") as TextBox;
                    TextBox STime = gvr.FindControl("txtStartTime") as TextBox;
                    TextBox ETime = gvr.FindControl("txtEndTime") as TextBox;
                    HiddenField hfId = gvr.FindControl("hndTstId") as HiddenField;
                    TimesheetEntry objTime = new TimesheetEntry();
                    objTime.Title = io.Text.Trim();
                    objTime.ActivityType = atype.Text;
                    objTime.Descriptions = desc.Text;
                    objTime.StartTime = STime.Text;
                    objTime.EndTime = ETime.Text;
                    objTime.Id = Convert.ToInt64(hfId.Value);
                    lstTimesheet.Add(objTime);
                }
            }
            if (lstTimesheet.Count > 0)
            {
                objTsheet.lsttimesheet = lstTimesheet;
                objDb.SubmitTimesheet(objTsheet);
                this.SendTimseheetMail((long)objTsheet.TaskId);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Timesheet entries submitted successfully!!');window.location ='Timesheet.aspx';", true);
            }
        }
    }
}