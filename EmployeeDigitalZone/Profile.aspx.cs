using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.DirectoryServices;
using System.Security.Principal;
using BAL;
using EmployeeDigitalZone.CommonCls;
using Newtonsoft.Json;
using System.IO;
using System.Drawing;
using System.Text;
using EmployeeDigitalZone.Models;

namespace EmployeeDigitalZone
{
    public partial class Profile : System.Web.UI.Page
    {
        DBMethods obj = new DBMethods();
        BCGBAL objBCGBAL = new BCGBAL();
        StringBuilder htmlTable = new StringBuilder();

        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            try
            {
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                    CheckAadharFiles();
                    checkIsInsuranceFileAvailable();
                    if (!string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
                    {
                        if (!objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(user.EmpCode))))
                            Response.Redirect("BCGAcknowledgement.aspx");
                    }

                    if (!Page.IsPostBack)
                    {
                        DataSet dsProfile = obj.GetEmployeeProfileByDomainId(Convert.ToString(user.DomainID));

                        if (dsProfile != null && dsProfile.Tables.Count > 0)
                        {
                            DataTable dtEmployeeBasic = dsProfile.Tables[0];
                            DataTable dtEmployeeAddress = dsProfile.Tables[1];
                            DataTable dtEmployeeEducation = dsProfile.Tables[2];
                            DataTable dtEmployeeWorkExperience = dsProfile.Tables[3];

                            if (dtEmployeeBasic != null && dtEmployeeBasic.Rows.Count > 0)
                            {
                                string empGrade = dtEmployeeBasic.Rows[0]["EmpGrade"].ToString();

                                string skipEmpGrades = ConfigurationManager.AppSettings["SkipEmpGrades"].ToString();
                                if (!skipEmpGrades.Contains(empGrade))
                                {
                                    BindBasicInformation(dtEmployeeBasic);
                                    BindAddressInformation(dtEmployeeAddress);
                                    BindEducation(dtEmployeeEducation);
                                    BindWorkExperience(dtEmployeeWorkExperience);
                                }
                                else
                                {
                                    Response.Redirect("Information.aspx");
                                }
                            }
                            else
                            {
                                //ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('There is no data available, kindly contact your respective BU HR');window.location.href = 'Profile.aspx'"), true);
                            }
                        }
                    }
                }
                else
                { Response.Redirect("Default.aspx"); }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(Page.GetType(), "validation", "<script language='javascript'>alert('"+ ex.InnerException + " ')</script>");
                
            }
        }

        public void BindBasicInformation(DataTable dt)
        {
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                lblEmpCode.Text = dr["EmpCode"].ToString();
                lblEmpEmail.Text = dr["EmailId"].ToString();
                lblEmpName.Text = dr["EmpName"].ToString();
                lblEmpLocation.Text = dr["EmpLocation"].ToString();
                lblBU.Text = dr["Zbu"].ToString();
                lblVertical.Text = dr["Zvert"].ToString();
                lblFunction.Text = dr["Zfunc"].ToString();
                lblCompany.Text = dr["Company"].ToString();
                lblCostCenter.Text = dr["CostCenterCode"].ToString();
                lblDepartment.Text = dr["DeptName"].ToString();
                lblDesignation.Text = dr["Designation"].ToString();
                lblDOB.Text = dr["DateOfBirth"].ToString();
                lblGender.Text = dr["Gender"].ToString();
                lblGrade.Text = dr["EmpGrade"].ToString();
                lblJoiningDate.Text = dr["JoinDate"].ToString();
                //lblMaritalStatus.Text= dr[].ToString();
                lblMobileNo.Text = dr["MobileNo"].ToString();
                lblPAN.Text = dr["PANNumber"].ToString();
                lblAadhaar.Text = dr["AadhaarId"].ToString();
                lblPassport.Text = dr["PassportDetails"].ToString();
                lblReportingManager.Text = dr["ReportingManager"].ToString();
                lblOfficeState.Text = dr["State"].ToString();
            }
        }

        public void BindAddressInformation(DataTable dt)
        {
            DataTable dtEmpty = null;
            if (dt != null && dt.Rows.Count > 0)
            {
                gvAddress.DataSource = dt;
                gvAddress.DataBind();
            }
            else
            {
                gvAddress.DataSource = dtEmpty;
                gvAddress.DataBind();
            }
        }
        public void BindEducation(DataTable dt)
        {
            DataTable dtEmpty = null;
            if (dt != null && dt.Rows.Count > 0)
            {
                gvEducation.DataSource = dt;
                gvEducation.DataBind();
                ddlCertificate.Items.Clear();
                ddlCertificate.DataSource = dt;
                ddlCertificate.DataTextField = "CertificateText";
                ddlCertificate.DataValueField = "CertificateText";
                ddlCertificate.DataBind();
                ddlCertificate.Items.Insert(0, new ListItem("--Select Certificate--", "0"));
            }
            else
            {
                gvEducation.DataSource = dtEmpty;
                gvEducation.DataBind();
            }
        }
        public void BindWorkExperience(DataTable dt)
        {
            DataTable dtEmpty = null;
            if (dt != null && dt.Rows.Count > 0)
            {
                gvExperience.DataSource = dt;
                gvExperience.DataBind();
                ddlCompany.Items.Clear();
                ddlCompany.DataSource = dt;
                ddlCompany.DataTextField = "Arbgb";
                ddlCompany.DataValueField = "Arbgb";
                ddlCompany.DataBind();
                ddlCompany.Items.Insert(0, new ListItem("--Select Company--", "0"));
            }
            else
            {
                gvExperience.DataSource = dtEmpty;
                gvExperience.DataBind();
            }
        }

        protected void lnkSubmit_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (!string.IsNullOrEmpty(txtMobileNo.Text.Trim()))
            {
                BAL.BAL_SSD Objbal = new BAL_SSD();
                ClsEmployeeData ObjCls = new ClsEmployeeData();
                //ObjCls.DomainId = Convert.ToString(Session["domainId"]);
                //ObjCls.MobileNo = Convert.ToString(txtMobileNo.Text.Trim());
                ObjCls.DomainId = Convert.ToString(user.DomainID);
                ObjCls.MobileNo = Convert.ToString(txtMobileNo.Text.Trim());
                ObjCls.EmpCode = user.EmpCode == null ? "" : Convert.ToString(user.EmpCode);
                ObjCls.EmpName = user.Name == null ? "" : Convert.ToString(user.Name);
                ObjCls.EmailId = user.EMailId == null ? "" : Convert.ToString(user.EMailId);
                ObjCls.DateOfBirth = Session["EmpDOB"] == null ? "" : Convert.ToString(Session["EmpDOB"]);
                string JsonData = JsonConvert.SerializeObject(ObjCls);
                string sMessage = Objbal.UpdateEmployeeData(JsonData);
                if (sMessage == "success")
                {
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Mobile No Updated successfully!');window.location.href = 'Profile.aspx'"), true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Mobile No fail to Updated please try again!');window.location.href = 'Profile.aspx'"), true);
                }
                Objbal = null;
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Please enter your Mobile No');window.location.href = 'Profile.aspx'"), true);
            }
        }



        protected void lnk_UpdateAadhar_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            try
            {
                if (string.IsNullOrEmpty(txtAadharNo.Text.Trim()) || txtAadharNo.Text.Trim().Length < 12)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Please input 12 digit Aadhaar Card Number!');window.location.href = 'Profile.aspx'"), true);
                }

                if (FileUploadControl.HasFile)
                {
                    string fileNameWithOutExt = Path.GetFileNameWithoutExtension(FileUploadControl.FileName);
                    string fileNamExt = Path.GetExtension(FileUploadControl.FileName);
                    if (fileNamExt.ToLower() == ".pdf" || fileNamExt.ToLower() == ".jpeg" || fileNamExt.ToLower() == ".jpg")
                    {
                        string AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["AadharAttachmentFolder"].ToString();
                        string sPath = string.Format("{0}{1}{2}", AttachmentFolder, Convert.ToString(user.EmpCode), fileNamExt.ToLower());

                        if (Directory.Exists(AttachmentFolder))
                        {

                            DeleteDuplicateFiles();
                            FileUploadControl.SaveAs(sPath);
                            /*Session["EmpCode"] = dr["EmpCode"].ToString();
                        Session["EmailId"] = dr["EmailId"].ToString();
                        Session["EmpName"] = dr["EmpName"].ToString();
                        Session["CompanyName"] = dr["CompanyName"].ToString();
                        Session["Designation"] = dr["Designation"].ToString();
                        Session["EmpGrade"] = Convert.ToString(dr["EmpGrade"]);
                        Session["DeptName"] = Convert.ToString(dr["DeptName"]);
                        Session["BasicSalary"] = dr["BasicSalary"].ToString(); // add by Manish Date 20-03-2019
                        Session["EmpDOB"] = dr["DateOfBirth"].ToString(); // add by Manish Date 28-03-2019
                        Session["Emplocation"] = dr["locationtype"].ToString(); // add by Manish Date 09-04-2019
                             */

                            BAL.BAL_SSD Objbal = new BAL_SSD();
                            ClsEmployeeData ObjCls = new ClsEmployeeData();
                            ObjCls.DomainId = Convert.ToString(user.DomainID);
                            ObjCls.AadhaarNo = Convert.ToString(txtAadharNo.Text.Trim());
                            ObjCls.EmpCode = user.EmpCode == null ? "" : Convert.ToString(user.EmpCode);
                            ObjCls.EmpName = user.Name == null ? "" : Convert.ToString(user.Name);
                            ObjCls.EmailId = user.EMailId == null ? "" : Convert.ToString(user.EMailId);
                            ObjCls.AadhaarFile = Convert.ToString(user.EmpCode) + fileNamExt.ToLower();
                            ObjCls.DateOfBirth = Session["EmpDOB"] == null ? "" : Convert.ToString(Session["EmpDOB"]);

                            //Session["EmpCode"] 
                            string JsonData = JsonConvert.SerializeObject(ObjCls);
                            string sMessage = Objbal.UpdateEmployeeAadharData(JsonData);
                            Objbal = null;
                            ObjCls = null;

                            if (sMessage == "success")
                            {
                                CheckAadharFiles();
                                ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Aadhaar Card Number Updated successfuly!');window.location.href = 'Profile.aspx'"), true);
                            }
                            else
                            {
                                ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Aadhaar Card Number fail to Updated please try again!');window.location.href = 'Profile.aspx'"), true);
                            }

                        }
                        else
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('File upload directory not exist');window.location.href = 'Profile.aspx'"), true);
                        }
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Please upload pdf, jpg or jpeg file extension only!');window.location.href = 'Profile.aspx'"), true);
                    }
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Please select Aadhaar Card copy to upload!');window.location.href = 'Profile.aspx'"), true);
                }
            }
            catch (Exception exp)
            {
                ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Aadhaar Card copy not upload please try again!" + exp.Message.ToString() + "');window.location.href = 'Profile.aspx'"), true);
            }
            finally
            {

            }
        }

        protected void lnkdownloadAadhar_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
            {
              
                string AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["AadharAttachmentFolder"].ToString();
                string sFileName = string.Format("{0}{1}", Convert.ToString(user.EmpCode), ".*");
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


        private void DeleteDuplicateFiles()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
            {
                string AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["AadharAttachmentFolder"].ToString();
                string sFileName = string.Format("{0}{1}", Convert.ToString(user.EmpCode), ".*");

                if (Directory.Exists(AttachmentFolder))
                {
                    string[] filePaths = Directory.GetFiles(AttachmentFolder, sFileName);
                    foreach (string filePath in filePaths)
                    {
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                    }
                }
            }
        }


        private void CheckAadharFiles()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
            {
                string AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["AadharAttachmentFolder"].ToString();
                string sFileName = string.Format("{0}{1}", Convert.ToString(user.EmpCode), ".*");

                if (Directory.Exists(AttachmentFolder))
                {
                    string[] filePaths = Directory.GetFiles(AttachmentFolder, sFileName);
                    if (filePaths != null && filePaths.Length > 0)
                    {
                        lnkdownloadAadhar.Visible = true;
                    }
                    else { lnkdownloadAadhar.Visible = false; }
                }
            }
        }

        protected void chkConfirm_CheckedChanged(object sender, EventArgs e)
        {
            if (chkConfirm.Checked == true)
            {
                btnUpdateAadharNo.Disabled = false;
            }
            else
            {
                btnUpdateAadharNo.Disabled = true;
            }
        }


        #region Education Details
        protected void ddlCertificate_SelectedIndexChanged(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            try
            {
                #region Get Employee Previous Education Details
                string strEmpCode = Convert.ToString(user.EmpCode);
                string strCertificate = ddlCertificate.SelectedItem.Text;
                DataSet dsEmployeeEducationDetails = new DataSet();

                if (strCertificate == "--Select Certificate--")
                {
                    txtCourseType.Text = "";
                    txtBranchStudy.Text = "";
                    txtDuration.Text = "";
                    txtPeriods.Text = "";
                }
                else
                {
                    dsEmployeeEducationDetails = obj.GetEmployeeEducationDetails(strEmpCode, strCertificate);

                    if (dsEmployeeEducationDetails.Tables.Count > 0 && dsEmployeeEducationDetails.Tables[0].Rows.Count > 0)
                    {
                        txtCourseType.Text = dsEmployeeEducationDetails.Tables[0].Rows[0]["CourseType"].ToString();
                        txtBranchStudy.Text = dsEmployeeEducationDetails.Tables[0].Rows[0]["BranchStudy"].ToString();
                        txtDuration.Text = dsEmployeeEducationDetails.Tables[0].Rows[0]["Duration"].ToString();
                        txtPeriods.Text = dsEmployeeEducationDetails.Tables[0].Rows[0]["Periods"].ToString();
                        lblFileUploadEducationDoc.Text = dsEmployeeEducationDetails.Tables[0].Rows[0]["Documents"].ToString();
                    }
                }
                #endregion
                UpdatePanelEducation.Update();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        protected void lnkUpdateEducation_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            try
            {
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
                {
                    if (ddlCertificate.SelectedItem.Text != "--Select Certificate--")
                    {
                        string strEmpCode = Convert.ToString(user.EmpCode);
                        string strCertificate = ddlCertificate.SelectedItem.Text;
                        string strCourseType = txtCourseType.Text;
                        string strBranchStudy = txtBranchStudy.Text;
                        string strDuration = txtDuration.Text;
                        string strPeriods = txtPeriods.Text;
                        string strDocuments = lblFileUploadEducationDoc.Text;


                        #region Upload Documnets
                        if (fileUploadEducationDoc.HasFile)
                        {
                            string fileNameWithOutExt = Path.GetFileNameWithoutExtension(fileUploadEducationDoc.FileName);
                            string fileNamExt = Path.GetExtension(fileUploadEducationDoc.FileName);
                            if (fileNamExt.ToLower() == ".pdf" || fileNamExt.ToLower() == ".jpeg" || fileNamExt.ToLower() == ".jpg")
                            {
                                string AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["EducationDocuments"].ToString();
                                string sPath = string.Format("{0}{1}{2}", AttachmentFolder, Convert.ToString(user.EmpCode + "_" + strCertificate), fileNamExt.ToLower());

                                //string sDuplicateFilePath = sPath.Replace(fileNamExt, "");

                                if (Directory.Exists(AttachmentFolder))
                                {

                                    if (File.Exists(sPath))
                                    {
                                        File.Delete(sPath);
                                    }
                                    fileUploadEducationDoc.SaveAs(sPath);
                                    strDocuments = sPath.Replace(AttachmentFolder, "");
                                }
                            }
                            else
                            {
                                //lblMessageEducation.ForeColor = Color.Red;
                                //lblMessageEducation.Text = "Please upload pdf, jpg or jpeg file extension only!";
                                ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "MyAlert", "alert('Please upload pdf, jpg or jpeg file extension only!');", true);
                            }
                        }
                        #endregion

                        string strMessage = obj.updateEducationDetails(strEmpCode, strCertificate, strCourseType, strBranchStudy, strDuration, strPeriods, strDocuments);
                        if (strMessage == "success")
                        {
                            DataSet dsGetEducationDetails = new DataSet();
                            dsGetEducationDetails = obj.GetEmployeeProfileByDomainId(Convert.ToString(user.DomainID));
                            DataTable dtEmployeeEducation = dsGetEducationDetails.Tables[2];
                            BindEducation(dtEmployeeEducation);
                            ClearEducationPopupDetails();
                            //lblMessageEducation.Text = "Employee education details updated successfully.";
                            ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "MyAlert", "alert('Employee education details updated successfully.');", true);
                        }
                    }
                    else
                    {
                        //lblMessageEducation.Text = "Please select cerificate type for update education details.";
                        ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "MyAlert", "alert('Please select cerificate type for update education details.');", true);
                    }

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void lnkCloseEducation_Click(object sender, EventArgs e)
        {
            ClearEducationPopupDetails();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "HidePopup", "$('#EducationModal').modal('hide')", true);
        }
        public void ClearEducationPopupDetails()
        {
            ddlCertificate.SelectedIndex = 0;
            txtCourseType.Text = "";
            txtBranchStudy.Text = "";
            txtDuration.Text = "";
            txtPeriods.Text = "";
            lblMessageEducation.Text = "";
        }

        #endregion

        #region Employment Details
        protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            try
            {
                #region Get Employee Previous Employment Details
                string strEmpCode = Convert.ToString(user.EmpCode);
                string strCompany = ddlCompany.SelectedItem.Text;
                DataSet dsEmployeeEmploymentDetails = new DataSet();

                if (strCompany == "--Select Company--")
                {
                    txtJobRole.Text = "";
                    txtIndustry.Text = "";
                }
                else
                {
                    dsEmployeeEmploymentDetails = obj.GetEmployeeEmploymentDetails(strEmpCode, strCompany);

                    if (dsEmployeeEmploymentDetails.Tables.Count > 0 && dsEmployeeEmploymentDetails.Tables[0].Rows.Count > 0)
                    {
                        txtJobRole.Text = dsEmployeeEmploymentDetails.Tables[0].Rows[0]["JobRole"].ToString();
                        txtIndustry.Text = dsEmployeeEmploymentDetails.Tables[0].Rows[0]["Industry"].ToString();
                        lblFileUploadEmploymentDoc.Text = dsEmployeeEmploymentDetails.Tables[0].Rows[0]["EmploymentDocuments"].ToString();
                    }
                }
                #endregion
                UpdatePanelEmployment.Update();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        protected void lnkUpdatePreviousExperience_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            try
            {
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
                {
                    if (ddlCompany.SelectedItem.Text != "--Select Compnay--")
                    {
                        string strEmpCode = Convert.ToString(user.EmpCode);
                        string strCompany = ddlCompany.SelectedItem.Text;
                        string strJobRole = txtJobRole.Text;
                        string strIndustry= txtIndustry.Text;
                        string strDocuments = lblFileUploadEmploymentDoc.Text;

                        #region Upload Documnets
                        if (fileUploadEmploymentDoc.HasFile)
                        {
                            string fileNameWithOutExt = Path.GetFileNameWithoutExtension(fileUploadEmploymentDoc.FileName);
                            string fileNamExt = Path.GetExtension(fileUploadEmploymentDoc.FileName);
                            if (fileNamExt.ToLower() == ".pdf" || fileNamExt.ToLower() == ".jpeg" || fileNamExt.ToLower() == ".jpg")
                            {
                                string AttachmentFolder = System.Configuration.ConfigurationManager.AppSettings["EmploymentDocuments"].ToString();
                                string sPath = string.Format("{0}{1}{2}", AttachmentFolder, Convert.ToString(Session["EmpCode"] + "_" + strCompany), fileNamExt.ToLower());

                                //string sDuplicateFilePath = sPath.Replace(fileNamExt, "");

                                if (Directory.Exists(AttachmentFolder))
                                {

                                    if (File.Exists(sPath))
                                    {
                                        File.Delete(sPath);
                                    }
                                    fileUploadEmploymentDoc.SaveAs(sPath);
                                    strDocuments = sPath.Replace(AttachmentFolder, "");
                                }
                            }
                            else
                            {
                                //lblMessageEducation.ForeColor = Color.Red;
                                //lblMessageEducation.Text = "Please upload pdf, jpg or jpeg file extension only!";
                                ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "MyAlert", "alert('Please upload pdf, jpg or jpeg file extension only!');", true);
                            }
                        }
                        #endregion
                        string strMessage = obj.updateEmploymentDetails(strEmpCode, strCompany, strJobRole, strIndustry, strDocuments);
                        if (strMessage == "success")
                        {
                            DataSet dsGetEducationDetails = new DataSet();
                            dsGetEducationDetails = obj.GetEmployeeProfileByDomainId(Convert.ToString(user.DomainID));
                            DataTable dtEmployeeEducation = dsGetEducationDetails.Tables[2];
                            BindEducation(dtEmployeeEducation);
                            ClearEducationPopupDetails();
                            //lblMessageEducation.Text = "Employee education details updated successfully.";
                            ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "MyAlert", "alert('Employee employment details updated successfully.');", true);
                        }
                    }
                    else
                    {
                        //lblMessageEducation.Text = "Please select cerificate type for update education details.";
                        ScriptManager.RegisterClientScriptBlock(this, typeof(Page), "MyAlert", "alert('Please select companay for update employment details.');", true);
                    }

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void lnkClosePreviousExperience_Click(object sender, EventArgs e)
        {
            ClearEmploymentPopupDetails();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "HidePopup", "$('#PreviousExperienceModal').modal('hide')", true);
        }
        public void ClearEmploymentPopupDetails()
        {
            ddlCompany.SelectedIndex = 0;
            txtJobRole.Text = "";
            txtIndustry.Text = "";
        }
        #endregion

        #region Card Insurance
        private void checkIsInsuranceFileAvailable()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            UserMst_BAL obj = new UserMst_BAL();
            DataTable dt=obj.GetInsuranceAttachment(user.DomainID);
            gvFiles.DataSource = dt;
            gvFiles.DataBind();
            //htmlTable.Append("<table border='0'>");
            //if (dt.Rows.Count > 0)
            //{
            //    foreach (DataRow dr in dt.Rows)
            //    {
            //        htmlTable.Append("<tr><td>");
            //        htmlTable.Append("<a class='ufile' onClientClick='DownloadFile("+dr["FileName"].ToString() +")'>");
            //        htmlTable.Append(dr["RefName"].ToString());
            //        htmlTable.Append("</a>");
            //        htmlTable.Append("</td></tr>");
            //    }
            //}else
            //{
            //    htmlTable.Append("<tr><td>Insurance card not found.</td></tr>");
            //}
            //htmlTable.Append("</table>");
            //DBDataPlaceHolder.Controls.Add(new Literal { Text = htmlTable.ToString() });

            //string AttachmentFolder = ConfigurationManager.AppSettings["CardInsurance"].ToString();
            //string CurrentUsr = Session["domainId"].ToString();
            //string file1 = " Top Up Mediclaim Policy E Card.pdf";
            //string sPath1 = string.Format("{0}{1}-{2}", AttachmentFolder, CurrentUsr, file1);
            //if (File.Exists(sPath1))
            //{
            //    lnkInsurance1.Visible = true;
            //}
        }

        protected void gvFiles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string sFileName = string.Format("{0}{1}", ConfigurationManager.AppSettings["CardInsurance"].ToString(), e.CommandArgument);
            Response.Clear();
            Response.ContentType = "application/octet-stream";
            Response.AppendHeader("Content-Disposition", "filename=" + e.CommandArgument);
            Response.WriteFile(sFileName);
            Response.End();
        }
        #endregion

        protected void lnkWhatsappUpdate_Click(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (user != null && !string.IsNullOrEmpty(txtWhatsappNo.Text.Trim()))
            {
                BAL.BAL_SSD Objbal = new BAL_SSD();
                ClsEmployeeData ObjCls = new ClsEmployeeData();
                ObjCls.DomainId = Convert.ToString(user.DomainID);
                ObjCls.WhatsappNo = Convert.ToString(txtWhatsappNo.Text.Trim());
                ObjCls.EmpCode = user.EmpCode == null ? "" : Convert.ToString(user.EmpCode);
                ObjCls.EmpName = user.Name == null ? "" : Convert.ToString(user.Name);
                ObjCls.EmailId = user.EMailId == null ? "" : Convert.ToString(user.EMailId);
                ObjCls.DateOfBirth = Session["EmpDOB"] == null ? "" : Convert.ToString(Session["EmpDOB"]);
                string JsonData = JsonConvert.SerializeObject(ObjCls);
                string sMessage = Objbal.UpdateEmployeeData(JsonData);
                if (sMessage == "success")
                {
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('WhatsApp Number Updated successfully!');window.location.href = 'Profile.aspx'"), true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('WhatsApp Number fail to Updated please try again!');window.location.href = 'Profile.aspx'"), true);
                }
                Objbal = null;
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Please enter your WhatsApp No');window.location.href = 'Profile.aspx'"), true);
            }
        }
    }
}