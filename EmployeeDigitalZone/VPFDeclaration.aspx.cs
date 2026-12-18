using System;
using System.Data;
using BAL;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EmployeeDigitalZone.Models;
using Entity;
using System.Security.Principal;

namespace EmployeeDigitalZone
{
    
    public partial class VPFDeclaration : System.Web.UI.Page
    {

        string EmpCode = string.Empty;
        string EmailId = string.Empty;
        string EmpName = string.Empty;
        string EmpGrade = string.Empty;

        BCGBAL objBCGBAL = new BCGBAL();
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
                Response.Redirect("VPFClose.aspx");
            }

            UserInfoModel user = (UserInfoModel)Session["__userDetails"];

            if(user== null)
            {   
                string DomainID = getUser();
                //ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('"+DomainID+"');window.location.href = 'VPFDeclaration.aspx'"), true);
                if (!string.IsNullOrEmpty(DomainID))
                {
                    user = getUserInfoFromDB(DomainID);
                }
                else
                {
                    Response.Redirect("Login.aspx", false);
                }
            }

            if (user!=null && !string.IsNullOrEmpty(user.DomainID))
            {
                EmpCode = Convert.ToString(user.EmpCode);
                EmailId = Convert.ToString(user.EMailId);
                EmpName = Convert.ToString(user.Name);
                EmpGrade = Convert.ToString(user.Grade);

                Session["EmployeeGradeSession"] = EmpGrade;

                if (!string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
                {
                    if (!objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(user.EmpCode))))
                        Response.Redirect("BCGAcknowledgement.aspx");
                }

                if (!Page.IsPostBack)
                {
                    ChangeLabelText();
                    BindVPFDeclaration();
                    BindSuperannuationDeclaration();
                }

                if  ( (EmpGrade == "M7") || (EmpGrade == "S0") ||
                    (EmpGrade == "S1") || (EmpGrade == "S2") ||
                    (EmpGrade == "S3") || (EmpGrade == "S4") || (EmpGrade == "D0")) // Greater Than m7

                {
                    if (txtCurrentYearVPF.Text == "" || txtCurrentYearVPF.Text == null || txtCurrentYearVPF.Text == "0" ||
                    txtCurrentYearSuperannuation.Text == "" || txtCurrentYearSuperannuation.Text == null || txtCurrentYearSuperannuation.Text == "0")
                    {
                        
                        txtCurrentYearSuperannuation.Text = txtCurrentYearSuperannuation.Text;
                        txtCurrentYearSuperannuation.Enabled = true;
                        txtCurrentYearVPF.Text = txtCurrentYearVPF.Text;
                        txtCurrentYearVPF.Enabled = true;
                        //lnkSubmit.Visible = false;

                    }

                   else if (txtCurrentYearSuperannuation.Text == "" || txtCurrentYearSuperannuation.Text == null || txtCurrentYearVPF.Text == "" || txtCurrentYearVPF.Text == null)
                    {
                        txtCurrentYearSuperannuation.Text = txtCurrentYearSuperannuation.Text;
                        txtCurrentYearSuperannuation.Enabled = true;
                        lnkSubmit.Visible = true;
                    }
                    else
                    {
                        //lnkSubmit.Visible = false;
                        //chkId.Visible = false;

                        txtCurrentYearVPF.Enabled = false;
                        txtCurrentYearSuperannuation.Enabled = false;
                    }
                }
                else
                {
                    if (txtCurrentYearVPF.Text == "" || txtCurrentYearVPF.Text == null || txtCurrentYearVPF.Text=="0")
                    {
                        txtCurrentYearVPF.Text = txtCurrentYearVPF.Text;
                        txtCurrentYearVPF.Enabled = true;
                        chkId.Visible = false;
                        txtCurrentYearSuperannuation.Text = txtCurrentYearSuperannuation.Text;
                        txtCurrentYearSuperannuation.Enabled = false;
                        lnkSubmit.Visible = true;
                    }
                    else
                    {
                        lnkSubmit.Visible = false;
                        chkId.Visible = false;
                        txtCurrentYearSuperannuation.Enabled = false;
                    }
                }

               

                }

            else
            {
                //Response.Redirect("Default.aspx");
                Response.Redirect("Login.aspx", false);
            }

            //chkId.Enabled = false;
            //if (txtCurrentYearSuperannuation !=null)
            //{
            //    chkId.Enabled = true;
            //}
            //else
            //{
            //    chkId.Enabled = false;
            //}

        }
        string getUser()
        {
            string DomainID = string.Empty;
            //string userName = WindowsIdentity.GetCurrent().Name;
            var user = HttpContext.Current.User.Identity as WindowsIdentity;
            if (user != null && user.Name != "")
            {
                var arr = user.Name.Split('\\');
                if (arr.Length > 0)
                {
                    DomainID = arr[1];
                }
                else
                {
                    DomainID = arr[0];
                }
            }
            return DomainID;
        }

        protected void CheckBoxchange(object sender, EventArgs e)
        {
            try
            {
                if(txtCurrentYearSuperannuation.Text != null && txtCurrentYearSuperannuation.Text!=""  && txtCurrentYearSuperannuation.Text == "0" && chkId.Checked==true)
                {
                    chkId.Enabled = true;
                    lnkSubmit.Visible = true;

                }
                else
                {
                    chkId.Enabled = false;
                    lnkSubmit.Visible = false;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public void BindVPFDeclaration()
        {
            VPFDeclarationBAL objBAL = new VPFDeclarationBAL();
            DataTable dt = objBAL.GetVPFDeclaration(EmpCode);
            if (dt != null && dt.Rows.Count > 0)
            {

                DataRow dr = dt.Rows[0];
                int previousYearVPF;
                int currentYearVPF;

                previousYearVPF = int.Parse(dr["PreviousYearVPF"].ToString());
                if (dr["CurrentYearVPF"].ToString() != "" && dr["CurrentYearVPF"].ToString() != null)
                {
                    currentYearVPF = int.Parse(dr["CurrentYearVPF"].ToString());

                    txtPreviousYearVPF.Text = previousYearVPF.ToString();

                    if (currentYearVPF >= 0)
                    {
                        txtCurrentYearVPF.Text = currentYearVPF.ToString();
                        txtCurrentYearVPF.Enabled = false;
                        lnkSubmit.Visible = false;
                    }
                    else
                    {
                        txtCurrentYearVPF.Text = currentYearVPF.ToString();
                        txtCurrentYearVPF.Enabled = true;
                        lnkSubmit.Visible = true;
                    }
                }
                else {
                    txtPreviousYearVPF.Text = previousYearVPF.ToString();
                    txtCurrentYearVPF.Text = "";
                    txtCurrentYearVPF.Enabled = true;
                    lnkSubmit.Visible = true;
                }
            }
        }
        //Label text should be changed as per FI Year
        public void ChangeLabelText()
        {
            string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yyyy") : DateTime.Now.ToString("yyyy"));
            string CurrentFIYear = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;

            lblCurrentYearVPF.Text = "Voluntary Rate Of Contribution In Percentage For FY: " + CurrentFIYear;

            lblCurrentYearSuperannuation.Text = "Superannuation Rate Of Contribution In Percentage For FY: " + CurrentFIYear;

            string prefyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.ToString("yyyy") : DateTime.Now.AddYears(-1).ToString("yyyy"));
            string PreviousFIYear = Convert.ToString(Convert.ToInt16(prefyrYear) - 1) + "-" + prefyrYear;

            lblPreviousYearVPF.Text = "Voluntary Rate Of Contribution In Percentage For FY: " + PreviousFIYear;

            lblPreviousYearSuperannuation.Text = "Superannuation Rate Of Contribution In Percentage For FY: " + PreviousFIYear;
        }
        
        protected void lnkSubmit_Click(object sender, EventArgs e)
        {
            Boolean status = false;
            string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yyyy") : DateTime.Now.ToString("yyyy"));
            string FIYEAR = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;
            int VPFPercent = 0;
            VPFPercent = int.Parse(txtCurrentYearVPF.Text);
            int SupPercent = 0;
            SupPercent = txtCurrentYearSuperannuation.Text==""?0:int.Parse(txtCurrentYearSuperannuation.Text);
            try
            {
                if (VPFPercent > 89 || VPFPercent < 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Voluntary Rate of Contribution should be between 0 and 88.');window.location.href = 'VPFDeclaration.aspx'"), true);
                }
                else
                {
                    VPFDeclarationBAL objBAL = new VPFDeclarationBAL();
                    status = objBAL.InsertVPFDeclaration(EmpCode, VPFPercent, EmailId, EmpName);
                }
                if (SupPercent >15 || SupPercent< 0)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Superannuation Rate of Contribution should be between 0 and 15.');window.location.href = 'VPFDeclaration.aspx'"), true);
                }
                else
                {
                    VPFDeclarationBAL objBAL = new VPFDeclarationBAL();
                    status = objBAL.InsertSuperannuationDeclaration(EmpCode, SupPercent, EmailId, EmpName);
                }

                //if (txtCurrentYearSuperannuation.Text!="" && txtCurrentYearSuperannuation.Text!=null)
                //{
                //    VPFDeclarationBAL objBAL = new VPFDeclarationBAL();
                //    status = objBAL.InsertSuperannuationDeclaration(EmpCode, SupPercent, EmailId, EmpName);
                //}

                if (status) { 
                SendMail(EmailId, EmpName, VPFPercent, SupPercent, FIYEAR);
                ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Congratulation! Your VPF and Superannuation Declaration request submitted successfully, will be processed shortly.');window.location.href = 'VPFDeclaration.aspx'"), true);
            }
                else
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('A problem has occurred while submitting VPF and Superannuation Declaration request, kindly try after some time.');window.location ='VPFDeclaration.aspx';", true);

            }
            catch (Exception ex)
            {

            }
            
        }


        public void BindSuperannuationDeclaration()
        {
            VPFDeclarationBAL objBAL = new VPFDeclarationBAL();
            DataTable dt = objBAL.GetSuperannuationDeclaration(EmpCode);
            if (dt != null && dt.Rows.Count > 0)
            {

                DataRow dr = dt.Rows[0];
                int previousYearSuperannuation;
                int currentYearSuperannuation;

                previousYearSuperannuation = int.Parse(dr["PreviousYearVPF"].ToString());

                if (dr["CurrentYearVPF"].ToString() != "" && dr["CurrentYearVPF"].ToString() != null)
                {
                    currentYearSuperannuation = int.Parse(dr["CurrentYearVPF"].ToString());

                    txtPreviousYearSuperannuation.Text = previousYearSuperannuation.ToString();

                    if (currentYearSuperannuation >= 0)
                    {
                        txtCurrentYearSuperannuation.Text = currentYearSuperannuation.ToString();
                        txtCurrentYearSuperannuation.Enabled = false;
                        lnkSubmit.Visible = false;
                        chkId.Enabled = false;
                    }
                    else
                    {
                        txtCurrentYearSuperannuation.Text = currentYearSuperannuation.ToString();
                        txtCurrentYearSuperannuation.Enabled = true;
                        lnkSubmit.Visible = true;
                    }

                    ////*******************Rohan edit******************************//
                    //  if(currentYearSuperannuation >= 15)
                    //  {
                    //       txtCurrentYearSuperannuation.Text = currentYearSuperannuation.ToString();
                    //       txtCurrentYearSuperannuation.Enabled = true;
                    //       lnkSubmit.Visible = true;
                        
                    //  }//********************//
                }
               
                else
                {
                    txtPreviousYearSuperannuation.Text = previousYearSuperannuation.ToString();
                    txtPreviousYearSuperannuation.Text = "";
                    txtCurrentYearSuperannuation.Enabled = true;
                    lnkSubmit.Visible = true;
                }
            }
        }

        protected void SendMail(string toMail, string empName, int empVPFPercent, int SupPercent, string fyYear)
        {

            UserInfoModel user1 = (UserInfoModel)Session["__userDetails"];
            EmpGrade = Convert.ToString(user1.Grade);
            string Body = string.Empty;
            string Subject = string.Empty;

            if ((EmpGrade == "M7") || (EmpGrade == "S0") ||
                    (EmpGrade == "S1") || (EmpGrade == "S2") ||
                    (EmpGrade == "S3") || (EmpGrade == "S4") || (EmpGrade == "D0")) // Greater Than m7

            {
                Subject = string.Format("{0}{1}", "Voluntary and Superannuation  Fund  Declaration For FY : ", fyYear);
                string nextYear = (fyYear.Split('-'))[1];
                Body = "Dear " + empName + " ,<br><br>Voluntary Provident Fund Declared For FY : " + fyYear + " is " + empVPFPercent + " %.<br /><br />";
                //string Body = "Dear " + empName + " ,<br><br>Yours Superannuation Fund Declared For FY : " + fyYear + " is " + SupPercent + " .<br /><br />";
                Body += " Yours Superannuation Fund Declared For FY: " + fyYear + " is " + SupPercent + " %.<br/><br/> ";
                Body += "Please note that you cannot change or modify this % of contribution till 31st March " + nextYear + ".<br/>";
                Body += "<br/><br/>Thanks & Regards,<br/>HR SSC.<br/><br/> <b>Note:</b> This is a system-generated e-mail. Please DO NOT reply to it.<br/><br/>";
                Body = "<p style='font-family: Calibri;font - weight: 300;font - size: 10px;color:black '> " + Body + "<p/>";
            }
            else
            {
                Subject = string.Format("{0}{1}", "Voluntary  Fund  Declaration For FY : ", fyYear);
                string nextYear = (fyYear.Split('-'))[1];
                Body = "Dear " + empName + " ,<br><br>Voluntary Provident Fund Declared For FY : " + fyYear + " is " + empVPFPercent + " %.<br /><br />";
                // string Body = "Dear " + empName + " ,<br><br>Yours Superannuation Fund Declared For FY : " + fyYear + " is " + SupPercent + " .<br /><br />";
                // Body += " Yours Superannuation Fund Declared For FY: " + fyYear + " is " + SupPercent + ".<br/><br/> ";
                Body += "Please note that you cannot change or modify this amount of contribution till 31st March " + nextYear + ".<br/>";
                Body += "<br/><br/>Thanks & Regards,<br/>HR SSC.<br/><br/> <b>Note:</b> This is a system-generated e-mail. Please DO NOT reply to it.<br/><br/>";
                Body = "<p style='font-family: Calibri;font - weight: 300;font - size: 10px;color:black '> " + Body + "<p/>";
            }

            //    string nextYear = (fyYear.Split('-'))[1];
            ////string Body = "Dear " + empName + " ,<br><br>Voluntary Provident Fund Declared For FY : " + fyYear + " is " + empVPFPercent + " %.<br /><br />";
            //string Body = "Dear " + empName + " ,<br><br>Yours Superannuation Fund Declared For FY : " + fyYear + " is " + SupPercent + " .<br /><br />";
            ////Body += "Superannuation Fund Declared For FY: " + fyYear + " is " + SupPercent + " %.<br/><br/> ";
            //Body += "Please note that you cannot change or modify this amount of contribution till 31st March " + nextYear + ".<br/>";
            //Body += "<br/><br/>Thanks & Regards,<br/>HR SSC.<br/><br/> <b>Note:</b> This is a system-generated e-mail. Please DO NOT reply to it.<br/><br/>";
            //Body = "<p style='font-family: Calibri;font - weight: 300;font - size: 10px;color:black '> " + Body + "<p/>";


            Mail objMail = new Mail()
            {
                Subject = Subject,
                To = toMail,
              // To = "mohini.mindnerves@suzlon.com",
                Body = Body
            };

            Utility.SendEmail(objMail);
        }


        UserInfoModel getUserInfoFromDB(string DomainID)
        {
            DBMethods objDB = new DBMethods();
            UserInfoModel user = new UserInfoModel();
            if (!string.IsNullOrEmpty(DomainID))
            {
                DataSet ds = objDB.GetEmployeeBasic(Convert.ToString(DomainID));
                if (ds != null && ds.Tables.Count > 0)
                {
                    DataTable dtUser = ds.Tables[0];
                    if (dtUser != null && dtUser.Rows.Count > 0)
                    {
                        DataRow dr = dtUser.Rows[0];
                        user.DomainID = DomainID;
                        user.EmpCode = dr["EmpCode"].ToString();
                        user.Name = dr["EmpName"].ToString();
                        user.EMailId = dr["EmailId"].ToString();
                        user.Grade = dr["EmpGrade"].ToString();
                    }
                }
            }
            return user;
        }

    }
}