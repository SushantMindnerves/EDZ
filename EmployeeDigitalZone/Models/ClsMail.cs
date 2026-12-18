using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
namespace EmployeeDigitalZone.Models
{
    public class ClsMail
    {
        private static readonly string SMTP = System.Configuration.ConfigurationManager.AppSettings["SMTPClient"].ToString();
        private static readonly string SSDAppAlertMail = System.Configuration.ConfigurationManager.AppSettings["AppAlertMailID"].ToString();
        private static readonly string HRSSCAppAlertMail = System.Configuration.ConfigurationManager.AppSettings["FromMailID"].ToString();
        //private static readonly string ToMail_UAT = System.Configuration.ConfigurationManager.AppSettings["ToMail_UAT"].ToString();
        //private static readonly string IsUatEnable = System.Configuration.ConfigurationManager.AppSettings["IsUatEnable"].ToString();
        //private static readonly string AplicationURL = System.Configuration.ConfigurationManager.AppSettings["AplicationURL"].ToString();
        private static readonly string IsUatEnable = System.Configuration.ConfigurationManager.AppSettings["IsUatEnable"].ToString();
        private static readonly string AppAlertName = ConfigurationManager.AppSettings["ERMailUserName"].ToString();
        private static readonly string AppAlertPassword = ConfigurationManager.AppSettings["ERMailPassword"].ToString();
        private static readonly string AppAlertMail = ConfigurationManager.AppSettings["FromMailID"].ToString();
        public string Subject { get; set; }
        public string Body { get; set; }

        public Boolean SendMailToSomeOne(string[] To_Array, string[] CC_Array, string[] BCC_Array, string MailSubject, string HtmlBody, string ToPersonName)
        {
            if (ToPersonName.Contains("("))
            {
                string[] arrayToPerson = ToPersonName.Split('(', ')');
                if (arrayToPerson.Length > 0)
                {
                    ToPersonName = Convert.ToString(arrayToPerson[0]).Trim();
                }
            }

            SmtpClient emailClient = new SmtpClient(SMTP);
            //emailClient.Credentials = new NetworkCredential();
            MailMessage msg = new MailMessage();
            StringBuilder sMailBody = new StringBuilder();
            try
            {
                msg.IsBodyHtml = true;
                msg.From = new MailAddress(SSDAppAlertMail);

                //if (IsUatEnable.Trim() == "1")
                //{
                //    msg.To.Add(ToMail_UAT);
                //}
                //else
                //{
                foreach (string _To in To_Array)
                { msg.To.Add(_To); }

                foreach (string _CC in CC_Array)
                { msg.CC.Add(_CC); }

                foreach (string _BCC in BCC_Array)
                { msg.Bcc.Add(_BCC); }
                // }
                msg.Subject = MailSubject;

                sMailBody.Append("<html><body><br style = 'WHITE-SPACE: normal; WORD-SPACING: 0px; TEXT-TRANSFORM: none; FONT: medium Times New Roman; WIDOWS: 1;");
                sMailBody.Append("LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'>");
                sMailBody.Append("<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Dear " +
                    ToPersonName + ",</span><br/><br/> ");
                //sMailBody.Append("<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >Thank you for using Suzlon HelpDesk.</span><br/><br/>");
                sMailBody.Append("<span  style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' >The Request Details are as below : </span><br/><br/>");
                sMailBody.Append("<table style='FONT-FAMILY: Times New Roman; WIDTH: 600px; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px' borderColor='black' border='1'>");
                sMailBody.Append("<tbody>" + HtmlBody + "</tbody>");
                sMailBody.Append("</table>");

                sMailBody.Append("<br style='WHITE-SPACE: normal; WORD-SPACING: 0px; TEXT-TRANSFORM: none; FONT: medium Times New Roman; ");
                sMailBody.Append("WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'></p>");
                sMailBody.Append("<table style='FONT-FAMILY: Times New Roman; WORD-SPACING: 0px; TEXT-TRANSFORM: none; WIDOWS: 1; LETTER-SPACING: normal; TEXT-INDENT: 0px; -webkit-text-stroke-width: 0px'>");
                //sMailBody.Append("<tbody> <tr> <td><br>Click on given link to open Suzlon Helpdesk : " + AplicationURL + "</td></tr>");
                sMailBody.Append("<p>This is system generated mail, please do not respond to this mail.</p>");
                sMailBody.Append("<tbody><tr> <td><br>Thanks &amp; Regards,<br></td></tr>");
                sMailBody.Append("<tr> <td>Suzlon HelpDesk Team</td></tr></tbody></table></body></html>");
                msg.Body = sMailBody.ToString();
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

        public Boolean SendMailToSomeOne_New(string[] To_Array, string[] CC_Array, string _Subject, string body, string attachdocuments, string username, string useremail)

        {
            SmtpClient emailClient = new SmtpClient(SMTP);
            MailMessage msg = new MailMessage();
            StringBuilder sMailBody = new StringBuilder();
            msg.IsBodyHtml = true;
            msg.From = new MailAddress(SSDAppAlertMail);
            try
            {
                if (username == "Anonymous")
                {
                    msg.From = new MailAddress(System.Configuration.ConfigurationManager.AppSettings["AnonymousMailID"].ToString(), System.Configuration.ConfigurationManager.AppSettings["AnonymousUserName"].ToString());
                }
                else
                {
                    msg.From = new MailAddress(useremail, username);
                }
                msg.IsBodyHtml = true;
                foreach (string _To in To_Array)
                { msg.To.Add(_To); }

                //if (ccmailID != "")
                //    msg.CC.Add(ccmailID);


                msg.Subject = _Subject;

                //msg.AlternateViews.Add(HTMLEmail);
                msg.Body = body;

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


        public Boolean SendVPFDeclarationMail(string[] To_Array, string Subject, string body)
        {
            try
            {
                SmtpClient emailClient = new SmtpClient(SMTP);
                MailMessage msg = new MailMessage();
                StringBuilder sMailBody = new StringBuilder();
                msg.IsBodyHtml = true;
                msg.From = new MailAddress(SSDAppAlertMail);
                msg.Subject = Subject;
                msg.Body = body;
                msg.IsBodyHtml = true;
                msg.From = new MailAddress(AppAlertMail, ConfigurationManager.AppSettings["DisplayName"].ToString());
                SmtpClient smtpClient = new SmtpClient(SMTP);
                smtpClient.Credentials = new NetworkCredential(AppAlertName, AppAlertPassword);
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


        public Boolean SendSalaryReImbursementMail(string[] To_Array, string[] CC_Array, string[] BCC_Array, string MailSubject, string HtmlBody)
        {
            SmtpClient emailClient = new SmtpClient(SMTP);
            MailMessage msg = new MailMessage();
            try
            {
                msg.IsBodyHtml = true;
                msg.From = new MailAddress(HRSSCAppAlertMail);

                //if (IsUatEnable.Trim() == "1")
                //{
                //    msg.To.Add(ToMail_UAT);
                //}
                //else
                //{
                foreach (string _To in To_Array)
                { msg.To.Add(_To); }

                foreach (string _CC in CC_Array)
                { msg.CC.Add(_CC); }

                foreach (string _BCC in BCC_Array)
                { msg.Bcc.Add(_BCC); }
                //}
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

       
        public bool SendMail(string subject, string body, string mailTO, string mailCC, string mailBCC = null, string AttachmentFileName = null, byte[] attachmentStream = null)
        {
            try
            {
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), ConfigurationManager.AppSettings["AppAlertUserName"].ToString());
                if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                {
                    string[] mailTo = mailTO.Split(',');
                    for (int i = 0; i < mailTo.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailTo[i]))
                            msg.To.Add(Convert.ToString(mailTo[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailTO))
                {
                    msg.To.Add(Convert.ToString(mailTO));
                }

                if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                {
                    string[] mailCc = mailCC.Split(',');
                    for (int i = 0; i < mailCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailCc[i]))
                            msg.CC.Add(Convert.ToString(mailCc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailCC))
                {
                    msg.CC.Add(Convert.ToString(mailCC));
                }

                //
                if (!String.IsNullOrEmpty(mailBCC) && mailBCC.Contains(","))
                {
                    string[] mailBCc = mailBCC.Split(',');
                    for (int i = 0; i < mailBCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailBCc[i]))
                            msg.Bcc.Add(Convert.ToString(mailBCc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailBCC))
                {
                    msg.Bcc.Add(Convert.ToString(mailBCC));
                }
                //

                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;
                if (!string.IsNullOrEmpty(AttachmentFileName))
                {
                    Attachment att = new Attachment(new MemoryStream(attachmentStream), AttachmentFileName);
                    msg.Attachments.Add(att);
                }
                SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                return false;
            }
        }
    }
}