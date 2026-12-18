using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity;
using BAL;
using System.Web.Script.Serialization;
using System.Globalization;
using System.Data;
using Newtonsoft.Json;
using System.Web;
using EmployeeDigitalZone.Models;
using System.Configuration;

namespace EmployeeDigitalZone
{
    public partial class RHDetail : System.Web.UI.Page
    {

        string EmpCode = string.Empty;
        string EmailId = string.Empty;
        string EmpName = string.Empty;
        string EmpGrade = string.Empty;
        string Emplocation = string.Empty;
        Decimal BasicSalary = 0;
        string EmpDOB = string.Empty;
        string role = "User";

        public static List<EMPRHDetail> lstEMPRHDetail;
        public static List<MainComponentMaster> lstMainComponentMaster;
        public static List<EmpChildDetail> lstEMPChildDetail;
        public static int i; public static int j; public static Boolean flag;
        public enum MessageType { Success, Error, Info, Warning };

        BCGBAL objBCGBAL = new BCGBAL();
        DBMethods objDB = new DBMethods();

        protected void Page_Load(object sender, EventArgs e)
        {

            DateTime dt = DateTime.Now;

            int i = dt.Day;
            //int i = 22;
            int start = 1, End = 20;
            if (((start <= i) && (End >= i)))
            {
                var starts = "open";
            }
            else
            {
                Response.Redirect("RHDetailsClose.aspx");
            }

            if (Request.QueryString["d"] != null && Request.QueryString["d"] != string.Empty)
            {
                string DomainId = HttpUtility.UrlDecode(Request.QueryString["d"].ToString());
                 role =  Request.QueryString["role"] == null || Request.QueryString["role"] == string.Empty ? role : Request.QueryString["role"];

                DataSet ds = objDB.GetEmployeeBasic(Convert.ToString(DomainId));

                if (ds != null && ds.Tables.Count > 0)
                {
                    DataTable dtUser = ds.Tables[0];
                    if (dtUser != null && dtUser.Rows.Count > 0)
                    {
                        UserInfoModel userq = new UserInfoModel();
                        //(UserInfoModel)Session["__userDetails"];
                        DataRow dr = dtUser.Rows[0];
                        userq.DomainID = dr["DomainId"].ToString();
                        userq.EmpCode = dr["EmpCode"].ToString();
                        userq.Name = dr["EmpName"].ToString();
                        Session["IsQueryStringUrl"] = false;
                        EmpCode = dr["EmpCode"].ToString();
                        userq.EMailId = dr["EmailId"].ToString();
                        userq.Designation= dr["Designation"].ToString();
                        userq.CompanyName = dr["CompanyName"].ToString();
                        userq.Department = dr["DeptName"].ToString();
                        userq.location= dr["locationtype"].ToString();
                        userq.Grade = dr["EmpGrade"].ToString();
                        userq.BasicSalary = Convert.ToDecimal(dr["BasicSalary"].ToString());
                        userq.DateOfBirth = dr["DateOfBirth"].ToString();
                        Session["__userDetails"] = userq;

                        EmpGrade = Convert.ToString(dr["EmpGrade"]);                                                                  
                        BasicSalary = Convert.ToDecimal(dr["BasicSalary"].ToString()); // add by Manish Date 20-03-2019
                        EmpDOB = dr["DateOfBirth"].ToString(); // add by Manish Date 28-03-2019
                        Emplocation = dr["locationtype"].ToString(); // add by Manish Date 09-04-2019
                        if (!string.IsNullOrEmpty(userq.EmpCode) && objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(EmpCode))))
                        {
                            //Response.Redirect(Dashboard.aspx);
                        }
                        else
                        {
                            Response.Redirect("BCGAcknowledgement.aspx");
                        }
                            
                    }
                    if (!Page.IsPostBack)
                    {
                        GetRHComponentForGrade(EmpCode, EmpGrade, BasicSalary, Emplocation);
                    }
                    else
                    {
                        if (txtChild1Name.Value == "")
                        {
                            divChild.Visible = false;
                        }
                    }

                    ChangeText();
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
            else
            {

                UserInfoModel user = (UserInfoModel)Session["__userDetails"];
                DataSet ds = objDB.GetEmployeeBasic(Convert.ToString(user.DomainID));
                if (ds != null && ds.Tables.Count > 0)
                {
                    DataTable dtUser = ds.Tables[0];
                    if (dtUser != null && dtUser.Rows.Count > 0)
                    {
                        DataRow dr = dtUser.Rows[0];
                        user.Grade = Convert.ToString(dr["EmpGrade"]);
                        user.BasicSalary = Convert.ToDecimal(dr["BasicSalary"].ToString());
                        user.location = dr["locationtype"].ToString();
                    }
                }
              
               
                // Response.Redirect("Default.aspx");
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                    EmpCode = Convert.ToString(user.EmpCode);
                    EmailId = Convert.ToString(user.EMailId);
                    EmpName = Convert.ToString(user.Name);
                    EmpGrade = Convert.ToString(user.Grade);
                    BasicSalary = Convert.ToDecimal(user.BasicSalary);
                    Emplocation = Convert.ToString(user.location);
                    EmpDOB = Convert.ToString(user.DateOfBirth);

                    if (!string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
                    {
                        if (!objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(user.EmpCode))))
                            Response.Redirect("BCGAcknowledgement.aspx");
                    }

                    if (!Page.IsPostBack)
                    {
                        GetRHComponentForGrade(EmpCode, EmpGrade, BasicSalary, Emplocation);
                    }
                    else
                    {
                        if (txtChild1Name.Value == "")
                        {
                            divChild.Visible = false;
                        }
                    }

                    ChangeText();
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }

            // Comment by manish for domain id not get from session now Domain id  get from QueryString

            //if (!string.IsNullOrEmpty(Convert.ToString(Session["domainId"])))
            //{
            //    EmpCode = Convert.ToString(Session["EmpCode"]);
            //    EmailId = Convert.ToString(Session["EmailId"]);
            //    EmpName = Convert.ToString(Session["EmpName"]);
            //    EmpGrade = Convert.ToString(Session["EmpGrade"]);
            //    BasicSalary = Convert.ToDecimal(Session["BasicSalary"]);
            //    Emplocation = Convert.ToString(Session["Emplocation"]); 
            //    EmpDOB = Convert.ToString(Session["EmpDOB"]);

            //    if (!string.IsNullOrEmpty(Convert.ToString(Session["EmpCode"])))
            //    {
            //        if (!objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(Session["EmpCode"]))))
            //            Response.Redirect("BCGAcknowledgement.aspx");
            //    }

            //    if (!Page.IsPostBack)
            //    {
            //        GetRHComponentForGrade(EmpCode, EmpGrade, BasicSalary, Emplocation);
            //    }
            //    else
            //    {
            //        if (txtChild1Name.Value == "")
            //        {
            //            divChild.Visible = false;
            //        }
            //    }

            //    ChangeText();
            //}
            //else
            //{
            //    Response.Redirect("Default.aspx");
            //}
        }

        private void ChangeText()
        {
            string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yyyy") : DateTime.Now.ToString("yyyy"));
            string CurrentFIYear = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;
            lblDeclarationYear.Text = "Employee Salary Reimbursement and Declaration:";
        }

        private void GetRHComponentForGrade(string EmpCode, string EmpGrade, Decimal BasicSalary, string Emplocation)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            ManageRH_BAL objManageRH_BAL = new ManageRH_BAL();
            EmployeeMaster objEmployeeMaster = new EmployeeMaster()
            {
                Grade = EmpGrade,
                EMPCode = EmpCode,
                BasicSalary = BasicSalary,
                DOB = EmpDOB,
                Emplocation  = Emplocation

            };
            List<EMPRHDetail> objEMPRHDetailsaved = null;
            EMPRHDetailList objEMPRHDetailList = objManageRH_BAL.GetRHComponentForGrade(objEmployeeMaster);
            lstEMPRHDetail = objEMPRHDetailList.lstEMPRHDetail;
            lstMainComponentMaster = objEMPRHDetailList.lstMainComponent;
            hdnEMPRH.Value = new JavaScriptSerializer().Serialize(lstEMPRHDetail);
            lstEMPChildDetail = objEMPRHDetailList.lstEMPChildDetail;

            // modify by Manish Date 18-03-2018 to remove the Miscellaneous Amount.

            //txtMiscAmount.InnerText = (objEMPRHDetailList.objEMPMiscAmountDetail.TotalMiscAmount == (double?)null ? string.Empty : objEMPRHDetailList.objEMPMiscAmountDetail.TotalMiscAmount.ToString());
            //txtRemMiscAmount.InnerText = (objEMPRHDetailList.objEMPMiscAmountDetail.RemainingMiscAmount == (double?)null ? string.Empty : objEMPRHDetailList.objEMPMiscAmountDetail.RemainingMiscAmount.ToString());
            //hdnOptedMiscAmount.Value = (objEMPRHDetailList.objEMPMiscAmountDetail.ToatlMiscOptedAmount == (double?)null ? string.Empty : objEMPRHDetailList.objEMPMiscAmountDetail.ToatlMiscOptedAmount.ToString());

            hdnMainComponent.Value = new JavaScriptSerializer().Serialize(lstMainComponentMaster);
            lblCarLimit.InnerText = (objEMPRHDetailList.objEMPMiscAmountDetail.CarLeaseAmount == "" ? string.Empty : "OnRoad Car Value Limit: " + objEMPRHDetailList.objEMPMiscAmountDetail.CarLeaseAmount);

            objEMPRHDetailsaved = lstEMPRHDetail.Where(x => x.IsSubmit == false).ToList();
            if (objEMPRHDetailsaved.Count < 1)
            {
                divsave.Visible = false;
               // btnSaveNew.Visible = false;
                btnSubmitNew.Visible = false;
            }
            else
            {
                divsave.Visible = true;
              //  btnSaveNew.Visible = true;
                btnSubmitNew.Visible = true;
            }
        }


        private void SaveDetail()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string OPType = "Save";
            try
            {
                var EmpRHDetailJson = "";
                var EmpChildDetailJson = "";
                var EMPCarLeaseJson = "";

                List<EMPRHDetail> objEMPRHDetail = null;
                List<EmpChildDetail> objEmpChildDetail = null;

                // Modify by Manish Date 20-03-2019 
                // EMPMiscAmountDetail objEMPMiscAmountDetail = null;
                EMPCarLeasedetail objEMPCarLeasedetail = null;
                var EMPRhDetail = hdnEMPRHDetail.Value;
                var EMPChildData = hdnChildDetail.Value;
                // var EMPMiscAmtDetail = hdnEMPMiscDetail.Value;
                var EMPCarLeaseData = hdnCarLeasedetail.Value;
                if (EMPRhDetail.Length > 0)
                {
                    objEMPRHDetail = new JavaScriptSerializer().Deserialize<List<EMPRHDetail>>(EMPRhDetail);
                    //objEMPRHDetail = objEMPRHDetail.Where(x => x.IsSubmit == false && (x.OptedAmount != 0 && Convert.ToString(x.OptedAmount) != "")).ToList();
                    objEMPRHDetail = objEMPRHDetail.Where(x => x.IsSubmit == false && (Convert.ToString(x.OptedAmount) != "")).ToList();
                    if (objEMPRHDetail != null && objEMPRHDetail.Count > 0)
                        EmpRHDetailJson = JsonConvert.SerializeObject(objEMPRHDetail);
                }

                if (EMPChildData.Length > 0)
                {
                    objEmpChildDetail = new JavaScriptSerializer().Deserialize<List<EmpChildDetail>>(EMPChildData);
                    if (objEmpChildDetail != null && objEmpChildDetail.Count > 0)
                        EmpChildDetailJson = JsonConvert.SerializeObject(objEmpChildDetail);
                }


                if (EMPCarLeaseData.Length > 0)
                {
                    objEMPCarLeasedetail = new JavaScriptSerializer().Deserialize<EMPCarLeasedetail>(EMPCarLeaseData);
                    if (objEMPCarLeasedetail != null)
                        EMPCarLeaseJson = JsonConvert.SerializeObject(objEMPCarLeasedetail);
                }
                else
                {
                    objEMPCarLeasedetail = new EMPCarLeasedetail();
                }

                //EMPRHDetailList objEMPRHDetailList = new EMPRHDetailList()
                //{
                //    lstEMPRHDetail = objEMPRHDetail,
                //    lstEMPChildDetail = objEmpChildDetail,
                //    objEMPCarLeasedetail = objEMPCarLeasedetail,
                //    // objEMPMiscAmountDetail = objEMPMiscAmountDetail
                //};

                ManageRH_BAL objManageRH_BAL = new ManageRH_BAL();
                //int res = objManageRH_BAL.InsertRHDetail(objEMPRHDetailList, Session["EMPCode"].ToString(), EmpRHDetailJson, EmpChildDetailJson, EMPCarLeaseJson);
                int res = objManageRH_BAL.InsertRHDetailNew(user.EmpCode.ToString(), EmpRHDetailJson, EmpChildDetailJson, EMPCarLeaseJson, OPType);

                if (res == 1)
                {
                    //ShowMessage("Congratulation! Your detail has been saved successfully", MessageType.Success);
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Congratulation! Your detail has been saved successfully');window.location ='default.aspx';", true);
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Congratulation! Your detail has been saved successfully');window.location.href = 'default.aspx'"), true);
                }
                else if (res == 0)
                {
                    //ShowMessage("There was no data to save", MessageType.Error);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('There was no data to save');window.location ='default.aspx';", true);
                }
                else
                {
                    //ShowMessage("A problem has occurred while saving detail", MessageType.Error);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('A problem has occurred while saving detail');window.location ='default.aspx';", true);
                }
                objManageRH_BAL = null;
                //GetRHComponentForGrade();
            }
            catch (Exception ex)
            {
                Session["Error"] = ex;
                Server.Transfer("Login.aspx");
            }


        }
        private void SubmitDetail()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string OPType = "Submit";
            var EmpRHDetailJson = "";
            var EmpChildDetailJson = "";
            var EMPCarLeaseJson = "";
            try
            {
                List<EMPRHDetail> objEMPRHDetail = null;
                List<EmpChildDetail> objEmpChildDetail = null;
                //EMPMiscAmountDetail objEMPMiscAmountDetail = null;
                EMPCarLeasedetail objEMPCarLeasedetail = null;
                var EMPRhDetail = hdnEMPRHDetail.Value;
                var EMPChildData = hdnChildDetail.Value;
                var EMPMiscAmtDetail = hdnEMPMiscDetail.Value;
                var EMPCarLeaseData = hdnCarLeasedetail.Value;
                if (EMPRhDetail.Length > 0)
                {
                    objEMPRHDetail = new JavaScriptSerializer().Deserialize<List<EMPRHDetail>>(EMPRhDetail);
                    objEMPRHDetail = objEMPRHDetail.Where(x => x.IsSubmit == false && (Convert.ToString(x.OptedAmount) != "")).ToList();
                    foreach (EMPRHDetail item in objEMPRHDetail)
                    {
                        item.IsSubmit = true;
                    }

                    if (objEMPRHDetail != null && objEMPRHDetail.Count > 0)
                        EmpRHDetailJson = JsonConvert.SerializeObject(objEMPRHDetail);
                }
                if (EMPChildData.Length > 0)
                {
                    objEmpChildDetail = new JavaScriptSerializer().Deserialize<List<EmpChildDetail>>(EMPChildData);
                    foreach (EmpChildDetail item in objEmpChildDetail)
                    {
                        item.IsSubmit = true;
                    }
                    if (objEmpChildDetail != null && objEmpChildDetail.Count > 0)
                        EmpChildDetailJson = JsonConvert.SerializeObject(objEmpChildDetail);
                }
                //if (EMPMiscAmtDetail.Length > 0)
                //{
                //    objEMPMiscAmountDetail = new JavaScriptSerializer().Deserialize<EMPMiscAmountDetail>(EMPMiscAmtDetail);
                //}
                //else
                //{
                //    objEMPMiscAmountDetail = new EMPMiscAmountDetail();
                //}
                if (EMPCarLeaseData.Length > 0)
                {
                    objEMPCarLeasedetail = new JavaScriptSerializer().Deserialize<EMPCarLeasedetail>(EMPCarLeaseData);
                    if (objEMPCarLeasedetail != null)
                        EMPCarLeaseJson = JsonConvert.SerializeObject(objEMPCarLeasedetail);
                }
                else
                {
                    objEMPCarLeasedetail = new EMPCarLeasedetail();
                }

                //EMPRHDetailList objEMPRHDetailList = new EMPRHDetailList()
                //{
                //    lstEMPRHDetail = objEMPRHDetail,
                //    lstEMPChildDetail = objEmpChildDetail,
                //    objEMPCarLeasedetail = objEMPCarLeasedetail,
                //    //objEMPMiscAmountDetail = objEMPMiscAmountDetail
                //};
                ManageRH_BAL objManageRH_BAL = new ManageRH_BAL();
                string sMessage = objManageRH_BAL.SubmitRHDetailNew(user.EmpCode, EmpRHDetailJson, EmpChildDetailJson, EMPCarLeaseJson, OPType);

                if (sMessage != null && sMessage == "success")
                {
                    //// ShowMessage("Congratulation! Your detail has been submitted successfully", MessageType.Success);
                    DataSet dtSet = objManageRH_BAL.GetEmployeeData(user.EmpCode);
                    bool isSent = false;

                  
                    if (dtSet != null && dtSet.Tables.Count > 0 && dtSet.Tables[0] != null && dtSet.Tables[0].Rows.Count > 0)
                        isSent = SendMail(dtSet);

                    if (isSent == true)
                    {
                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Congratulation! Your detail has been submitted successfully');window.location ='default.aspx';", true);
                        if(string.IsNullOrEmpty(Convert.ToString(Session["IsQueryStringUrl"])))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Congratulation! Your detail has been submitted successfully');window.location ='default.aspx';", true);
                        }
                        else
                        {
                            // edit by manish date 08-04-2020
                            user.DomainID = null;

                            user.EmpCode = null;

                            user.Name = null;
                            Session["IsQueryStringUrl"] = null;

                            Session["IsQueryStringUrl"] = false;
                            string ITDURL = System.Configuration.ConfigurationManager.AppSettings["ITDURL"].ToString() + role;
                            string message = "Congratulation! Your detail has been submitted successfully";
                            string url = ITDURL;
                            string script = "window.onload = function(){ alert('";
                            script += message;
                            script += "');";
                            script += "window.location = '";
                            script += url;
                            script += "'; }";
                            ClientScript.RegisterStartupScript(this.GetType(), "Redirect", script, true);
                        }
                       

                    }
                }
                //else
                //{
                //    //ShowMessage("There was no data to submit", MessageType.Error);
                //     ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('There was no data to submit');window.location ='default.aspx';", true);
                //}
                else
                {
                    //ShowMessage("A problem has occurred while submitting detail", MessageType.Error);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('A problem has occurred while submitting detail');window.location ='default.aspx';", true);
                }
                objManageRH_BAL = null;
                //GetRHComponentForGrade();
            }
            catch (Exception ex)
            {
                Session["Error"] = ex;
                //Server.Transfer("GenericErrorPage.aspx");
            }


        }



        protected bool SendMail(DataSet result)
        {
            bool IsSent = false;

            try
            {
                string fyrYearEnd = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));
                string fyrYearStart = Convert.ToString(Convert.ToInt16(fyrYearEnd) - 1);
                string FYRFromMonth = DateTime.Now.ToString("MMM", CultureInfo.InvariantCulture) + "-" + fyrYearStart;
                string FYRToMonth = "Mar-" + fyrYearEnd;


                string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yyyy") : DateTime.Now.ToString("yyyy"));
                string CurrentFIYear = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;


               // string Body = "<html><body> Dear " + result.Tables[0].Rows[0]["EmpName"].ToString() + ",<br><br>Below are your Salary Reimbursement Details which you have declared for FY : " + CurrentFIYear + " <br /><br />";
                string Body = "<html><body> Dear " + EmpName + ",<br><br>Below are your Salary Reimbursement Details which you have declared for FY : " + CurrentFIYear + " <br />Kindly note that the declarations once submitted will not be amended till March " + fyrYear + "<br /><br />";
                Body += "<table style='border: 1px solid;'>";
                Body += "<tr><td align='center' style='border: 1px solid;'>Reimbursement</td><td style='border: 1px solid;'>Tax Exempt Amount</td></tr>";
                foreach (DataRow row in result.Tables[0].Rows)
                {
                    Body += "<tr><td align='left' style='border: 1px solid;'>" + row["RHDesc"].ToString() + "</td><td align='center' style='border: 1px solid;'>" + row["OptedAmount"].ToString() + "</td></tr>";
                }
                Body += "</table></body></html>";

                //Body += "<br><br><b>I hereby affirm, acknowledge and accept that I shall not hold company responsible for any kind of alternative reimbursement whether in cash or kind and take the complete ownership/ responsible for my authorization.</b>";
                Body += "<br><br>Thanks & Regards,<br> HR SSC<br><br><b>Note:</b> This is a system-generated e-mail. Please DO NOT reply to it.";
                // string ToMail = result.Tables[0].Rows[0]["EmailID"].ToString();
                string ToMail = EmailId;
                //string sSubject = "Salary Re-imbursement Details";


                string sSubject = "Salary Reimbursement Declaration For FY : " + CurrentFIYear;

                string[] ToMailArray = { ToMail };
                string[] CCMailArray = { };
                string[] BCCMailArray = { };
                CommonCls.ClsMail ObjMail = new CommonCls.ClsMail();
                IsSent = ObjMail.SendSalaryReImbursementMail(ToMailArray, CCMailArray, BCCMailArray, sSubject, Body.ToString());
                Body = null;
                ObjMail = null;

            }
            catch (Exception exp)
            {
                IsSent = false;
            }

            return IsSent;
        }

        //protected void btnSubmit_Click(object sender, EventArgs e)
        //{
        //    SubmitDetail();
        //}

        protected void btnSubmitNew_Click(object sender, EventArgs e)
        {
            SubmitDetail();
        }

        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    SaveDetail();
        //}


        protected void btnSaveNew_Click(object sender, EventArgs e)
        {
            SaveDetail();
        }

        protected void ShowMessage(string Message, MessageType type)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), System.Guid.NewGuid().ToString(), "ShowMessage('" + Message + "','" + type + "');window.location='default.aspx';", true);
        }


    }
}