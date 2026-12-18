using BAL;
using EmployeeDigitalZone.CommonCls;
using EmployeeDigitalZone.Models;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class NewCall_Corp : System.Web.UI.Page
    {
        DataTable dt = null;
        BAL_SSD ObjBAL = null;
        BCGBAL objBCGBAL = new BCGBAL();
        string AttachmentFolder = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                UserInfoModel user = (UserInfoModel)Session["__userDetails"];
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
                    {
                        if (!objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(user.EmpCode))))
                            Response.Redirect("BCGAcknowledgement.aspx",false);
                    }

                    if (!Page.IsPostBack)
                    {
                        hfOpMode.Value = "Save";
                        string LoginMode = string.Empty;

                        if (Session["User"] != null)
                        {
                            ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                            LoginMode = SessionUserCls.LoginMode;
                        }

                        if (!string.IsNullOrEmpty(LoginMode))
                        {
                            GetStatus();
                            GetCategory_Corp();
                            //LoadTreeViewVerticalID();
                            LoadTreeViewVerticalGroup();
                            if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
                            {
                                txtEmpCode.Text = Convert.ToString(user.Name) + " (" + Convert.ToString(user.DomainID) + ")";
                                hdfAffectedEndUser.Value = Convert.ToString(user.DomainID);
                                hdfReportedEndUser.Value = Convert.ToString(user.DomainID);
                                hdfReportedEndUserEmailId.Value = Convert.ToString(user.EMailId);
                                txtReportedEndUser.Text = Convert.ToString(user.Name) + " (" + Convert.ToString(user.DomainID) + ")";
                                txtRequesterContactNo.Text = Convert.ToString(user.Telephone);
                                txtRequesterDeptName.Text = Convert.ToString(user.Department);
                                txtRequesterLocation.Text = Convert.ToString(user.location);
                            }
                            else if (LoginMode.ToUpper() == "AssigneeUser".ToUpper())
                            {
                                libtnSubmit.Visible = true;
                            }

                            //Request View Mode 
                            string RequestID = Convert.ToString(Request.QueryString["RequestID"]);
                            if (!string.IsNullOrEmpty(RequestID))
                            {
                                // lblPageHeading.Text = "View Request Details";
                                hfOpMode.Value = "Edit";
                                RequestID = EmployeeDigitalZone.CommonCls.Function.Decrypt(RequestID);
                                // ddlAssignee.Enabled = false;
                                txtDescription.Enabled = false;
                                txtEmpCode.Enabled = false;
                                //ddlPriority.Enabled = false;
                                lnkReset.Visible = false;
                                FileUploadControl.Visible = true;
                                //btnShowTreeView.Visible = false;
                                libtnReset.Visible = false;
                                ddlCat.Enabled= false;
                                ddlSubCat.Enabled= false;
                                GetTicketsDetailsViewMode(RequestID);
                            }
                            else
                            {


                                
                                ddlAssignee.Enabled = false;
                                liActivityLogId.Visible = false;
                                divAssigneeRemarks.Visible = false;
                            }
                        }
                    }
                    else
                    {
                        GetActivityLog();
                    }
                }
                else
                { Response.Redirect("Default.aspx"); }
            }
            catch (Exception ex)
            {
                Response.Redirect("Login.aspx", false);
            }
        }

        protected void lnkSubmit_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];

            ClsUser SessionUserCls = (ClsUser)(Session["User"]);
            string LoginMode = SessionUserCls.LoginMode;

            string OperationsMode = Convert.ToString(hfOpMode.Value);

            if (ValidateMe() && !string.IsNullOrEmpty(LoginMode))
            {
                Entity.SSDTicketDetails ObjTickt = new Entity.SSDTicketDetails();
                try
                {
                    if (user != null && user.DomainID != null && Convert.ToString(user.DomainID) != "")
                    {
                        if (chkChangeApp.Checked)
                        {
                            ObjTickt.RequestType = "CR";
                        }
                        else
                        {
                            ObjTickt.RequestType = "TKT";
                        }
                        ObjTickt.RequestID = Convert.ToString(Session["RequestID"]);
                        ObjTickt.RequesterId = Convert.ToString(user.DomainID);
                        ObjTickt.ModifiedBy = Convert.ToString(user.DomainID);
                        //ObjTickt.RequsterEmpCode = Convert.ToString(Session["EmpCode"]);
                        ObjTickt.Company = Convert.ToString(Session["CompanyName"]);
                        //ObjTickt.Location = Convert.ToString(Session["EmpLocation"]);
                        ObjTickt.Location = Convert.ToString(txtRequesterLocation.Text.Trim());
                        ObjTickt.EmployeeExtension = Convert.ToString(txtRequesterContactNo.Text);

                        ObjTickt.RequesterName = txtReportedEndUser.Text.Trim();
                        ObjTickt.RequesterEmail = Convert.ToString(hdfReportedEndUserEmailId.Value);//Convert.ToString(Session["EmailId"]).Trim();
                        ObjTickt.AssigneeId = Convert.ToString(hdfAssignee.Value).Trim();

                        ObjTickt.AffectedEndUserId = string.Empty;

                        //string dataValues = Convert.ToString(hdfAffectedEndUser.Value);
                        //if (dataValues.Contains('|'))
                        //{
                        //    dataValues = dataValues.Split('|')[0];
                        //    if (string.IsNullOrEmpty(dataValues))
                        //    {
                        //        ObjTickt.AffectedEndUserId = "";
                        //    }
                        //    else 
                        //    ObjTickt.AffectedEndUserId = dataValues;
                        //}
                        //else
                        //{
                        //    ObjTickt.AffectedEndUserId = dataValues;
                        //    //ObjTickt.AffectedEndUserId = string.Empty;
                        //}

                        //if (ObjTickt.RequesterId.ToUpper() == ObjTickt.AffectedEndUserId.ToUpper())
                        //{
                        //    ObjTickt.AffectedEndUserName = ObjTickt.RequesterName.Trim();
                        //    ObjTickt.IsSelf = "1";
                        //}
                        //else
                        //{
                        //    ObjTickt.AffectedEndUserName = txtEmpCode.Text.Trim();
                        //    ObjTickt.IsSelf = "0";
                        //}

                        ObjTickt.AffectedEndUserName = txtEmpCode.Text.Trim();//change because of when user is not in autocompalte list its id is not 

                        ObjTickt.VerMapId = Convert.ToInt32(hdfRequestArea.Value.Trim());
                        ObjTickt.Description = Convert.ToString(txtDescription.Text).Trim();
                        ObjTickt.Status = Convert.ToInt32(ddlStatus.SelectedValue);
                        ObjTickt.RequesterDeptName = txtRequesterDeptName.Text;

                        //ObjTickt.Priority = Convert.ToInt32(ddlPriority.SelectedValue);
                        ObjTickt.AssigneeRemarks = Convert.ToString(txtAssigneeRemarks.Text).Trim();

                        ObjBAL = new BAL_SSD();
                        int iResult = 0;
                        string AssigneeRemarksHTML = string.Empty;
                        string sSubject = string.Empty;
                        string ToMail = string.Empty;
                        string CcMail = string.Empty;
                        string ToPersonName = string.Empty;
                        string Action = string.Empty;
                        if (!string.IsNullOrEmpty(LoginMode))
                        {
                            SSDActivityLog ObjSSDLog = new SSDActivityLog();
                            if (OperationsMode == "Save")
                            {
                                if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
                                {

                                    iResult = ObjBAL.SaveTicketDetails(ObjTickt);
                                    if (iResult > 0)
                                    {
                                        ObjSSDLog.Action = EmployeeDigitalZone.CommonCls.EnumCls.ActivityActionsString.Requester_Submit_Request;
                                        ObjSSDLog.ActionTakenBy = ObjTickt.RequesterName.ToString();
                                        ObjSSDLog.RequestId = iResult;
                                        ObjSSDLog.Status = ddlStatus.SelectedItem.Text;
                                        ObjBAL.InsertActivityLog(ObjSSDLog);
                                    }

                                    ToMail = Convert.ToString(hdfAssigneeEmailId.Value).Trim();
                                    ToPersonName = ddlAssignee.SelectedItem.Text.Trim();
                                    CcMail = ObjTickt.RequesterEmail.ToString();
                                    ObjTickt.RequestID = Convert.ToString(iResult);
                                    //sSubject = "Request " + Convert.ToString(iResult) + " has been registered.";
                                    sSubject = "New Request " + Convert.ToString(iResult) + " submitted";
                                }
                            }
                            else if (OperationsMode == "Edit")
                            {
                                // LoginMode.ToUpper() == "AffectedUser".ToUpper()
                                if (LoginMode.ToUpper() == "AssigneeUser".ToUpper() || LoginMode.ToUpper() == "AdminUser".ToUpper())
                                {
                                    AssigneeRemarksHTML = "<tr> <td style='FONT-SIZE: 20px; background-color: darkcyan;' colspan='2' align='center'> " +
                                    "<p style='color:white;'>Assignee Remarks</p></td></tr>" +
                                    "<tr> <td colspan='2' align='center'>" + ObjTickt.AssigneeRemarks.Trim() + "</td></tr>";

                                    int isTransfer = ObjTickt.Status;
                                    string StatusText = ddlStatus.SelectedItem.Text;
                                    if (Convert.ToInt32(EmployeeDigitalZone.CommonCls.EnumCls.RequestStatus.Transfer_Call) == ObjTickt.Status)
                                    {
                                        ObjTickt.Status = Convert.ToInt32(EmployeeDigitalZone.CommonCls.EnumCls.RequestStatus.Open);
                                    }

                                    iResult = ObjBAL.UPDATETicketDetails(ObjTickt);
                                    ObjTickt.Status = isTransfer;

                                    if (iResult > 0)
                                    {
                                        switch (ObjTickt.Status)
                                        {
                                            case (int)EmployeeDigitalZone.CommonCls.EnumCls.RequestStatus.Closed:
                                                sSubject = "Request " + Convert.ToString(ObjTickt.RequestID) + " is closed";
                                                ObjSSDLog.Action = EmployeeDigitalZone.CommonCls.EnumCls.ActivityActionsString.Assignee_Closed_Request;
                                                break;
                                            case (int)EmployeeDigitalZone.CommonCls.EnumCls.RequestStatus.InProgress:
                                                ObjSSDLog.Action = EmployeeDigitalZone.CommonCls.EnumCls.ActivityActionsString.Assignee_Change_Status_to_InProgress;
                                                break;
                                            case (int)CommonCls.EnumCls.RequestStatus.Query_To_User:
                                                ObjSSDLog.Action = CommonCls.EnumCls.ActivityActionsString.Assignee_Change_Status_to_Query_To_User;
                                                sSubject = "Request " + Convert.ToString(ObjTickt.RequestID) + " marked as Query To User";
                                                break;
                                            case (int)CommonCls.EnumCls.RequestStatus.Transfer_Call:
                                                sSubject = "Request " + Convert.ToString(ObjTickt.RequestID) + " transferred";
                                                StatusText = Convert.ToString(CommonCls.EnumCls.RequestStatus.Open);
                                                ObjSSDLog.Action = CommonCls.EnumCls.ActivityActionsString.Assignee_Transfer_Request;
                                                break;
                                            default:
                                                sSubject = "Invalid status selected by Assignee";
                                                ObjSSDLog.Action = "Invalid status selected by Assignee";
                                                break;
                                        }

                                        ObjSSDLog.Status = StatusText;
                                        ObjSSDLog.ActionTakenBy = Convert.ToString(user.Name) + " (" + Convert.ToString(user.EmpCode) + ")";
                                        ObjSSDLog.RequestId = Convert.ToInt32(ObjTickt.RequestID);
                                        ObjBAL.InsertActivityLog(ObjSSDLog);
                                    }

                                    ToPersonName = txtReportedEndUser.Text.Trim();
                                    ToMail = ObjTickt.RequesterEmail.ToString();
                                    CcMail = Convert.ToString(hdfAssigneeEmailId.Value).Trim();
                                    //sSubject = "Request " + Convert.ToString(ObjTickt.RequestID) + " has been " + ddlStatus.SelectedItem.Text.Trim();
                                }
                                else if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
                                {
                                    if (Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Query_To_User) == ObjTickt.Status)
                                    {
                                        string StatusValue = Convert.ToString(Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Open));
                                        ObjTickt.Status = Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Open);
                                        ListItem item = new ListItem();
                                        item.Value = Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Open).ToString();
                                        item.Text = Convert.ToString(CommonCls.EnumCls.RequestStatus.Open);
                                        ddlStatus.Items.Add(item);
                                        ddlStatus.SelectedValue = StatusValue;
                                    }

                                    AssigneeRemarksHTML = "<tr> <td style='FONT-SIZE: 20px; background-color: darkcyan;' colspan='2' align='center'> " +
                                   "<p style='color:white;'>Assignee Remarks</p></td></tr>" +
                                   "<tr> <td colspan='2' align='center'>" + ObjTickt.AssigneeRemarks.Trim() + "</td></tr>";
                                    iResult = ObjBAL.UPDATETicketDetails(ObjTickt);
                                    if (iResult > 0)
                                    {
                                        switch (ObjTickt.Status)
                                        {
                                            case (int)CommonCls.EnumCls.RequestStatus.Closed:
                                                sSubject = "Request " + Convert.ToString(ObjTickt.RequestID) + " is closed";
                                                ObjSSDLog.Action = CommonCls.EnumCls.ActivityActionsString.Requester_Closed_Request;
                                                break;
                                            case (int)CommonCls.EnumCls.RequestStatus.Open://re-submit request
                                                sSubject = "Request " + Convert.ToString(ObjTickt.RequestID) + " re-submitted";
                                                ObjSSDLog.Action = CommonCls.EnumCls.ActivityActionsString.Requester_ReSubmitted_Request;
                                                break;
                                            default:
                                                sSubject = "Invalid status selected by Requester";
                                                ObjSSDLog.Action = "Invalid status selected by Requester";
                                                break;
                                        }

                                        ObjSSDLog.ActionTakenBy = ObjTickt.RequesterName.ToString();
                                        ObjSSDLog.RequestId = Convert.ToInt32(ObjTickt.RequestID);
                                        ObjSSDLog.Status = ddlStatus.SelectedItem.Text;
                                        ObjBAL.InsertActivityLog(ObjSSDLog);
                                        iResult = ObjSSDLog.RequestId;
                                    }

                                    ToPersonName = ddlAssignee.SelectedItem.Text.Trim();
                                    ToMail = Convert.ToString(hdfAssigneeEmailId.Value).Trim();
                                    CcMail = ObjTickt.RequesterEmail.ToString();
                                    //sSubject = "Request " + Convert.ToString(ObjTickt.RequestID) + " has been " + ddlStatus.SelectedItem.Text.Trim();
                                }
                            }
                            else
                            {
                                Session.Clear();
                                Session.Abandon();
                                Response.Redirect("Login.aspx", false);
                            }
                        }

                        if (iResult > 0)
                        {

                            if (FileUploadControl.HasFile)
                            {
                                if (OperationsMode == "Edit")
                                {
                                   string aa =ObjTickt.RequestID.ToString();
                                    iResult = int.Parse(aa);
                                }
                                    string fileNameWithOutExt = string.Empty;
                                string fileNamExt = string.Empty;
                                foreach (HttpPostedFile uploadedFile in FileUploadControl.PostedFiles)
                                {
                                    fileNameWithOutExt = Path.GetFileNameWithoutExtension(uploadedFile.FileName);
                                    fileNamExt = Path.GetExtension(uploadedFile.FileName);

                                    //string sPath = string.Format("{0}{1}{2}{3}{4}", Server.MapPath("~/SSDUploads/"), fileNameWithOutExt, "SSDPRO_", iResult, fileNamExt);
                                    AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["AttachmentFolder"].ToString();
                                    string sPath = string.Format("{0}{1}{2}{3}{4}", AttachmentFolder, fileNameWithOutExt, "SSDPRO_", iResult, fileNamExt);
                                    uploadedFile.SaveAs(sPath);
                                }
                            }

                            //Approver
                            if (FileUploadApprover.HasFile)
                            {
                                //if (OperationsMode == "Edit")
                                //{
                                //    string aa = ObjTickt.RequestID.ToString();
                                //    iResult = int.Parse(aa);
                                //}
                                string fileNameWithOutExt_App = string.Empty;
                                string fileNamExt_App = string.Empty;
                                foreach (HttpPostedFile uploadedFile in FileUploadApprover.PostedFiles)
                                {
                                    fileNameWithOutExt_App = Path.GetFileNameWithoutExtension(uploadedFile.FileName);
                                    fileNamExt_App = Path.GetExtension(uploadedFile.FileName);

                                    //string sPath = string.Format("{0}{1}{2}{3}{4}", Server.MapPath("~/SSDUploads/"), fileNameWithOutExt, "SSDPRO_", iResult, fileNamExt);
                                    AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["AttachmentFolder"].ToString();
                                    string sPath = string.Format("{0}{1}{2}{3}{4}", AttachmentFolder, fileNameWithOutExt_App, "Approver_", iResult, fileNamExt_App);
                                    uploadedFile.SaveAs(sPath);
                                }
                            }

                            if (ObjTickt.Status != 4)// Not Sending Mail on status is ---> (In-Progress)
                            {

                                string AssigneeNameWithOutEmpCode = ddlAssignee.SelectedItem.Text.Trim();
                                if (ddlAssignee.SelectedItem.Text.Trim().Contains("("))
                                {
                                    string[] arrayData = ddlAssignee.SelectedItem.Text.Trim().Split('(', ')');
                                    if (arrayData.Length > 0)
                                    {
                                        AssigneeNameWithOutEmpCode = Convert.ToString(arrayData[0]).Trim();
                                    }
                                }

                                StringBuilder BodyHtml = new StringBuilder();
                                BodyHtml.Append("<tr align='center' style='background-color: darkcyan;'> <td style = 'FONT-SIZE: 20px' colspan = '2'>");
                                BodyHtml.Append("<p style='color:white;'> Request Details </p> </ td ></ tr >");
                                BodyHtml.Append("<tr> <td>Request ID</td> <td>" + Convert.ToString(ObjTickt.RequestID) + "</td></tr> ");
                                BodyHtml.Append("<tr> <td>Request Area</td> <td>" + ddlSubCat.SelectedItem.Text.Trim() + "</td></tr> ");
                                BodyHtml.Append("<tr> <td>Status</td> <td>" + ddlStatus.SelectedItem.Text.Trim() + "</td></tr> ");
                                //BodyHtml.Append("<tr> <td>Priority</td> <td>" + ddlPriority.SelectedItem.Text.Trim() + "</td></tr>");
                                BodyHtml.Append("<tr> <td>Reported By</td> <td>" + txtReportedEndUser.Text.Trim() + "</td></tr> ");
                                BodyHtml.Append("<tr> <td>Location</td> <td>" + ObjTickt.Location + "</td></tr> ");
                                BodyHtml.Append("<tr> <td>Assignee</td> <td>" + AssigneeNameWithOutEmpCode + "</td></tr> ");
                                BodyHtml.Append("<tr> <td>Group</td> <td>" + txtAssigneeGroup.Text.Trim() + "</td></tr> ");
                                BodyHtml.Append("<tr> <td>Expected Closing Time</td> <td>" + txtExpectedClosingTime.Text.Trim() + "</td></tr> ");
                                //BodyHtml.Append("<tr> <td>Resolution Time</td> <td>Resolution Time</td></tr> ");
                                BodyHtml.Append("<tr> <td style='FONT-SIZE: 20px; background-color: darkcyan;' colspan='2' align='center'> ");
                                BodyHtml.Append("<p style='color:white;'>Request Description</p></td></tr>");
                                BodyHtml.Append("<tr> <td colspan='2' align='center'>" + txtDescription.Text.Trim() + "</td></tr>");
                                BodyHtml.Append(AssigneeRemarksHTML);
                                //ObjTickt.RequesterEmail
                                //{ ObjTickt.RequesterEmail.ToString() };
                                string[] ToMailArray = { ToMail };
                                string[] CCMailArray = { CcMail };
                                string[] BCCMailArray = { };
                                CommonCls.ClsMail ObjMail = new CommonCls.ClsMail();
                                bool IsSent = ObjMail.SendMailToSomeOne(ToMailArray, CCMailArray, BCCMailArray, sSubject, BodyHtml.ToString(), ToPersonName);
                                BodyHtml = null;
                            }

                            if (!string.IsNullOrEmpty(LoginMode))
                            {
                                if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
                                    Response.Redirect("CallList_CorpCom.aspx", false);
                                else if (LoginMode.ToUpper() == "AssigneeUser".ToUpper() || LoginMode.ToUpper() == "AdminUser".ToUpper())
                                    Response.Redirect("Assignee_Corp.aspx", false);
                                else
                                    Response.Redirect("default.aspx", false);
                            }
                            else
                            {
                                Response.Redirect("default.aspx", false);
                            }

                        }
                    }
                    else
                    {
                        Response.Redirect("Login.aspx");
                    }
                }
                catch (Exception exp)
                { throw exp; }
                finally
                { }
            }
        }



        protected void btnok_Click(object sender, EventArgs e)
        {

        }

        private void GetStatus()
        {
            ObjBAL = new BAL_SSD();
            dt = new DataTable();
            dt = ObjBAL.GetStatus();
            if (dt != null && dt.Rows.Count > 0)
            {
                ddlStatus.DataSource = dt;
                ddlStatus.DataTextField = "Name";
                ddlStatus.DataValueField = "ID";
                ddlStatus.DataBind();
            }
            if (dt != null)
                dt.Dispose();
            ObjBAL = null;

        }
        private void GetCategory_Corp()
        {
            ObjBAL = new BAL_SSD();
          DataTable  dtCorp = new DataTable();
            dtCorp = ObjBAL.GetCategory_Corp();
            if (dtCorp != null && dtCorp.Rows.Count > 0)
            {
                ddlCat.DataSource = dtCorp;
                ddlCat.DataTextField = "Category";
                ddlCat.DataValueField = "CatId";
                ddlCat.DataBind();

                ddlCat.Items.Insert(0, new ListItem("Select Category", "0"));
            }
            if (dt != null)
                dt.Dispose();
            ObjBAL = null;

        }

        private void GetAssignee(int VerticalMapId, string DomainId)
        {
            ObjBAL = new BAL_SSD();
            dt = new DataTable();
            dt = ObjBAL.GetAssignee(VerticalMapId, DomainId);
            if (dt != null && dt.Rows.Count > 0)
            {
                if (string.IsNullOrEmpty(DomainId))
                {
                    ddlAssignee.DataSource = dt;
                    ddlAssignee.DataTextField = "CodeANDName";
                    ddlAssignee.DataValueField = "DomainId";
                    ddlAssignee.DataBind();
                }
                else
                {
                    txtAssigneeGroup.Text = Convert.ToString(dt.Rows[0]["VerticalGroup"]);
                    txtAssigneePhone.Text = Convert.ToString(dt.Rows[0]["PhoneNo"]);
                    hdfAssigneeEmailId.Value = Convert.ToString(dt.Rows[0]["EMP_Email"]).Trim();
                    hdfAssignee.Value = Convert.ToString(dt.Rows[0]["DomainId"]);
                    //txtExpectedClosingTime.Text = Convert.ToString(dt.Rows[0]["ExpectedClosingTime"]);
                }
            }
            if (dt != null)
                dt.Dispose();
            ObjBAL = null;

        }

        //private void GetPriority()
        //{
        //    ObjBAL = new BAL_SSD();
        //    dt = new DataTable();
        //    dt = ObjBAL.GetPriority();
        //    if (dt != null && dt.Rows.Count > 0)
        //    {
        //        //ddlPriority.DataSource = dt;
        //        //ddlPriority.DataTextField = "Name";
        //        //ddlPriority.DataValueField = "ID";
        //        //ddlPriority.DataBind();
        //    }
        //    if (dt != null)
        //        dt.Dispose();
        //    ObjBAL = null;

        //}

        private void GetEmployeeDetails(string EmpCode, string sFlag)
        {
            try
            {
                if (EmpCode.Contains("(") && EmpCode.Contains(")"))
                {
                    string[] strArray = EmpCode.Split('(', ')');
                    EmpCode = Convert.ToString(strArray[1]);
                }

                if (!string.IsNullOrEmpty(EmpCode))
                {

                    string _whatItIs = string.Empty;
                    if (EmpCode.Contains("@"))
                    {
                        _whatItIs = "emailId";
                    }
                    else
                    {
                        int parsedValue;
                        if (int.TryParse(EmpCode, out parsedValue))
                            _whatItIs = "empCode";
                        else _whatItIs = "domainId";
                    }

                    dt = new DataTable();
                    ObjBAL = new BAL_SSD();
                    dt = ObjBAL.GetEmployeeBasic(EmpCode, _whatItIs);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        txtEmpCode.Text = dt.Rows[0]["EmpName"].ToString() + " (" + dt.Rows[0]["EmpCode"].ToString() + ")";
                        hdfAffectedEndUser.Value = Convert.ToString(dt.Rows[0]["DomainId"]);

                        //if (sFlag.ToUpper() == "domainId".ToUpper())
                        //{
                        //    Session["EmpCode"] = dr["EmpCode"].ToString();
                        //    Session["EmailId"] = dr["EmailId"].ToString();
                        //    Session["EmpName"] = dr["EmpName"].ToString();

                        //    hdfReportedEndUser.Value = Convert.ToString(dt.Rows[0]["DomainId"]);
                        //    hdfReportedEndUserEmailId.Value = Convert.ToString(dt.Rows[0]["RequesterEmail"]);
                        //    txtReportedEndUser.Text = dt.Rows[0]["EmpName"].ToString() + " (" + dt.Rows[0]["EmpCode"].ToString() + ")";
                        //}
                    }
                    else
                    {
                        hdfAffectedEndUser.Value = string.Empty;
                        txtEmpCode.Text = string.Empty;
                        //txtAffectedEndUseName.Text = "No any data found!!!";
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

        [System.Web.Services.WebMethod]
        public static List<string> GetEmployeeName(string EmpCode)
        {
            List<string> empResult = new List<string>();
            try
            {
                if (!string.IsNullOrEmpty(EmpCode))
                {
                    string _whatItIs = string.Empty;
                    if (EmpCode.Contains("@"))
                    {
                        _whatItIs = "emailId";
                    }
                    else
                    {
                        int parsedValue;
                        if (int.TryParse(EmpCode, out parsedValue))
                            _whatItIs = "empCode";
                        else _whatItIs = "domainId";
                    }

                    if (!string.IsNullOrEmpty(_whatItIs))
                    {
                        DataTable dtNew = new DataTable();
                        BAL_SSD Obj = new BAL_SSD();
                        dtNew = new DataTable();
                        dtNew = Obj.GetEmployeeAutoComplete(EmpCode, _whatItIs);
                        if (dtNew != null && dtNew.Rows.Count > 0)
                        {
                            foreach (DataRow dr in dtNew.Rows)
                            {
                                string result = Convert.ToString(dr["RESULT"]);
                                empResult.Add(result.Trim());
                            }
                            dtNew.Dispose();
                            Obj = null;
                        }
                        else empResult.Add("Not found!");
                    }
                    else
                        empResult.Add("Not found!");
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return empResult;
        }



        private void Reset()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            txtEmpCode.Text = Convert.ToString(user.Name) + " (" + Convert.ToString(user.EmpCode) + ")";
            hdfAffectedEndUser.Value = string.Empty;
            txtRequestArea.Text = string.Empty;
            hdfRequestArea.Value = string.Empty;
            ddlAssignee.Items.Clear();
            hdfAssignee.Value = string.Empty;
            txtAssigneeGroup.Text = string.Empty;
            txtAssigneePhone.Text = string.Empty;
            ddlStatus.SelectedIndex = 0;
            txtDescription.Text = string.Empty;

            ddlCat.SelectedIndex = 0;
            ddlSubCat.SelectedIndex = 0;
            txtRequesterContactNo.Text = string.Empty;

        }

        //private void EnableOrDisableEmpCode()
        //{
        //    txtEmpCode.Enabled = false;
        //    if (!string.IsNullOrEmpty(Convert.ToString(Session["domainId"])))
        //    {
        //        GetEmployeeDetails(Convert.ToString(Session["domainId"]), "domainId");
        //    }
        //    else
        //    { Response.Redirect("Default.aspx"); }
        //}

        private void LoadTreeViewVerticalID()
        {
            tvCategory.Nodes.Clear();
            ObjBAL = new BAL_SSD();
            dt = new DataTable();
            TreeNode tvParent = null;
            try
            {
                int VerticalId = 1;

                dt = ObjBAL.GetVerticalTreeViewData(VerticalId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataView view = new DataView(dt);
                    DataTable distinctValues = view.ToTable(true, "Category");
                    string RootNodeText = Convert.ToString(dt.Rows[0]["VerticalGroup"]);
                    tvParent = new TreeNode(RootNodeText);
                    //tvParent.ImageUrl = "~\\images\\suzlonlog_qiJ_icon.ico";
                    tvParent.ImageUrl = null;

                    foreach (DataRow dr in distinctValues.Rows)
                    {
                        string clause = Convert.ToString(dr["Category"]);
                        DataRow[] data = dt.Select("Category = '" + clause + "'");
                        TreeNode node = new TreeNode(clause, "#TVNODE#");
                        TreeNode nodeSubCat = null;
                        foreach (DataRow drn in data)
                        {
                            string VerMapId = Convert.ToString(drn["VerMapId"]);
                            string SubCatID = Convert.ToString(drn["SubCat"]);
                            nodeSubCat = new TreeNode(SubCatID, VerMapId);
                            node.ChildNodes.Add(nodeSubCat);
                        }
                        tvParent.ChildNodes.Add(node);
                    }
                    tvCategory.Nodes.Add(tvParent);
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

        private void LoadTreeViewVerticalGroup()
        {
            tvCategory.Nodes.Clear();
            ObjBAL = new BAL_SSD();
            dt = new DataTable();
            DataTable dtPar = new DataTable();
            TreeNode tvParent = null;
            try
            {
                dtPar = ObjBAL.GetVerticalTreeViewGroup_CorpCpm();
                if (dtPar != null && dtPar.Rows.Count > 0)
                {
                    int VerticalId = 0;
                    string RootNodeText = string.Empty;
                    foreach (DataRow drPar in dtPar.Rows)
                    {
                        RootNodeText = Convert.ToString(drPar["VerticalGroup"]);
                        VerticalId = Convert.ToInt32(drPar["VerticalId"]);
                        tvParent = new TreeNode(RootNodeText);
                        if (VerticalId > 0)
                        {
                            dt = ObjBAL.GetVerticalTreeViewData(VerticalId);
                            if (dt != null && dt.Rows.Count > 0)
                            {
                                DataView view = new DataView(dt);
                                DataTable distinctValues = view.ToTable(true, "Category");

                                foreach (DataRow dr in distinctValues.Rows)
                                {
                                    string clause = Convert.ToString(dr["Category"]);
                                    DataRow[] data = dt.Select("Category = '" + clause + "'");
                                    TreeNode node = new TreeNode(clause, "#TVNODE#");
                                    TreeNode nodeSubCat = null;
                                    foreach (DataRow drn in data)
                                    {
                                        string VerMapId = Convert.ToString(drn["VerMapId"]);
                                        string SubCatID = Convert.ToString(drn["SubCat"]);
                                        nodeSubCat = new TreeNode(SubCatID, VerMapId);
                                        node.ChildNodes.Add(nodeSubCat);
                                    }
                                    tvParent.ChildNodes.Add(node);
                                }
                                tvCategory.Nodes.Add(tvParent);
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

        protected void tvCategory_SelectedNodeChanged(object sender, EventArgs e)
        {
            try
            {

                if (tvCategory.SelectedNode != null && tvCategory.SelectedNode.Value != null)
                {
                    if (tvCategory.SelectedNode.Depth == 2 && tvCategory.SelectedNode.Value != null)
                    {
                        string nodeVerticalMapID = Convert.ToString(tvCategory.SelectedNode.Value);
                        if (!string.IsNullOrEmpty(nodeVerticalMapID))
                        {
                            CrpoComuId.Visible = false;
                            txtRequestArea.Text = Convert.ToString(tvCategory.SelectedNode.Text).Trim();
                            hdfRequestArea.Value = Convert.ToString(tvCategory.SelectedNode.Value).Trim();
                            if (hdfRequestArea.Value != null && Convert.ToString(hdfRequestArea.Value) != "")
                            {
                                GetAssignee(Convert.ToInt32(nodeVerticalMapID), "");

                                ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                                string LoginMode = SessionUserCls.LoginMode;
                                if (!string.IsNullOrEmpty(LoginMode) && !string.IsNullOrEmpty(ddlStatus.SelectedValue))
                                {
                                    if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
                                    {
                                        string ParentText = (tvCategory.SelectedNode.Parent).Parent.Text;
                                        if (ParentText.ToUpper() == "Corporate communication Services".ToUpper())
                                            CrpoComuId.Visible = true;
                                    }
                                }

                            }
                            GetAssigneeDetails(Convert.ToInt32(nodeVerticalMapID));
                            tvCategory.SelectedNode.Selected = false;
                        }
                        else
                        {
                            txtRequestArea.Text = string.Empty;
                            hdfRequestArea.Value = string.Empty;
                        }
                    }
                    else
                    {
                        txtRequestArea.Text = string.Empty;
                        hdfRequestArea.Value = string.Empty;
                    }
                }
                else
                {
                    txtRequestArea.Text = string.Empty;
                    hdfRequestArea.Value = string.Empty;
                }
            }
            catch (Exception exp)
            {
                txtRequestArea.Text = string.Empty;
                hdfRequestArea.Value = string.Empty;
                throw exp;
            }
            finally
            { }
        }

        private void GetAssigneeDetails(int VerMapId)
        {
            ObjBAL = new BAL_SSD();
            dt = new DataTable();
            dt = ObjBAL.GetVerticalAssigneeDetails(VerMapId);
            if (dt != null && dt.Rows.Count > 0)
            {
                //txtAssignee.Text = Convert.ToString(dt.Rows[0]["CodeANDName"]).Trim();
                ddlAssignee.SelectedValue = Convert.ToString(dt.Rows[0]["DomainId"]).Trim();
                hdfAssignee.Value = Convert.ToString(dt.Rows[0]["DomainId"]).Trim();
                txtAssigneeGroup.Text = Convert.ToString(dt.Rows[0]["VerticalGroup"]).Trim();
                txtAssigneePhone.Text = Convert.ToString(dt.Rows[0]["PhoneNo"]).Trim();
                hdfAssigneeEmailId.Value = Convert.ToString(dt.Rows[0]["EMP_Email"]).Trim();
                txtExpectedClosingTime.Text = Convert.ToString(dt.Rows[0]["ExpectedClosingTime"]).Trim();
            }
            if (dt != null)
                dt.Dispose();
            ObjBAL = null;
        }


        private bool ValidateMe()
        {
            //ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alertMessage();", true);
            bool isTrue = true;

            ClsUser SessionUserCls = (ClsUser)(Session["User"]);
            string LoginMode = SessionUserCls.LoginMode;
            if (string.IsNullOrEmpty(LoginMode))
            {
                string sMessage = "Login Mode invalid, Please refresh page";
                ShowScriptMessage(sMessage);
                return false;
            }

            if (txtEmpCode == null ||
                string.IsNullOrEmpty(txtEmpCode.Text.Trim()))
            {
                string message = "Please Input EmpCode/DomainId/EmployeeName in Requester for field";
                ShowScriptMessage(message);
                return false;
            }

            //if (txtRequestArea == null ||
            //    Convert.ToString(txtRequestArea.Text).Trim() == "" ||
            //    hdfRequestArea.Value == null ||
            //    Convert.ToString(hdfRequestArea.Value).Trim() == "")
            //{
            //    string message = "Please select Request Area";
            //    ShowScriptMessage(message);
            //    return false;
            //}

            if (ddlCat == null || ddlCat.SelectedIndex == 0 || Convert.ToString(ddlCat.SelectedItem.Text).Trim() == "")
            {
                string message = "Please Select Category";
                ShowScriptMessage(message);
                return false;
            }

            if (ddlSubCat == null || ddlSubCat.SelectedIndex == 0 || Convert.ToString(ddlSubCat.SelectedItem.Text).Trim() == "")
            {
                string message = "Please Select Sub Category";
                ShowScriptMessage(message);
                return false;
            }


            if (ddlAssignee == null ||
                Convert.ToString(ddlAssignee.SelectedItem.Text).Trim() == "" ||
                hdfAssignee.Value == null ||
                Convert.ToString(hdfAssignee.Value).Trim() == "" ||
                hdfAssigneeEmailId.Value == null ||
                Convert.ToString(hdfAssigneeEmailId.Value).Trim() == "")
            {
                string message = "Invalid Assignee, Please contact with Administrator";
                ShowScriptMessage(message);
                return false;
            }

            if (txtReportedEndUser == null ||
                Convert.ToString(txtReportedEndUser.Text).Trim() == "" ||
                hdfReportedEndUser.Value == null ||
                hdfReportedEndUserEmailId.Value == null ||
                Convert.ToString(hdfReportedEndUser.Value).Trim() == "" ||
                Convert.ToString(hdfReportedEndUserEmailId.Value).Trim() == "")
            {
                string message = "Invalid Requester, Please contact with Administrator";
                ShowScriptMessage(message);
                return false;
            }

            //Convert.ToString(hdfReportedEndUserEmailId.Value)

            if (ddlStatus == null ||
                ddlStatus.SelectedIndex == -1 ||
                ddlStatus.SelectedValue == null ||
                Convert.ToString(ddlStatus.SelectedValue).Trim() == "")
            {
                string message = "Please select status from dropdown list";
                ShowScriptMessage(message);
                return false;
            }


            

            //if (LoginMode.ToUpper() == "AssigneeUser".ToUpper())
            //{
            //    string message = "alert('Please select status from dropdown list');";
            //    ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), Guid.NewGuid().ToString(), message, true);
            //    return false;
            //}

            if (LoginMode.ToUpper() == "AssigneeUser".ToUpper() || LoginMode.ToUpper() == "AdminUser".ToUpper())
            {
                switch (Convert.ToInt32(ddlStatus.SelectedValue))
                {
                    case (int)CommonCls.EnumCls.RequestStatus.Open:
                        {
                            string message = "Assignee is not allow to submit request with Open status";
                            ShowScriptMessage(message);
                            return false;
                        }
                }

                if (txtAssigneeRemarks == null ||
                Convert.ToString(txtAssigneeRemarks.Text).Trim() == "")
                {
                    string message = "Please give Remarks in AssigneeRemarks field";
                    ShowScriptMessage(message);
                    return false;
                }
            }
            else if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
            {
                switch (Convert.ToInt32(ddlStatus.SelectedValue))
                {
                    case (int)CommonCls.EnumCls.RequestStatus.InProgress:
                        {
                            string message = "Requester is not allow to submit request with InProgress status";
                            ShowScriptMessage(message);
                            return false;
                        }
                }

                if (txtRequesterContactNo == null ||
              Convert.ToString(txtRequesterContactNo.Text).Trim() == "")
                {
                    string message = "Please input Requester Contact No.";
                    ShowScriptMessage(message);
                    return false;
                }

                if (FileUploadApprover.HasFile)
                {
                    
                }
                else
                {
                    string message = "Please Select Approver File";
                    ShowScriptMessage(message);
                    return false;
                }
            }

            //if (ddlPriority == null ||
            // ddlPriority.SelectedIndex == -1 ||
            // ddlPriority.SelectedValue == null ||
            // Convert.ToString(ddlPriority.SelectedValue).Trim() == "")
            //{
            //    return false;
            //}

            if (txtRequesterLocation.Text == null ||
               Convert.ToString(txtRequesterLocation.Text).Trim() == "")
            {
                string message = "Please provide Requester Location";
                ShowScriptMessage(message);
                return false;
            }

            if (txtDescription == null ||
                Convert.ToString(txtDescription.Text).Trim() == "")
            {
                string message = "Please provide request Description";
                ShowScriptMessage(message);
                return false;
            }


            return isTrue;
        }



        public void GetTicketsDetailsViewMode(string RequestID)
        {
            BAL_SSD ObjBAL = new BAL_SSD();
            DataTable dtDetails = new DataTable();
            ClsUser SessionUserCls = (ClsUser)(Session["User"]);
            string LoginMode = SessionUserCls.LoginMode;

            dtDetails = ObjBAL.GetTicketsDetailsViewMode(RequestID);
            if (dtDetails != null && dtDetails.Rows.Count > 0)
            {

                //txtEmpCode.Text = Convert.ToString(dtDetails.Rows[0]["AffectedEndUserId"]);
                txtEmpCode.Text = Convert.ToString(dtDetails.Rows[0]["AffectedEndUserName"]);
                txtRequestArea.Text = Convert.ToString(dtDetails.Rows[0]["RequestArea"]);
                txtAssigneeGroup.Text = Convert.ToString(dtDetails.Rows[0]["AssigneeGroup"]);
                txtAssigneePhone.Text = Convert.ToString(dtDetails.Rows[0]["AssigneePhoneNo"]);
                hdfAssigneeEmailId.Value = Convert.ToString(dtDetails.Rows[0]["AssigneeEmailId"]).Trim();
                txtAssigneeRemarks.Text = Convert.ToString(dtDetails.Rows[0]["AssigneeRemarks"]);
                txtRequesterContactNo.Text = Convert.ToString(dtDetails.Rows[0]["EmployeeExtension"]);
                hdfAffectedEndUser.Value = Convert.ToString(dtDetails.Rows[0]["AffectedEndUserId"]);
                hdfRequestArea.Value = Convert.ToString(dtDetails.Rows[0]["RequestAreaId"]);
                hdfAssignee.Value = Convert.ToString(dtDetails.Rows[0]["AssigneeId"]);
                txtExpectedClosingTime.Text = Convert.ToString(dtDetails.Rows[0]["ExpectedClosingTime"]);
                txtRequesterDeptName.Text = Convert.ToString(dtDetails.Rows[0]["RequesterDeptName"]);
                txtRequesterLocation.Text = Convert.ToString(dtDetails.Rows[0]["RequesterLocation"]);
                chkChangeApp.Enabled = false;
                if (dtDetails.Rows[0]["RequestType"].ToString() == "CR")
                {
                    chkChangeApp.Checked = true;
                }
                if (hdfRequestArea.Value != null && Convert.ToString(hdfRequestArea.Value) != "")
                {
                    GetAssignee(Convert.ToInt32(hdfRequestArea.Value), "");
                    if (ddlAssignee != null && ddlAssignee.Items.Count > 0)
                        ddlAssignee.SelectedValue = Convert.ToString(dtDetails.Rows[0]["AssigneeId"]);
                }

                //New Cat Bind

                string VerMapID = hdfRequestArea.Value;
               // string VertivcalMapId = GetCatSubCatId(VerMapID);
                var result = GetCatSubCatId(VerMapID);
                string catId = result.CatId;
                string subCatId = result.SubCatId;

               // string CatId = "16";
                if (!string.IsNullOrEmpty(catId))
                {
                    ddlCat.SelectedValue = catId.Trim();
                    
                }

                //Sub
                string CategoryId = catId;

                ObjBAL = new BAL_SSD();
                DataTable dtCorp = new DataTable();
                dtCorp = ObjBAL.GetSubCat_Corp(CategoryId);
                if (dtCorp != null && dtCorp.Rows.Count > 0)
                {
                    ddlSubCat.DataSource = dtCorp;
                    ddlSubCat.DataTextField = "SubCat";
                    ddlSubCat.DataValueField = "SubCatId";
                    ddlSubCat.DataBind();

                    ddlSubCat.Items.Insert(0, new ListItem("Select a Subcategory", "0"));
                }
               // string SubCatId = "57";
                if (!string.IsNullOrEmpty(subCatId))
                {
                    ddlSubCat.SelectedValue = subCatId.Trim();

                }

                //Close

                string sStatusValue = Convert.ToString(dtDetails.Rows[0]["Status"]);
                if (!string.IsNullOrEmpty(sStatusValue))
                {

                    if (sStatusValue == "5")
                    {
                        ddlStatus.SelectedIndex = 0;
                        txtDescription.Enabled = true;
                    }
                    else
                    {
                        ddlStatus.SelectedValue = sStatusValue.Trim();
                        Session["Status"] = Convert.ToInt32(sStatusValue);
                    }
                }
                else
                    Session["Status"] = 0;


                //string sPriorityValue = Convert.ToString(dtDetails.Rows[0]["Priority"]);
                //if (!string.IsNullOrEmpty(sPriorityValue))
                //    ddlPriority.SelectedValue = sPriorityValue;

                txtDescription.Text = Convert.ToString(dtDetails.Rows[0]["Description"]);
                txtReportedEndUser.Text = Convert.ToString(dtDetails.Rows[0]["RequesterName"]);
                hdfReportedEndUser.Value = Convert.ToString(dtDetails.Rows[0]["RequesterId"]);
                hdfReportedEndUserEmailId.Value = Convert.ToString(dtDetails.Rows[0]["RequesterEmail"]);

                Session["RequestID"] = RequestID;
                BindAttachments();
                BindAttachments_Approver();
            }
        }

        private void BindAttachments()
        {
            string RequestID = Convert.ToString(Session["RequestID"]);
            if (!string.IsNullOrEmpty(RequestID))
            {
                AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["AttachmentFolder"].ToString();
                //string sPath = string.Format("{0}", Server.MapPath("~/SSDUploads/"));
                string sPath = string.Format("{0}", AttachmentFolder);
                string sFile = string.Format("{0}{1}{2}", "*SSDPRO_", RequestID, ".*");
                string[] filePaths = Directory.GetFiles(sPath, sFile);
                List<ListItem> files = new List<ListItem>();
                foreach (string filePath in filePaths)
                {
                    files.Add(new ListItem(Path.GetFileName(filePath), filePath));
                }
                gvAttachments.Visible = true;
                gvAttachments.DataSource = files;
                gvAttachments.DataBind();
            }
            ShowHideEnableDisableControls();
        }
        private void BindAttachments_Approver()
        {
            string RequestID = Convert.ToString(Session["RequestID"]);
            if (!string.IsNullOrEmpty(RequestID))
            {
                AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["AttachmentFolder"].ToString();
                //string sPath = string.Format("{0}", Server.MapPath("~/SSDUploads/"));
                string sPath = string.Format("{0}", AttachmentFolder);
                string sFile = string.Format("{0}{1}{2}", "*Approver_", RequestID, ".*");
                string[] filePaths = Directory.GetFiles(sPath, sFile);
                List<ListItem> files = new List<ListItem>();
                foreach (string filePath in filePaths)
                {
                    files.Add(new ListItem(Path.GetFileName(filePath), filePath));
                }
                gvAttachments_Approver.Visible = true;
                gvAttachments_Approver.DataSource = files;
                gvAttachments_Approver.DataBind();
            }
            ShowHideEnableDisableControls();
        }

        private void ShowHideEnableDisableControls()
        {
            if (Session["Status"] != null && Convert.ToString(Session["Status"]) != "")
            {
                int sStatusValue = (int)(Session["Status"]);

                string RequestID = Convert.ToString(Session["RequestID"]);

                ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                string LoginMode = SessionUserCls.LoginMode;

                if (!string.IsNullOrEmpty(sStatusValue.ToString()) &&
                  !string.IsNullOrEmpty(RequestID) &&
                  !string.IsNullOrEmpty(LoginMode))
                {
                    if (LoginMode.ToUpper() == "AssigneeUser".ToUpper() || LoginMode.ToUpper() == "AdminUser".ToUpper())
                    {
                        if (Convert.ToInt32(ddlStatus.SelectedValue) != Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Open))
                        {
                            string value = Convert.ToString(Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Open));
                            ddlStatus.Items.Remove(ddlStatus.Items.FindByValue(value));
                        }

                        ddlAssignee.Enabled = false;
                        txtRequesterContactNo.Enabled = false;
                        btnShowTreeView.Visible = false;
                        switch (sStatusValue)
                        {
                            case (int)CommonCls.EnumCls.RequestStatus.Open:
                                {
                                    btnShowTreeView.Visible = false;
                                    //lnkSubmit.Visible = false;
                                    ddlStatus.Enabled = true;
                                    txtAssigneeRemarks.Enabled = true;
                                    FileUploadApprover.Visible = false;
                                    txtRequesterLocation.Enabled = false;

                                    break;
                                }
                            case (int)CommonCls.EnumCls.RequestStatus.InProgress:
                                {
                                    ddlStatus.Enabled = true;
                                    txtAssigneeRemarks.Enabled = true;
                                    FileUploadApprover.Visible = false;
                                    txtRequesterLocation.Enabled = false;
                                    break;
                                }
                            case (int)CommonCls.EnumCls.RequestStatus.Query_To_User:
                                {
                                    ddlStatus.Enabled = true;
                                    lnkSubmit.Visible = false;
                                    txtAssigneeRemarks.Enabled = true;
                                    FileUploadApprover.Visible = false;
                                    txtRequesterLocation.Enabled = false;
                                    break;
                                }
                            default://Closed
                                {
                                    ddlAssignee.Enabled = false;
                                    lnkSubmit.Visible = false;
                                    ddlStatus.Enabled = false;
                                    FileUploadApprover.Visible = false;
                                    break;
                                }
                        }
                    }
                    else if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
                    {
                        btnShowTreeView.Visible = false;
                        ddlAssignee.Enabled = false;
                        string value = string.Empty;

                        if (Convert.ToInt32(ddlStatus.SelectedValue) != Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Query_To_User))
                        {
                            value = Convert.ToString(Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Query_To_User));
                            ddlStatus.Items.Remove(ddlStatus.Items.FindByValue(value));
                        }


                        if (Convert.ToInt32(ddlStatus.SelectedValue) != Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Open))
                        {
                            value = Convert.ToString(Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Open));
                            ddlStatus.Items.Remove(ddlStatus.Items.FindByValue(value));
                        }


                        if (Convert.ToInt32(ddlStatus.SelectedValue) != Convert.ToInt32(CommonCls.EnumCls.RequestStatus.InProgress))
                        {
                            value = Convert.ToString(Convert.ToInt32(CommonCls.EnumCls.RequestStatus.InProgress));
                            ddlStatus.Items.Remove(ddlStatus.Items.FindByValue(value));
                        }

                        //value = Convert.ToString(Convert.ToInt32(CommonCls.EnumCls.RequestStatus.InProgress));
                        //ddlStatus.Items.Remove(ddlStatus.Items.FindByValue(value));

                        value = Convert.ToString(Convert.ToInt32(CommonCls.EnumCls.RequestStatus.Transfer_Call));
                        ddlStatus.Items.Remove(ddlStatus.Items.FindByValue(value));

                        switch (sStatusValue)
                        {
                            case (int)CommonCls.EnumCls.RequestStatus.Open:
                                {
                                    divAssigneeRemarks.Visible = false;
                                    lnkSubmit.Visible = false;
                                    ddlStatus.Enabled = true;
                                    txtRequesterContactNo.Enabled = true;
                                    txtDescription.Enabled = true;
                                    break;
                                }
                            case (int)CommonCls.EnumCls.RequestStatus.InProgress:
                                {
                                    divAssigneeRemarks.Visible = false;
                                    lnkSubmit.Visible = false;
                                    ddlStatus.Enabled = true;
                                    txtRequesterContactNo.Enabled = false;
                                    txtDescription.Enabled = true;
                                    break;
                                }
                            case (int)CommonCls.EnumCls.RequestStatus.Query_To_User:
                                {
                                    lnkSubmit.Visible = true;
                                    ddlStatus.Enabled = true;
                                    txtAssigneeRemarks.Enabled = false;
                                    divAssigneeRemarks.Visible = true;
                                    txtRequesterContactNo.Enabled = true;
                                    txtDescription.Enabled = true;
                                    FileUploadControl.Visible = true;
                                    break;
                                }
                            default://Closed
                                {
                                    txtRequesterContactNo.Enabled = false;
                                    lnkSubmit.Visible = false;
                                    ddlStatus.Enabled = false;
                                    break;
                                }
                        }
                    }
                }
            }
        }

        protected void DownloadFile(object sender, EventArgs e)
        {
            string filePath = (sender as LinkButton).CommandArgument;
            Response.ContentType = ContentType;
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
            Response.WriteFile(filePath);
            Response.End();
        }


        //protected void DeleteFile(object sender, EventArgs e)
        //{
        //    string filePath = (sender as LinkButton).CommandArgument;
        //    File.Delete(filePath);
        //    BindAttachments();
        //}
        protected void lnkbtnDownloadFile_Click(object sender, EventArgs e)
        {
            try
            {
                string sPath = Server.MapPath("~/SSDUploads/");
                string filePath = string.Format("{0}{1}", sPath, lnkbtnDownloadFile.Text.Trim());
                Response.ContentType = ContentType;
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
                Response.WriteFile(filePath);
                Response.End();
            }
            catch (Exception exp)
            {
                throw exp;
            }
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

        public string GetActivityLog()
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
                        data += "<tr><td colspan='6'>No record found! </td></tr>";
                        ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                        string LoginMode = SessionUserCls.LoginMode;

                        if (!string.IsNullOrEmpty(LoginMode))
                        {
                            string RequestID = Convert.ToString(Request.QueryString["RequestID"]);
                            if (!string.IsNullOrEmpty(RequestID))
                            {
                                RequestID = CommonCls.Function.Decrypt(RequestID);

                                dt = ObjBAL.GetAcitvityLog(Convert.ToInt32(RequestID));

                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    data = string.Empty;
                                    int iCount = 0;
                                    foreach (DataRow drr in dt.Rows)
                                    {
                                        iCount++;
                                        data += "<tr><td>" + iCount + "</td><td>" +
                                                Convert.ToString(drr["RequestId"]) + "</td><td>" +
                                                Convert.ToString(drr["Action"]) + "</td><td>" +
                                                Convert.ToString(drr["ActionTakenBy"]) + "</td><td>" +
                                                Convert.ToString(drr["ActionTakenOn"]) + "</td><td>" +
                                                Convert.ToString(drr["Status"]) + "</td></tr>";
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

                Session["LogActivityData"] = data;
            }
            else
            {
                if (Session["LogActivityData"] != null)
                    data = Convert.ToString(Session["LogActivityData"]);
            }
            return data;
        }


        protected void lnkReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void ddlAssignee_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (hdfRequestArea.Value != null && Convert.ToString(hdfRequestArea.Value) != "")
                {
                    if (ddlAssignee != null && ddlAssignee.SelectedValue != null)
                    {
                        string AssigneeId = Convert.ToString(ddlAssignee.SelectedValue);
                        GetAssignee(Convert.ToInt32(hdfRequestArea.Value), AssigneeId);
                    }
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            finally
            {

            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClsUser SessionUserCls = (ClsUser)(Session["User"]);
            string LoginMode = SessionUserCls.LoginMode;
            if (!string.IsNullOrEmpty(LoginMode) && !string.IsNullOrEmpty(ddlStatus.SelectedValue))
            {
                int sStatusValue = Convert.ToInt32(ddlStatus.SelectedValue);
                if (LoginMode.ToUpper() == "AssigneeUser".ToUpper() || LoginMode.ToUpper() == "AdminUser".ToUpper())
                {
                    switch (sStatusValue)
                    {
                        case (int)CommonCls.EnumCls.RequestStatus.Open:
                            {
                                ddlAssignee.Enabled = false;
                                btnShowTreeView.Visible = false;
                                lnkSubmit.Visible = false;
                                break;
                            }
                        case (int)CommonCls.EnumCls.RequestStatus.Transfer_Call:
                            {
                                ddlAssignee.Enabled = true;
                                //btnShowTreeView.Visible = true;
                                ddlCat.Enabled = true;
                                ddlSubCat.Enabled = true;
                                lnkSubmit.Visible = true;
                                break;
                            }
                        case (int)CommonCls.EnumCls.RequestStatus.Query_To_User:
                        case (int)CommonCls.EnumCls.RequestStatus.InProgress:
                        case (int)CommonCls.EnumCls.RequestStatus.Closed:
                            {
                                ddlAssignee.Enabled = false;
                                btnShowTreeView.Visible = false;
                                lnkSubmit.Visible = true;
                                break;
                            }
                    }

                }
                else if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
                {
                    btnShowTreeView.Visible = false;
                    switch (sStatusValue)
                    {
                        case (int)CommonCls.EnumCls.RequestStatus.Open:
                        case (int)CommonCls.EnumCls.RequestStatus.InProgress:
                        case (int)CommonCls.EnumCls.RequestStatus.Transfer_Call:
                            {
                                lnkSubmit.Visible = false;
                                break;
                            }
                        case (int)CommonCls.EnumCls.RequestStatus.Query_To_User:
                            {
                                lnkSubmit.Visible = true;
                                break;
                            }
                        case (int)CommonCls.EnumCls.RequestStatus.Closed:
                            {
                                lnkSubmit.Visible = true;
                                break;
                            }
                        default://Closed
                            {
                                lnkSubmit.Visible = false;
                                break;
                            }
                    }
                }
            }

        }

        protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (FileUploadControl.FileBytes.Length > 1048576)
            {
                args.IsValid = false;
            }
            else
            {
                args.IsValid = true;
            }
        }

        protected void ddlCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlSubCat.Items.Clear();
                string CategoryId = ddlCat.SelectedValue;

                ObjBAL = new BAL_SSD();
                DataTable dtCorp = new DataTable();
                dtCorp = ObjBAL.GetSubCat_Corp(CategoryId);
                if (dtCorp != null && dtCorp.Rows.Count > 0)
                {
                    ddlSubCat.DataSource = dtCorp;
                    ddlSubCat.DataTextField = "SubCat";
                    ddlSubCat.DataValueField = "SubCatId";
                    ddlSubCat.DataBind();

                    ddlSubCat.Items.Insert(0, new ListItem("Select a Subcategory", "0"));
                }
                if (dt != null)
                    dt.Dispose();
                ObjBAL = null;
            }
            catch (Exception exp)
            {
                throw exp;
            }
            finally
            {

            }
        }
        protected void ddlSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string CatId = ddlCat.SelectedValue.ToString();
                string SubCatId = ddlSubCat.SelectedValue.ToString();
                string VertivcalMapId = GetVerMapId(CatId,SubCatId);

                if (VertivcalMapId != null)
                {

                    string nodeVerticalMapID = VertivcalMapId;
                    if (!string.IsNullOrEmpty(nodeVerticalMapID))
                    {
                        CrpoComuId.Visible = false;
                        hdfRequestArea.Value = nodeVerticalMapID;

                        //txtRequestArea.Text = Convert.ToString(tvCategory.SelectedNode.Text).Trim();
                        //hdfRequestArea.Value = Convert.ToString(tvCategory.SelectedNode.Value).Trim();
                        //if (hdfRequestArea.Value != null && Convert.ToString(hdfRequestArea.Value) != "")
                        //{
                            GetAssignee(Convert.ToInt32(nodeVerticalMapID), "");

                            //ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                            //string LoginMode = SessionUserCls.LoginMode;
                            //if (!string.IsNullOrEmpty(LoginMode) && !string.IsNullOrEmpty(ddlStatus.SelectedValue))
                            //{
                            //    if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
                            //    {
                            //        string ParentText = (tvCategory.SelectedNode.Parent).Parent.Text;
                            //        if (ParentText.ToUpper() == "Corporate communication Services".ToUpper())
                            //            CrpoComuId.Visible = true;
                            //    }
                            //}

                        //}
                        GetAssigneeDetails(Convert.ToInt32(nodeVerticalMapID));
                       // tvCategory.SelectedNode.Selected = false;
                    }
                    else
                    {
                        //txtRequestArea.Text = string.Empty;
                        //hdfRequestArea.Value = string.Empty;
                    }
                

                
                }
                else
                {
                    //txtRequestArea.Text = string.Empty;
                    //hdfRequestArea.Value = string.Empty;
                }
            }
            catch (Exception exp)
            {
                txtRequestArea.Text = string.Empty;
                hdfRequestArea.Value = string.Empty;
                throw exp;
            }
            finally
            { }
        }

        public string GetVerMapId(string CatId,string SubCatId)
        {
            string _VerMapId = string.Empty;
            ObjBAL = new BAL_SSD();
            dt = new DataTable();
            dt = ObjBAL.Corp_GetVerMapiId(CatId, SubCatId);
            if (dt != null && dt.Rows.Count > 0)
            {
              
               _VerMapId = Convert.ToString(dt.Rows[0]["VerMapId"]).Trim();
                
            }
            return _VerMapId;
            ObjBAL = null;
        }
        public (string CatId, string SubCatId) GetCatSubCatId(string VerMapID)
        {
            string _CatId = string.Empty;
            string _SubCatId = string.Empty;
            ObjBAL = new BAL_SSD();
            dt = new DataTable();
            dt = ObjBAL.Corp_GetCatSubCatId(VerMapID);
            if (dt != null && dt.Rows.Count > 0)
            {
                _CatId = Convert.ToString(dt.Rows[0]["CatId"]).Trim();
                _SubCatId = Convert.ToString(dt.Rows[0]["SubCatId"]).Trim();

            }
            ObjBAL = null;
            return (_CatId, _SubCatId);
        }

    }
}