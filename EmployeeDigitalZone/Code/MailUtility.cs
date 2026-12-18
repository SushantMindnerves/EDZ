using System.Net;
using System.Net.Mail;
using System.Web.UI;
using System.Configuration;
using System;

namespace EmployeeDigitalZone.App_Code
{
    public class MailUtility
    {
        private static readonly string SMTP = ConfigurationManager.AppSettings["SMTPClient"].ToString();
        private static readonly string AppAlertName = ConfigurationManager.AppSettings["AppAlertUserName"].ToString();
        private static readonly string AppAlertPassword = ConfigurationManager.AppSettings["AppAlertPassword"].ToString();
        private static readonly string AppAlertMail = ConfigurationManager.AppSettings["AppAlertMailID"].ToString();


        public void SendEmail(string toMailID, string ccMailID, string bccMailID, string subject, string body, string attachments, AlternateView HTMLEmail)
        {
            SmtpClient emailClient = new SmtpClient(SMTP);
            emailClient.Credentials = new NetworkCredential(AppAlertName, AppAlertPassword);
            emailClient.EnableSsl = true;
            MailMessage msg = new MailMessage();

            msg.From = new MailAddress(AppAlertMail, AppAlertName);

            msg.IsBodyHtml = true;

            if (!string.IsNullOrEmpty(ccMailID))
                msg.To.Add(toMailID);

            if (!string.IsNullOrEmpty(ccMailID))
                msg.CC.Add(ccMailID);

            if (!string.IsNullOrEmpty(bccMailID))
                msg.Bcc.Add(bccMailID);

            msg.Subject = subject;
            msg.Body = body;

            if (HTMLEmail != null)
                msg.AlternateViews.Add(HTMLEmail);

            //Attachment
            if (!string.IsNullOrEmpty(attachments))
            {
                string[] attch = attachments.Split(',');

                for (int i = 0; i < attch.Length; i++)
                {
                    msg.Attachments.Add(new Attachment(attch[i]));

                }
            }

            emailClient.Send(msg);
        }

        public void SendEmailToCEO(string tomailID, string ccmailID, string bccmailID, string subject, string body, string attachments, string useremail, string username, AlternateView HTMLEmail)
        {
            SmtpClient emailClient = new SmtpClient(SMTP);

            MailMessage msg = new MailMessage();

            if (username == "Anonymous")
            {
                msg.From = new MailAddress(System.Configuration.ConfigurationManager.AppSettings["AnonymousMailID"].ToString(), System.Configuration.ConfigurationManager.AppSettings["AnonymousUserName"].ToString());
            }
            else
            {
                msg.From = new MailAddress(useremail, username);
            }
            msg.IsBodyHtml = true;
            msg.To.Add(tomailID);

            //if (ccmailID != "")
            //    msg.CC.Add(ccmailID);

            if (bccmailID != "")
                msg.Bcc.Add(bccmailID);

            msg.Subject = subject;

            //msg.AlternateViews.Add(HTMLEmail);
            msg.Body = body;

            // attachment not required for this stage
            //if (!string.IsNullOrEmpty(attachments))
            //{
            //    string[] Attch = attachments.Split(',');

            //    for (int i = 0; i < Attch.Count(); i++)
            //    {
            //        msg.Attachments.Add(new Attachment(Attch[i]));

            //    }
            //}

            emailClient.Send(msg);
        }

    }
}