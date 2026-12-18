using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Net;
using System.Net.Security;
using System.Net.Mail;
using Entity;

namespace BAL
{
   public class Utility
    {
        public Utility()
        {
        }
        private static readonly string IsUatEnable = System.Configuration.ConfigurationManager.AppSettings["IsUatEnable"].ToString();
        private static readonly string SMTP = ConfigurationManager.AppSettings["SMTPClient"].ToString();
        private static readonly string AppAlertName = ConfigurationManager.AppSettings["ERMailUserName"].ToString();
        private static readonly string AppAlertPassword = ConfigurationManager.AppSettings["ERMailPassword"].ToString();
        private static readonly string AppAlertMail = ConfigurationManager.AppSettings["FromMailID"].ToString();
        public static void SendEmail(Mail objMail)
        {
            try
            {               

                objMail.Body = objMail.Body;              
                MailMessage mail = new MailMessage();
                mail.To.Add(objMail.To);
               try
                {                   
                    mail.Subject = objMail.Subject;
                    mail.Body = objMail.Body;
                    mail.IsBodyHtml = true;
                    mail.From = new MailAddress(AppAlertMail, ConfigurationManager.AppSettings["DisplayName"].ToString());
                    SmtpClient smtpClient = new SmtpClient(SMTP);
                    smtpClient.Credentials = new NetworkCredential(AppAlertName, AppAlertPassword);                   
                    smtpClient.Send(mail);                    
                    mail.Dispose();
                   
                }               
                catch (System.Net.Mail.SmtpException)
                {

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
