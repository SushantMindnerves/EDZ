
using EmployeeDigitalZone.DAL;
using EmployeeDigitalZone.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.Web.Mvc;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EmployeeDigitalZone.Controllers
{
    public class OMSController : Controller
    {
        MobileAPKRepositoryDAL mobileAPKRepositoryDAL;
        // GET: OMS
        public OMSController()
        {
            mobileAPKRepositoryDAL = new MobileAPKRepositoryDAL();
        }
        // GET: OMS
        public ActionResult Index()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            return View();
        }


      
        public ActionResult OMSLandingpage()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            return View();
        }

        public  ActionResult Customer()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            return View();
        }


        public ActionResult WTG()
        {

            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            return View();

        }


        public ActionResult People()
        {

            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            return View();

        }

        public ActionResult Process()
        {
            UserInfoModel objloginModel = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login");
            }
            var tickets = mobileAPKRepositoryDAL.getMobileAPK();
            return View(tickets);
        }

        public ActionResult AccessPoint()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            return View();
        }

        public ActionResult AnalyticsDashboard()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            return View();
        }

        public ActionResult OMSBuzz()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            return View();
        }

        public ActionResult DMS()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            return View();
        }

        public ActionResult SplashScreen()
        {
            UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (user == null)
            {
                return RedirectToAction("Index", "Login"); ;
            }
            return View();
        }
        public ActionResult MobileAPK()
        {

            UserInfoModel objloginModel = (UserInfoModel)HttpContext.Session["__userDetails"];
            if (objloginModel == null)
            {
                return RedirectToAction("Index", "Login");
            }
            var tickets = mobileAPKRepositoryDAL.getMobileAPK();
            return View(tickets);
            ///return View();
        }

        private  bool SendMail(string subject, string body, string mailTO, string mailCC, string mailBCC = null, string AttachmentFileName = null, byte[] attachmentStream = null)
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


        public ActionResult Download(long APKID)
        {

            MOBILE_APK_Model obj = mobileAPKRepositoryDAL.GETMOBILE_APK_BY_ID(APKID);
            if (obj != null)
            {
                UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];
                string subject = "APK File";
                string body = "Please find attached APK.\n\n";
                body = body + obj.Links + "\n\n ";
                string mailTO = user.EMailId;
                string mailCC = ""; string mailBCC = "";
                string AttachmentFileName = "";
                SendMail(subject, body, mailTO, mailCC, mailBCC, AttachmentFileName, null);

            }
            return RedirectToAction("Process", "OMS"); ;
        }
        public ActionResult SendAPK(string ToId, long APKID)
        {
            MOBILE_APK_Model obj = mobileAPKRepositoryDAL.GETMOBILE_APK_BY_ID(APKID);
            if (obj != null)
            {
                UserInfoModel user = (UserInfoModel)HttpContext.Session["__userDetails"];

               
                string subject = "APK File";
                string body = "Please find attached APK.\n\n";
                body = body + obj.Links + "\n\n ";
                string mailTO = ToId;
                string mailCC = ""; string mailBCC = "";
                string AttachmentFileName = "";

                SendMail(subject, body, mailTO, mailCC, mailBCC, AttachmentFileName, null);
            }


            return RedirectToAction("MobileAPK", "OMS"); ;


        }
        public ActionResult GetReportingManagerDetails(string EmployeeName)
        {
            DirectoryEntry entry = new DirectoryEntry(ConfigurationManager.AppSettings["LDAPPath"].ToString());

            ClsResponse _Rsp = new ClsResponse();
            try
            {
                //string strSearch = "(samaccountname=*" + EmployeeName.Trim().ToLower() + "*)";


                string strSearch = "(|(displayName=*" + EmployeeName.Trim().ToLower() + "*)(samaccountname=*" + EmployeeName.Trim().ToLower() + "*))";

                DirectorySearcher dsSystem = new DirectorySearcher(entry, strSearch);
                SearchResultCollection

                                     result1 = dsSystem.FindAll();
                List<OMSMobileAPKUserModel> l = new List<OMSMobileAPKUserModel>();
                foreach (SearchResult result in result1)
                {
                    try
                    {
                        OMSMobileAPKUserModel obj = new OMSMobileAPKUserModel();
                        obj.DomainId = (result.Properties["samaccountname"][0].ToString() == string.Empty ? "" : result.Properties["samaccountname"][0].ToString());
                        obj.EmailId = (result.Properties["mail"][0].ToString() == string.Empty ? "" : result.Properties["mail"][0].ToString());
                        obj.EmpName = (result.Properties["displayName"][0].ToString() == string.Empty ? "" : result.Properties["displayName"][0].ToString());
                        l.Add(obj);
                    }
                    catch { }
                }



                string JSONString = string.Empty;
                if (l != null)
                    JSONString = JsonConvert.SerializeObject(l);

                _Rsp.sData = JSONString;
                _Rsp.IsSuccess = true;
                _Rsp.Msg = "success";

                return Json(_Rsp, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                _Rsp.sData = null;
                _Rsp.IsSuccess = false;
                _Rsp.Msg = ex.Message.ToString();

                return Json(_Rsp, JsonRequestBehavior.AllowGet);
            }

        }
    }
}