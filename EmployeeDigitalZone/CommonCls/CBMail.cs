using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Net.Mail;
using System.Text;
using BAL;
using System.Data;

namespace EmployeeDigitalZone.CommonCls
{
    public class CBMail
    {
        string SMTP = System.Configuration.ConfigurationManager.AppSettings["SMTPClient"].ToString();
        string AppAlertMail = System.Configuration.ConfigurationManager.AppSettings["ssd_AppAlertMailID"].ToString();
        string ToMail_UAT = System.Configuration.ConfigurationManager.AppSettings["ToMail_UAT"].ToString();
        string IsUatEnable = System.Configuration.ConfigurationManager.AppSettings["IsUatEnable"].ToString();
        string AplicationURL = System.Configuration.ConfigurationManager.AppSettings["AplicationURL"].ToString();

       
        public Boolean SendCancellationMail(string body, string Id)
        {
            string sSubject = string.Empty;
            string ToMail = string.Empty;
            string CcMail = string.Empty;
            string Email1 = string.Empty;
            string TravelFromDate = string.Empty;
            string TravelToDate = string.Empty;
            string Status = string.Empty;
            string City = string.Empty;
            string CityId = string.Empty;

            sSubject = "Car Booking - Request Cancellation";

            CarBooking_BAL ObjBAL = null;
            ObjBAL = new CarBooking_BAL();
            DataTable dtEmp = ObjBAL.GetCBReport(Id, TravelFromDate, TravelToDate, Status);


            City = dtEmp.Rows[0]["BookingLocation"].ToString();
            //  DataTable dtAdmin = ObjBAL.GetCBAdminUser("", City);
            DataTable dtAdmin = ObjBAL.GetCBEmailDetails(City);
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

            }


            string[] ToMailArray = Email1.Split(',');

               CcMail = dtEmp.Rows[0]["Email"].ToString();

           // CcMail = "supriya.tirumala@suzlon.com";


            SmtpClient emailClient = new SmtpClient(SMTP);

            MailMessage msg = new MailMessage();

            try
            {
                msg.IsBodyHtml = true;
                msg.From = new MailAddress(AppAlertMail);

                if (IsUatEnable.Trim() == "1")
                {
                    msg.To.Add(ToMail_UAT);
                }
                else
                {
                    foreach (string _To in ToMailArray)
                    { msg.To.Add(_To); }

                    msg.CC.Add(CcMail);
                }
                msg.Subject = sSubject;
                msg.Body = body.ToString();
                emailClient.Send(msg);
                msg.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                ex.ToString();
                return false;
            }

        }

        public Boolean SendApprovalMail(string body, string Id)
        {
            string sSubject = string.Empty;
            string ToMail = string.Empty;
            string CcMail = string.Empty;
            string TravelFromDate = string.Empty;
            string TravelToDate = string.Empty;
            string Status = string.Empty;
            string City = string.Empty;
            string CityId = string.Empty;

            sSubject = "Car Booking - Request Approval";

            CarBooking_BAL ObjBAL = null;
            ObjBAL = new CarBooking_BAL();

            DataTable dtEmp = ObjBAL.GetCBReport(Id, TravelFromDate, TravelToDate, Status);
           // ToMail = "supriya.tirumala@suzlon.com";

             ToMail = dtEmp.Rows[0]["Email"].ToString();

            string Email1 = string.Empty;

            // string ToEmailData = GetAdminDetails();

            City = dtEmp.Rows[0]["BookingLocation"].ToString();
            //   DataTable dtAdmin = ObjBAL.GetCBAdminUser("", City);

            DataTable dtAdmin = ObjBAL.GetCBEmailDetails(City);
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


            string[] CCMailArray = Email1.Split(',');


            SmtpClient emailClient = new SmtpClient(SMTP);
            //emailClient.Credentials = new NetworkCredential();
            MailMessage msg = new MailMessage();
            //StringBuilder sMailBody = new StringBuilder();
            try
            {
                msg.IsBodyHtml = true;
                msg.From = new MailAddress(AppAlertMail);

                if (IsUatEnable.Trim() == "1")
                {
                    msg.To.Add(ToMail_UAT);
                }
                else
                {

                    msg.To.Add(ToMail);

                    foreach (string _CC in CCMailArray)
                    { msg.CC.Add(_CC); }
                }
                msg.Subject = sSubject;
                msg.Body = body.ToString();
                emailClient.Send(msg);
                msg.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                ex.ToString();
                return false;
            }
        }

        public Boolean SendRejectMail(string body, string Id)
        {
            string sSubject = string.Empty;
            string ToMail = string.Empty;
            string CcMail = string.Empty;
            string TravelFromDate = string.Empty;
            string TravelToDate = string.Empty;
            string Status = string.Empty;
            string City = string.Empty;
            string CityId = string.Empty;

            sSubject = "Car Booking - Request Rejected";

            CarBooking_BAL ObjBAL = null;
            ObjBAL = new CarBooking_BAL();

            DataTable dtEmp = ObjBAL.GetCBReport(Id, TravelFromDate, TravelToDate, Status);
            //ToMail = "supriya.tirumala@suzlon.com";

            ToMail = dtEmp.Rows[0]["Email"].ToString();


            string Email1 = string.Empty;

            // string ToEmailData = GetAdminDetails();

            City = dtEmp.Rows[0]["BookingLocation"].ToString();
            //   DataTable dtAdmin = ObjBAL.GetCBAdminUser("", City);

            DataTable dtAdmin = ObjBAL.GetCBEmailDetails(City);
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


            string[] CCMailArray = Email1.Split(',');


            SmtpClient emailClient = new SmtpClient(SMTP);
            //emailClient.Credentials = new NetworkCredential();
            MailMessage msg = new MailMessage();
            //StringBuilder sMailBody = new StringBuilder();
            try
            {
                msg.IsBodyHtml = true;
                msg.From = new MailAddress(AppAlertMail);

                if (IsUatEnable.Trim() == "1")
                {
                    msg.To.Add(ToMail_UAT);
                }
                else
                {

                    msg.To.Add(ToMail);

                    foreach (string _CC in CCMailArray)
                    { msg.CC.Add(_CC); }
                }
                msg.Subject = sSubject;
                msg.Body = body.ToString();
                emailClient.Send(msg);
                msg.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                ex.ToString();
                return false;
            }
        }

        public Boolean SendSubmitMail(string[] To_Array, string[] CC_Array, string MailSubject, string HtmlBody)
        {
           
            SmtpClient emailClient = new SmtpClient(SMTP);
            //emailClient.Credentials = new NetworkCredential();
            MailMessage msg = new MailMessage();
            //StringBuilder sMailBody = new StringBuilder();
            try
            {
                msg.IsBodyHtml = true;
                msg.From = new MailAddress(AppAlertMail);

                if (IsUatEnable.Trim() == "1")
                {
                    msg.To.Add(ToMail_UAT);
                }
                else
                {

                    //msg.To.Add(ToMail);

                    //msg.CC.Add(CcMail);

                    foreach (string _To in To_Array)
                    { msg.To.Add(_To); }

                    foreach (string _CC in CC_Array)
                    { msg.CC.Add(_CC); }

                    //foreach (string _BCC in BCC_Array)
                    //{ msg.Bcc.Add(_BCC); }
                }
                msg.Subject = MailSubject;
                msg.Body = HtmlBody.ToString();
                emailClient.Send(msg);
                msg.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                ex.ToString();
                return false;
            }
        }
    }
}