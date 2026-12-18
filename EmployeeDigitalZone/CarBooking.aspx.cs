using BAL;
using EmployeeDigitalZone.CommonCls;
using EmployeeDigitalZone.Models;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace EmployeeDigitalZone
{
    public partial class CarBooking : System.Web.UI.Page
    {


        //CarBooking_DAL ObjCBBAL = null;
        CarBooking_BAL ObjCBBAL = null;
        BAL_SSD ObjBAL = null;


        BCGBAL objBCGBAL = new BCGBAL();


        protected void Page_Load(object sender, EventArgs e)
        {

            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            ClsUser SessionUserCls = new ClsUser();
            SessionUserCls.LoginMode = "AffectedUser";
            Session["User"] = SessionUserCls;
            try
            {

                {
                    if (!string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                    {
                        if (!string.IsNullOrEmpty(user.EmpCode))
                        {
                            if (!objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(user.EmpCode.ToString()))))
                                Response.Redirect("BCGAcknowledgement.aspx");

                        }

                        if (!Page.IsPostBack)
                        {


                            ObjCBBAL = new CarBooking_BAL();
                            ObjBAL = new BAL_SSD(); ;

                            string LoginMode = string.Empty;

                            if (user.DomainID != null)
                            {

                                // ObjCBBAL = new CarBooking_BAL();
                                //  txtTravellerName.Text = Convert.ToString(Session["EmpName"]) + " (" + Convert.ToString(Session["domainId"]) + ")";

                                txtTravellerName.Text = Convert.ToString(user.Name);
                                txtEmployeeCode.Text = Convert.ToString(user.EmpCode);

                                string EmpCode = txtEmployeeCode.Text;

                                DataTable dtEmpData = ObjBAL.GetEmployeeBasic(EmpCode, "EmpCode");
                                if (dtEmpData != null && dtEmpData.Rows.Count > 0)
                                {
                                    txtMobNo.Text = dtEmpData.Rows[0]["MobileNo"].ToString();
                                }

                               user.Mobile = txtMobNo.Text;

                                //CBGetAdminDetails objAdmin = new CBGetAdminDetails();

                                //txtAdminNo.Text = objAdmin.ContactNo;

                                ObjCBBAL = new CarBooking_BAL();
                                DataTable dtContact = ObjCBBAL.GetCBAdminUser("", "1");
                                txtAdminNo.Text = dtContact.Rows[0]["ContactNo"].ToString();

                            }

                            if (!string.IsNullOrEmpty(LoginMode))
                            {

                                if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
                                {
                                    txtTravellerName.Text = Convert.ToString(user.Name) + " (" + Convert.ToString(user.DomainID) + ")";


                                }
                                else if (LoginMode.ToUpper() == "AssigneeUser".ToUpper())
                                {
                                    libtnSubmit.Visible = true;
                                }


                                string RequestID = Convert.ToString(Request.QueryString["RequestID"]);

                            }

                            ObjCBBAL = new CarBooking_BAL();

                            DataTable dtCity = ObjCBBAL.GetCBCityMst();
                            if (dtCity != null && dtCity.Rows.Count > 0)
                            {
                                ddlCity.Items.Clear();
                                ddlCity.Items.Add(new ListItem("--Select--", "0"));

                                ddlCity.DataTextField = "City";
                                ddlCity.DataValueField = "CityId";
                                ddlCity.DataSource = dtCity;
                                ddlCity.DataBind();

                            }

                            if (Request.QueryString["RequestID"] != null)
                            {


                                string Id = Convert.ToString(Request.QueryString["RequestID"]);
                                Id = CommonCls.Function.Decrypt(Id);

                                string TravelFromDate = string.Empty;
                                string TravelToDate = string.Empty;
                                string StatusId = string.Empty;
                                divRequestType.Visible = false;
                                chkFlight.Visible = true;
                                divFlight.Visible = true;
                                CarBooking_BAL ObjCBBAL = null;
                                ObjCBBAL = new CarBooking_BAL();
                                DataTable dtBooking = ObjCBBAL.GetCBReport(Id, TravelFromDate, TravelToDate, StatusId);
                                txtTravellerName.Text = Convert.ToString(dtBooking.Rows[0]["TravellerName"]);
                                txtEmployeeCode.Text = Convert.ToString(dtBooking.Rows[0]["TravellerEmpCode"]);
                                txtMobNo.Text = Convert.ToString(dtBooking.Rows[0]["MobileNo"]);
                                txtPurpose.Text = Convert.ToString(dtBooking.Rows[0]["Purpose"]);
                                
                                ddlCity.SelectedValue = Convert.ToString(dtBooking.Rows[0]["CityId"]);

                                txtTotalPerson.Text = Convert.ToString(dtBooking.Rows[0]["TotalPersons"]);
                                txtFromDate.Text = Convert.ToString(dtBooking.Rows[0]["TravelFromDate"]);
                                txtToDate.Text = Convert.ToString(dtBooking.Rows[0]["TravelToDate"]);
                                txtRepPlace.Text = Convert.ToString(dtBooking.Rows[0]["ReportingPlace"]);
                                txtToPlace.Text = Convert.ToString(dtBooking.Rows[0]["ToPlace"]);
                                txtRepTime.Text = Convert.ToString(dtBooking.Rows[0]["ReportingTime"]);
                                txtAdminNo.Text = Convert.ToString(dtBooking.Rows[0]["AdminContactNo"]);

                                string flight = Convert.ToString(dtBooking.Rows[0]["FlightNo"]);

                                if (flight == "")
                                {
                                    chkFlight.Visible = false;
                                    
                                    divFlight.Visible = false;
                                }

                                else
                                {
                                    divFlight.Visible = true;
                                    chkFlight.Checked = true;
                                    // chkFlight.Checked = true;

                                    txtFlightNo1.Text = Convert.ToString(dtBooking.Rows[0]["FlightNo"]);
                                    txtFromToLoc1.Text = Convert.ToString(dtBooking.Rows[0]["FromToLoc"]);
                                    txtAirline1.Text = Convert.ToString(dtBooking.Rows[0]["AirlineName"]);
                                    txtTime1.Text = Convert.ToString(dtBooking.Rows[0]["ArrDepTime"]);
                                }


                                txtRemarks.Text = Convert.ToString(dtBooking.Rows[0]["Remarks"]);
                                libtnSubmit.Visible = false;
                                string DomainId = Session["domainId"].ToString();
                                string CityId = string.Empty;
                                string RequestStatus = Convert.ToString(dtBooking.Rows[0]["Status"]).Trim();
                                DataTable dt = ObjCBBAL.GetCBAdminUser(DomainId, CityId);
                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    if (RequestStatus == "Pending")
                                    {
                                        rblTravellerType.Visible = false;
                                        lnkApprove.Visible = true;
                                        lnkReject.Visible = true;
                                        txtComments.Visible = true;
                                    }
                                }
                                else
                                {
                                    if (RequestStatus == "Pending")
                                    {
                                        lnkCancel.Visible = true;
                                        txtComments.Visible = true;
                                    }
                                }

                                Session["RowId"] = null;
                                //  ClearControls();
                            }


                        }



                    }
                    else
                    {
                        Session["RowId"] = null;
                        Response.Redirect("Login.aspx");
                    }
                }


            }

            catch (Exception ex)
            {
                throw ex;
            }
        }





        protected void rblTravellerType_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (rblTravellerType.SelectedValue == "Self")
            {
                txtTravellerName.Enabled = false;
                txtEmployeeCode.Enabled = false;
                txtTravellerName.Text = Convert.ToString(Session["EmpName"]);
                txtEmployeeCode.Text = Convert.ToString(Session["EmpCode"]);
                txtMobNo.Text = Convert.ToString(Session["MobileNo"]);
            }

            else
            {
                txtTravellerName.Enabled = true;
                txtEmployeeCode.Enabled = true;
                ClearControls();
            }
        }


        private int SaveRequestDetails(CBTravelInfoInsert objRequest)
        {

            ObjBAL = new BAL_SSD();
            string EmpCode = txtEmployeeCode.Text;
            objRequest.DomainId = Convert.ToString(Session["domainId"]);
            DataTable dtEmpData = ObjBAL.GetEmployeeBasic(EmpCode, "EmpCode");
            if (dtEmpData != null && dtEmpData.Rows.Count > 0)
            {
                objRequest.Name = dtEmpData.Rows[0]["EmpName"].ToString();
                objRequest.EmpCode = txtEmployeeCode.Text.Trim();

                objRequest.EmailId = dtEmpData.Rows[0]["EmailId"].ToString();
                objRequest.TravellerName = txtTravellerName.Text.Trim();
                objRequest.TravellerEmpCode = txtEmployeeCode.Text.Trim();
                objRequest.TravellerEmail = dtEmpData.Rows[0]["EmailId"].ToString();
                objRequest.MobileNo = dtEmpData.Rows[0]["MobileNo"].ToString();
                objRequest.TravellerGrade = dtEmpData.Rows[0]["EmpGrade"].ToString();
                objRequest.TravellerDept = dtEmpData.Rows[0]["DeptName"].ToString();
                objRequest.TravellerCompany = dtEmpData.Rows[0]["CompanyName"].ToString();
                objRequest.TravellerDesignation = dtEmpData.Rows[0]["Designation"].ToString();
               // by Manish 
                objRequest.HODEmpCode = dtEmpData.Rows[0]["ReportingManager"].ToString();
                objRequest.Location = dtEmpData.Rows[0]["EmpLocation"].ToString();
                objRequest.CostCenter = dtEmpData.Rows[0]["CostCenterCode"].ToString();
                objRequest.MobileNo = txtMobNo.Text.Trim();
                objRequest.LandLineNo = Convert.ToString(Session["EmpExtension"]);
                objRequest.Purpose = txtPurpose.Text.Trim();
                objRequest.TotalPersons = txtTotalPerson.Text.Trim();
                objRequest.TravelFromDate = txtFromDate.Text.Trim();
                objRequest.TravelToDate = txtToDate.Text.Trim();
                objRequest.BookingLocation = Convert.ToString(ddlCity.Items.FindByValue(ddlCity.Text).Text); ;

                objRequest.ToPlace = txtToPlace.Text.Trim();
                objRequest.ReportingPlace = txtRepPlace.Text.Trim();
                objRequest.ReportingTime = txtRepTime.Text;
                objRequest.AdminContactNo = txtAdminNo.Text;
                objRequest.FlightNo = txtFlightNo1.Text.Trim();
                objRequest.AirlineName = txtAirline1.Text.Trim();
                objRequest.FromToLoc = txtFromToLoc1.Text.Trim();
                objRequest.ArrDepTime = txtTime1.Text.Trim();

                objRequest.Remarks = txtRemarks.Text.Trim();
            }
            ObjCBBAL = new CarBooking_BAL();
            int iResult = 0;
            iResult = ObjCBBAL.SubmitCBTravelInfo(objRequest);
            return iResult;
        }


        protected void lnkSubmit_Click(object sender, EventArgs e)
        {

            ClsUser SessionUserCls = (ClsUser)(Session["User"]);
            string LoginMode = SessionUserCls.LoginMode;


            ObjCBBAL = new CarBooking_BAL();
            ObjBAL = new BAL_SSD();
            string sSubject = string.Empty;

            if (ValidateMe() && !string.IsNullOrEmpty(LoginMode))

            {
                try
                {

                    if (Session["domainId"] != null && Convert.ToString(Session["domainId"]) != "")
                    {
                        var iResult = 0;
                        CBTravelInfoInsert objRequest = new CBTravelInfoInsert();

                     //   CBGetAdminDetails objAdmin = new CBGetAdminDetails();

                        if (!string.IsNullOrEmpty(LoginMode))
                        {


                            if (LoginMode.ToUpper() == "AFFECTEDUSER")
                            {
                                iResult = SaveRequestDetails(objRequest);
                                sSubject = "New Request " + Convert.ToString(iResult) + " submitted";
                                ShowScriptMessage(sSubject);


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



                            string body = string.Empty;


                          //  body = body + GetMailHeader(objRequest, objAdmin, chkFlight.Checked);

                            body = body + GetMailHeader(objRequest, chkFlight.Checked);

                            ObjCBBAL = new CarBooking_BAL();
                            string CityId = ddlCity.SelectedValue;
                            string ToMail = string.Empty;
                            string CcMail = string.Empty;

                         

                            string City = ddlCity.SelectedValue;
                            // change by manish date 02-05-2019
                           // DataTable dtAdmin = ObjCBBAL.GetCBAdminUser("", City);


                            // objAdmin.DomainId = dtAdmin.Rows[0]["DomainId"].ToString();

                          
                         //   string AdminDomainId = dtAdmin.Rows[0]["DomainId"].ToString();

                            string Email1 = string.Empty;

                            string ToEmailData = GetAdminDetails();
                            if (!string.IsNullOrEmpty(ToEmailData))
                            {
                                string[] ToMailArray = ToEmailData.Split(',');


                                //  CcMail = "supriya.tirumala@suzlon.com";
                               // CcMail = "manish.mindnerves@suzlon.com";

                                //  CcMail = objRequest.EmailId;

                                string[] CCMailArray = { CcMail };




                                ClsMail ObjMail = new CommonCls.ClsMail();
                                sSubject = "Car Booking - Request";


                                CommonCls.CBMail ObjSubmitMail = new CommonCls.CBMail();
                                bool IsSent = ObjSubmitMail.SendSubmitMail(ToMailArray, CCMailArray, sSubject, body.ToString());


                                if (IsSent == true)
                                {
                                    string sMessge = "Request Submitted Successfully!";
                                    ShowScriptMessage(sMessge);
                                }
                                body = null;
                            }


                        }

                        else
                        {

                            // ClearControls();
                        }


                        ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Your request for Form-16 has been registered <br/>You will be getting an email from Payroll F&A SSC with in 48 Hrs.');window.location.href = 'Form16Request.aspx'"), true);



                        if (!string.IsNullOrEmpty(LoginMode))
                        {
                            if (LoginMode.ToUpper() == "AffectedUser".ToUpper())
                                Response.Redirect("Dashboard.aspx", false);
                            else if (LoginMode.ToUpper() == "AssigneeUser".ToUpper() || LoginMode.ToUpper() == "AdminUser".ToUpper())
                                Response.Redirect("Assignee.aspx", false);
                            else
                                Response.Redirect("default.aspx", false);
                        }
                        else
                        {
                            Response.Redirect("default.aspx", false);
                        }


                    }


                    else
                    {
                        Response.Redirect("Dashboard.aspx");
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
        }

        private string GetAdminDetails()
        {
            DataTable dtCity = ObjCBBAL.GetCBCityMst();
            //   string City = dtCity.Rows[0]["CityId"].ToString();
            string City = ddlCity.SelectedValue;
            DataTable dtAdmin = ObjCBBAL.GetCBAdminUser("", City);
            //objAdmin.DomainId = dtAdmin.Rows[0]["DomainId"].ToString();
            string Email1 = string.Empty;
            foreach (DataRow row in dtAdmin.Rows)
            {
                if (string.IsNullOrEmpty(Email1))
                {
                    Email1 = Convert.ToString(row["Email"]);
                }
                else
                {
                    Email1 += "," + Convert.ToString(row["Email"]);
                }
                //string Email1 = dtAdmin.Rows[0]["Email"].ToString();
            }


            return Email1;
        }

        //     private string GetMailHeader(CBTravelInfoInsert objRequest, CBGetAdminDetails objAdmin, bool chkFlight)

        private string GetMailHeader(CBTravelInfoInsert objRequest, bool chkFlight)

        {
            var body = string.Empty;


            body += "<html><body><br style = 'WHITE-SPACE: normal; WORD-SPACING: 0px; TEXT-TRANSFORM: none; FONT: medium Times New Roman; WIDOWS: 1;";
            body += "LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'>";
            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Dear Admin" +
                 ",</span><br/><br/> ";
            //sMailBody.Append("<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Thank you for using Suzlon HelpDesk.</span><br/><br/>");
            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Below are the Car Booking Request Details:  </span><br/><br/>";
            body += "<table style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' borderColor='black' border='1'>";
            // body += "<tbody>" + HtmlBody + "</tbody>";
            body += "<tr align='center' style='background-color: darkcyan;'> <td style = 'FONT-SIZE: 20px' colspan = '2'>";
            body += "<p style='color:white;'> Traveller Details </p> </ td ></ tr >";
            body += "<tr> <td>Employee Name</td> <td>" + Convert.ToString(objRequest.TravellerName) + "</td></tr> ";
            body += "<tr> <td>Employee Code</td> <td>" + Convert.ToString(objRequest.TravellerEmpCode) + "</td></tr> ";
            body += "<tr> <td>Email ID</td> <td>" + objRequest.TravellerEmail + "</td></tr> ";
            body += "<tr> <td>Designation</td> <td>" + objRequest.TravellerDesignation + "</td></tr> ";
            //BodyHtml.Append("<tr> <td>Company</td> <td>" + ddlPriority.SelectedItem.Text.Trim() + "</td></tr>");
            body += "<tr> <td>Company</td> <td>" + objRequest.TravellerCompany + "</td></tr> ";
            body += "<tr> <td>Department</td> <td>" + objRequest.TravellerDept + "</td></tr> ";
            body += "<tr> <td>Grade</td> <td>" + objRequest.TravellerGrade + "</td></tr> ";
            body += "<tr> <td>Cost Center No.</td> <td>" + objRequest.CostCenter + "</td></tr> ";
            body += "<tr> <td>Mobile No.</td> <td>" + objRequest.MobileNo + "</td></tr> ";
            body += "<tr> <td>Location</td> <td>" + objRequest.Location + "</td></tr> ";
            //BodyHtml.Append("<tr> <td>Resolution Time</td> <td>Resolution Time</td></tr> ");
            body += "<tr> <td style='FONT-SIZE: 20px; background-color: darkcyan;' colspan='2' align='center'> ";
            body += "<p style='color:white;'>Travel Details</p></td></tr>";
            body += "<tr> <td>From Date</td> <td>" + objRequest.TravelFromDate + "</td></tr> ";
            body += "<tr> <td>To Date</td> <td>" + objRequest.TravelToDate + "</td></tr> ";
            body += "<tr> <td>Booking Location</td> <td>" + objRequest.BookingLocation + "</td></tr> ";
            body += "<tr> <td>Reporting Place</td> <td>" + objRequest.ReportingPlace + "</td></tr> ";
            body += "<tr> <td>Reporting Time</td> <td>" + objRequest.ReportingTime + "</td></tr> ";
            body += "<tr> <td>Destination</td> <td>" + objRequest.ToPlace + "</td></tr> ";
            body += "<tr> <td>Total Persons</td> <td>" + objRequest.TotalPersons + "</td></tr> ";
            //body += "<tr> <td>Total Persons</td> <td>" + objRequest.AdminContactNo + "</td></tr> ";
            body += "<tr> <td>Admin Contact No.</td> <td>" + objRequest.AdminContactNo + "</td></tr> ";
            body += "<tr> <td>Purpose</td> <td>" + objRequest.Purpose + "</td></tr> ";
            body += "<tr> <td>Remarks</td> <td>" + objRequest.Remarks + "</td></tr> ";
            if (chkFlight == true)
            {
                body += "<tr> <td style='FONT-SIZE: 20px; background-color: darkcyan;' colspan='2' align='center'> ";
                body += "<p style='color:white;'>Flight Details</p></td></tr>";
                body += "<tr> <td>Flight No</td> <td>" + objRequest.FlightNo + "</td></tr> ";
                body += "<tr> <td>Air Line Name</td> <td>" + objRequest.AirlineName + "</td></tr> ";
                body += "<tr> <td>From To Location</td> <td>" + objRequest.FromToLoc + "</td></tr> ";
                body += "<tr> <td>Time</td> <td>" + objRequest.ArrDepTime + "</td></tr> ";
            }

            body += "</table>";

            body += "<br style='WHITE-SPACE: normal; WORD-SPACING: 0px; TEXT-TRANSFORM: none; FONT: medium Times New Roman; ";
            body += "WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'></p>";
            body += "<table style='FONT-FAMILY: Times New Roman; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'>";

            body += "<p>This is system generated mail, please do not respond to this mail.</p>";
            body += "<tbody><tr> <td><br>Best Regards,<br></td></tr>";

            body += "<tr> <td>" + objRequest.TravellerName + "</td></tr></tbody></table></body></html>"; ;

            return body;
        }

        private bool ValidateMe()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alertMessage();", true);
            bool isTrue = true;

            ClsUser SessionUserCls = (ClsUser)(Session["User"]);
            string LoginMode = SessionUserCls.LoginMode;
            if (string.IsNullOrEmpty(LoginMode))
            {
                string sMessage = "Login Mode invalid, Please refresh page";
                ShowScriptMessage(sMessage);
                return false;
            }

            if (txtTravellerName == null ||
                string.IsNullOrEmpty(txtTravellerName.Text.Trim()))
            {
                string message = "Please enter Employee Name";
                ShowScriptMessage(message);
                return false;
            }

            if (txtEmployeeCode == null ||
                string.IsNullOrEmpty(txtEmployeeCode.Text.Trim()))

            {
                string message = "Please enter Employee Code";
                ShowScriptMessage(message);
                return false;
            }

            if (txtMobNo == null ||
                string.IsNullOrEmpty(txtMobNo.Text.Trim()))

            {
                string message = "Please enter Mobile Number";
                ShowScriptMessage(message);
                return false;
            }

            if (txtPurpose == null ||
                string.IsNullOrEmpty(txtPurpose.Text.Trim()))

            {
                string message = "Please enter Purpose of Travel";
                ShowScriptMessage(message);
                return false;
            }

            if (txtTotalPerson == null ||
                string.IsNullOrEmpty(txtTotalPerson.Text.Trim()))

            {
                string message = "Please enter No. of persons";
                ShowScriptMessage(message);
                return false;
            }

            if (txtFromDate == null ||
               string.IsNullOrEmpty(txtFromDate.Text.Trim()))

            {
                string message = "Please enter From Date";
                ShowScriptMessage(message);
                return false;
            }

            if (txtToDate == null ||
              string.IsNullOrEmpty(txtToDate.Text.Trim()))

            {
                string message = "Please enter To Date";
                ShowScriptMessage(message);
                return false;
            }

            if (txtRepPlace == null ||
              string.IsNullOrEmpty(txtRepPlace.Text.Trim()))

            {
                string message = "Please enter Reporting Place";
                ShowScriptMessage(message);
                return false;
            }

            if (txtToPlace == null ||
              string.IsNullOrEmpty(txtToPlace.Text.Trim()))

            {
                string message = "Please enter Destination";
                ShowScriptMessage(message);
                return false;
            }

            if (txtRepTime == null ||
             string.IsNullOrEmpty(txtRepTime.Text.Trim()))

            {
                string message = "Please enter Reporting Time";
                ShowScriptMessage(message);
                return false;
            }

            if (chkFlight.Checked == true &&
             string.IsNullOrEmpty(txtFlightNo1.Text.Trim()))

            {
                string message = "Please enter Flight No.";
                ShowScriptMessage(message);
                return false;
            }

            if (chkFlight.Checked == true &&
             string.IsNullOrEmpty(txtFromToLoc1.Text.Trim()))

            {
                string message = "Please enter From-To-Location";
                ShowScriptMessage(message);
                return false;
            }

            if (chkFlight.Checked == true &&
             string.IsNullOrEmpty(txtAirline1.Text.Trim()))

            {
                string message = "Please enter Airline Name";
                ShowScriptMessage(message);
                return false;
            }

            if (chkFlight.Checked == true &&
             string.IsNullOrEmpty(txtTime1.Text.Trim()))

            {
                string message = "Please enter Time";
                ShowScriptMessage(message);
                return false;
            }

            return isTrue;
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


        protected void ddlCity_SelectedIndexChanged(object sender, EventArgs e)
        {

            string domainId = ""; /*Convert.ToString(Session["domainId"]);*/
            string cityID = ddlCity.SelectedValue;

            if (cityID != "0")
            {
                ObjCBBAL = new CarBooking_BAL();
                DataTable dtContact = ObjCBBAL.GetCBAdminUser(domainId, cityID);
                if (dtContact != null && dtContact.Rows.Count > 0)
                    txtAdminNo.Text = Convert.ToString(dtContact.Rows[0]["ContactNo"]);
            }
        }

        public void ClearControls()
        {
            chkFlight.Checked = false;
            txtTravellerName.Text = string.Empty;
            txtEmployeeCode.Text = string.Empty;
            txtMobNo.Text = string.Empty;
            txtPurpose.Text = string.Empty;
            txtTotalPerson.Text = string.Empty;
            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
            txtRepPlace.Text = string.Empty;
            txtToPlace.Text = string.Empty;
            txtRepTime.Text = string.Empty;
            txtFlightNo1.Text = string.Empty;
            txtFromToLoc1.Text = string.Empty;
            txtAirline1.Text = string.Empty;
            txtTime1.Text = string.Empty;
            txtRemarks.Text = string.Empty;


        }


        [System.Web.Services.WebMethod]
        public static List<string> GetEmployeeDetails(string EmpCode)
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

        private string GetCancelMailBody(string Id)
        {
            string body = string.Empty;

            body = "<html><body><br style = 'WHITE-SPACE: normal; WORD-SPACING: 0px; TEXT-TRANSFORM: none; FONT: medium Times New Roman; WIDOWS: 1;";
            body += "LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'>";
            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Dear Admin" +
                ",</span><br/><br/> ";

            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >The Request with ID " +
                Id + " has been cancelled.</span><br/><br/>";

            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' > Comments:" +
                txtComments.Text + " </span><br/><br/>";

            body += "<br style='WHITE-SPACE: normal; WORD-SPACING: 0px; TEXT-TRANSFORM: none; FONT: medium Times New Roman; ";
            body += "WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'></p>";
            body += "<table style='FONT-FAMILY: Times New Roman; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'>";

            body += "<p>This is system generated mail, please do not respond to this mail.</p>";
            body += "<tbody><tr> <td><br>Best Regards,<br></td></tr>";
            body += "<tr> <td>Suzlon HelpDesk Team</td></tr></tbody></table></body></html>"; ;


            return body;


        }

        protected void lnkCancel_Click(object sender, EventArgs e)
        {
            if (ValidateComments())
            {
                
                CarBooking_BAL ObjCBBAL = null;
                ObjCBBAL = new CarBooking_BAL();

              
                if (Request.QueryString["RequestID"] != null)
                {
                   
                    int StatusId = 4;
                    string Id = Convert.ToString(Request.QueryString["RequestID"]);
                    Id = CommonCls.Function.Decrypt(Id);
                    string Comments = txtComments.Text.Trim();
                    string ActionTakenBy = Convert.ToString(Session["domainId"]);
                    int valid = ObjCBBAL.UpdateCBRequestStatus(Id, StatusId, Comments, ActionTakenBy);
                    if (valid == 1)
                    {

                        string body = string.Empty;

                        body = body + GetCancelMailBody(Id);
                        CommonCls.CBMail ObjCancelMail = new CommonCls.CBMail();
                        bool IsSent = ObjCancelMail.SendCancellationMail(body.ToString(), Id);
                        Response.Redirect("MyBooking.aspx");


                    }
                }
                else
                {
                    Response.Redirect("MyBooking.aspx");

                }
            }

        }

        private string GetApproveMailBody(string Id)
        {
            string body = string.Empty;

            body = "<html><body><br style = 'WHITE-SPACE: normal; WORD-SPACING: 0px; TEXT-TRANSFORM: none; FONT: medium Times New Roman; WIDOWS: 1;";
            body += "LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'>";
            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Dear Employee" +
                ",</span><br/><br/> ";

            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >The Request with ID " +
                Id + " has been approved.</span><br/><br/>";

            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Comments: " +
                txtComments.Text + " </span><br/><br/>";

            body += "<br style='WHITE-SPACE: normal; WORD-SPACING: 0px; TEXT-TRANSFORM: none; FONT: medium Times New Roman; ";
            body += "WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'></p>";
            body += "<table style='FONT-FAMILY: Times New Roman; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'>";

            body += "<p>This is system generated mail, please do not respond to this mail.</p>";
            body += "<tbody><tr> <td><br>Best Regards,<br></td></tr>";
            body += "<tr> <td>Suzlon HelpDesk Team</td></tr></tbody></table></body></html>";

            return body;


        }

        private bool ValidateComments()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alertMessage", "alertMessage();", true);
            bool isTrue = true;



            if (txtComments == null ||
                string.IsNullOrEmpty(txtComments.Text.Trim()))
            {
                string message = "Please enter comments";
                ShowScriptMessage(message);
                return false;
            }

            return isTrue;

        }

        protected void lnkApprove_Click(object sender, EventArgs e)
        {

            if (ValidateComments())
            {


                CarBooking_BAL ObjCBBAL = null;
                ObjCBBAL = new CarBooking_BAL();
                
                if (Request.QueryString["RequestID"] != null)
                {
                   

                    string Id = Convert.ToString(Request.QueryString["RequestID"]);
                    Id = CommonCls.Function.Decrypt(Id);
                
                    int StatusId = 1;
                    string Comments = txtComments.Text.Trim();
                    string ActionTakenBy = Convert.ToString(Session["domainId"]);
                    int valid = ObjCBBAL.UpdateCBRequestStatus(Id, StatusId, Comments, ActionTakenBy);
                    if (valid == 1)
                    {


                        string body = string.Empty;

                        body = body + GetApproveMailBody(Id);
                        CommonCls.CBMail ObjApproveMail = new CommonCls.CBMail();
                        bool IsSent = ObjApproveMail.SendApprovalMail(body.ToString(), Id);
                        Response.Redirect("AllBooking.aspx");


                    }
                }
                else
                {
                    Response.Redirect("MyBooking.aspx");

                }
            }

        }

        protected void lnkReject_Click(object sender, EventArgs e)
        {
            if (ValidateComments())
            {

                CarBooking_BAL ObjCBBAL = null;
                ObjCBBAL = new CarBooking_BAL();

                if (Request.QueryString["RequestID"] != null)
                {
                  
                    int StatusId = 3;
                    string Id = Convert.ToString(Request.QueryString["RequestID"]);
                    Id = CommonCls.Function.Decrypt(Id);
                    string Comments = txtComments.Text.Trim();
                    string ActionTakenBy = Convert.ToString(Session["domainId"]);
                    int valid = ObjCBBAL.UpdateCBRequestStatus(Id, StatusId, Comments, ActionTakenBy);
                    if (valid == 1)
                    {

                        string body = string.Empty;
                        body = body + GetRejectMailBody(Id);
                        CommonCls.CBMail ObjRejectMail = new CommonCls.CBMail();
                        bool IsSent = ObjRejectMail.SendRejectMail(body.ToString(), Id);
                        Response.Redirect("AllBooking.aspx");

                    }
                }
                else
                {
                    Response.Redirect("MyBooking.aspx");

                }
            }

        }

        private string GetRejectMailBody(string Id)
        {
            string body = string.Empty;

            body = "<html><body><br style = 'WHITE-SPACE: normal; WORD-SPACING: 0px; TEXT-TRANSFORM: none; FONT: medium Times New Roman; WIDOWS: 1;";
            body += "LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'>";
            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Dear Employee" +
                ",</span><br/><br/> ";
            //sMailBody.Append("<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Thank you for using Suzlon HelpDesk.</span><br/><br/>");
            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >The Request with ID " +
                Id + " has been rejected.</span><br/><br/>";

            body += "<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Comments: " +
                txtComments.Text + " </span><br/><br/>";

            body += "<br style='WHITE-SPACE: normal; WORD-SPACING: 0px; TEXT-TRANSFORM: none; FONT: medium Times New Roman; ";
            body += "WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'></p>";
            body += "<table style='FONT-FAMILY: Times New Roman; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'>";
            //  body += "<tbody> <tr> <td><br>Click on given link to open Suzlon Helpdesk : " + AplicationURL + "</td></tr>";
            body += "<p>This is system generated mail, please do not respond to this mail.</p>";
            body += "<tbody><tr> <td><br>Best Regards,<br></td></tr>";
            body += "<tr> <td>Suzlon HelpDesk Team</td></tr></tbody></table></body></html>";

            return body;
        }

     
    }
}