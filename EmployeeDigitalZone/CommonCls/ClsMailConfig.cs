using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace EmployeeDigitalZone.Common
{
    public class ClsMailConfig
    {
        private string AppAlertMailID = string.Empty;
        private string AppAlertUserName = string.Empty;
        private string SMTPClient = string.Empty;
        private string IsUatEnable = string.Empty;
        private  string HRSSCAppAlertMail = System.Configuration.ConfigurationManager.AppSettings["FromMailID"].ToString();
        public ClsMailConfig()
        {
            AppAlertMailID = Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]);
            AppAlertUserName = Convert.ToString(ConfigurationManager.AppSettings["AppAlertUserName"]);
            SMTPClient = Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]);
            IsUatEnable = Convert.ToString(ConfigurationManager.AppSettings["IsUatEnable"]);
            HRSSCAppAlertMail = Convert.ToString(ConfigurationManager.AppSettings["FromMailID"]);
        }

        public bool SendMail(string subject, string body, string mailTO, string mailCC, string mailBCC = null, string AttachmentFileName = null, byte[] attachmentStream = null)
        {
            try
            {
                MailMessage msg = new MailMessage();
                string AppAlertMailID = Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]);
                string AppAlertUserName = Convert.ToString(ConfigurationManager.AppSettings["AppAlertUserName"]);
                string SMTPClient = Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]);
                string IsUatEnable = Convert.ToString(ConfigurationManager.AppSettings["IsUatEnable"]);

                msg.From = new MailAddress(AppAlertMailID, AppAlertUserName);
                
                if (string.IsNullOrEmpty(IsUatEnable) && Convert.ToBoolean(IsUatEnable) == true)
                {
                    string UatMail = Convert.ToString(ConfigurationManager.AppSettings["UatMail"]);
                    msg.To.Add(UatMail.Trim());
                }
                else
                {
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
                }

                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;
                if (!string.IsNullOrEmpty(AttachmentFileName))
                {
                    Attachment att = new Attachment(new MemoryStream(attachmentStream), AttachmentFileName);
                    msg.Attachments.Add(att);
                }
                SmtpClient client = new SmtpClient(SMTPClient);
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public Boolean SendSalaryReImbursementMail(string[] To_Array, string[] CC_Array, string[] BCC_Array, string MailSubject, string HtmlBody)
        {
            SmtpClient emailClient = new SmtpClient(SMTPClient);
            MailMessage msg = new MailMessage();
            try
            {
                msg.IsBodyHtml = true;
                msg.From = new MailAddress(HRSSCAppAlertMail);
                if (!string.IsNullOrEmpty(IsUatEnable) && Convert.ToBoolean(IsUatEnable) == true)
                {
                    string UatMail = Convert.ToString(ConfigurationManager.AppSettings["UatMail"]);
                    msg.To.Add(UatMail.Trim());
                }
                else
                {
                    foreach (string _To in To_Array)
                    { msg.To.Add(_To); }

                    foreach (string _CC in CC_Array)
                    { msg.CC.Add(_CC); }

                    foreach (string _BCC in BCC_Array)
                    { msg.Bcc.Add(_BCC); }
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