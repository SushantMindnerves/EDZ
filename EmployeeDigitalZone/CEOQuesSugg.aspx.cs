using EmployeeDigitalZone.Models;
using EmployeeDigitalZone.App_Code;
using System;
using System.Configuration;
using System.DirectoryServices;
using System.Net.Mail;
using System.Web.UI;
using BAL;
using System.IO;
using System.Text;
using System.Data;

namespace EmployeeDigitalZone
{
    public partial class CEOQuesSugg : System.Web.UI.Page
    {
        CarBooking_BAL ObjBAL = new CarBooking_BAL();
        public UserInfoModel user;
        protected void Page_Init(object sender, EventArgs e)
        {
            txtMessage.Attributes.Add("onKeyUp", "javascript:GetLength('" + txtMessage.ClientID + "','" + lblMessage.ClientID + "','1000');");
        }
        protected void Page_Load(object sender, EventArgs e)
        {
             user = (UserInfoModel)Session["__userDetails"];
            if (!IsPostBack)
            {
                if (user != null && user.DomainID != null)
                {
                    InitialiseForm();
                }
                else
                {
                    Response.Redirect("Login.aspx", true);
                }
            }
        }

        private void InitialiseForm()
        {
            if (!Page.IsPostBack)
            {
                pnlData.Visible = true;
                rblIdentity.SelectedValue = "Disclose";
                rblPurpose.SelectedValue = "Idea";
                DisplayMsg();
            }
        }

        private void DisplayMsg()
        {
            if (rblIdentity.SelectedValue == "Disclose")
            {
                string username = "";
                string usermail = "";
                string userdomain = "";
                string ADUserAccess = "";
                string SecurityPwd = "";
                string dept = "";
                string jobtitle = "";
                //get domain id of current logged in person on dev 
                //var identity = System.Security.Principal.WindowsIdentity.GetCurrent(); // For TFS
                //var identity2 = User.Identity;
                //get domain id of current logged in person on production 
                // var identity = User.Identity as WindowsIdentity; // For production
                // var currentLoginId = identity.Name;
                //string[] arr = currentLoginId.Split('\\');
                // userdomain = arr[1];

                UserInfoModel user = (UserInfoModel)Session["__userDetails"];
                userdomain = user.DomainID.ToString();

                //get otther details from ldap
                string LDAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();
                ADUserAccess = ConfigurationManager.AppSettings["LDAPUser"].ToString();
                SecurityPwd = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
                DirectoryEntry entry = new DirectoryEntry(LDAPPath, ADUserAccess, SecurityPwd,
                        AuthenticationTypes.Secure);

                //DirectoryEntry entry = new DirectoryEntry(domainAndUsername);
                entry.AuthenticationType = AuthenticationTypes.Secure;

                string strAccountFilter = "samaccountname";

                string strSearch = strAccountFilter + "=" + userdomain;
                DirectorySearcher dsSystem = new DirectorySearcher(entry, strSearch);

                //Find the user data
                SearchResult srSystem = dsSystem.FindOne();

                ResultPropertyValueCollection namevalue = srSystem.Properties["displayName"];
                ResultPropertyValueCollection codevalue = srSystem.Properties["employeeID"];
                ResultPropertyValueCollection mailvalue = srSystem.Properties["mail"];
                ResultPropertyValueCollection deptvalue = srSystem.Properties["department"];


                if (namevalue.Count > 0)
                {
                    foreach (object p in namevalue)
                    {
                        username = p.ToString();
                    }
                }
                lblName.Text = "You are sending this message as <b>" + username + "</b>. <br/> If this is incorrect, please log off and login with your credentials.";
            }
            else if (rblIdentity.SelectedValue == "Anonymous")
            {
                lblName.Text = "You are sending this message as <b>Anonymous</b> User.<br/>&nbsp;&nbsp;";
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //Kiran 19-12-2023
            string selectedIdentity = rblIdentity.SelectedValue;
            string selectedrblPurpose = rblPurpose.SelectedValue;

            string subject = txtSubject.Text;
            string message = txtMessage.Text;
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            var domainid = user.DomainID;
            var emailid = user.EMailId;
            var name = user.Name;


            int id = ObjBAL.InsertCEOConnectMailDetails(domainid, emailid, name, selectedIdentity, selectedrblPurpose, subject, message);

            //End Kiran

            // UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            //chk for the msg length
            if (txtMessage.Text.Length > 1000)
            {
                lblMsg.Text = "Message length exceed 1000 chars";
                lblMessage.Text = "0 chars remaining";
            }
            else
            {

                string username = "";
                string usermail = "";
                string userdomain = "";
                string ADUserAccess = "";
                string SecurityPwd = "";
                string dept = "";
                string jobtitle = "";
                //get domain id of current logged in person on dev 
                //var identity = System.Security.Principal.WindowsIdentity.GetCurrent(); // For TFS
                //var identity2 = User.Identity;
                //get domain id of current logged in person on production 
                //  var identity = User.Identity as WindowsIdentity; // For production
                // var currentLoginId = identity.Name;
                //string[] arr = currentLoginId.Split('\\');
                //userdomain = arr[1];


                userdomain = user.DomainID.ToString();

                //get otther details from ldap
                string LDAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();
                ADUserAccess = ConfigurationManager.AppSettings["LDAPUser"].ToString();
                SecurityPwd = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
                DirectoryEntry entry = new DirectoryEntry(LDAPPath, ADUserAccess, SecurityPwd,
                        AuthenticationTypes.Secure);

                //DirectoryEntry entry = new DirectoryEntry(domainAndUsername);
                entry.AuthenticationType = AuthenticationTypes.Secure;

                string strAccountFilter = "samaccountname";

                string strSearch = strAccountFilter + "=" + userdomain;
                DirectorySearcher dsSystem = new DirectorySearcher(entry, strSearch);

                //Find the user data
                SearchResult srSystem = dsSystem.FindOne();

                ResultPropertyValueCollection namevalue = srSystem.Properties["displayName"];
                ResultPropertyValueCollection codevalue = srSystem.Properties["employeeID"];
                ResultPropertyValueCollection mailvalue = srSystem.Properties["mail"];
                ResultPropertyValueCollection deptvalue = srSystem.Properties["department"];


                if (namevalue.Count > 0)
                {
                    foreach (object p in namevalue)
                    {
                        username = p.ToString();
                    }
                }

                if (mailvalue.Count > 0)
                {
                    foreach (object r in mailvalue)
                    {
                        usermail = r.ToString();
                    }
                }
                if (deptvalue.Count > 0)
                {
                    foreach (object r in deptvalue)
                    {
                        dept = r.ToString();
                    }
                }

                //  String strHostName = string.Empty;
                //  strHostName = Dns.GetHostName();
                // string myIP = Dns.GetHostByName(strHostName).AddressList[0].ToString();

                //strHostName = Dns.GetHostName();
                //string myIP = "";
                //IPHostEntry ipEntry = Dns.GetHostEntry(strHostName);
                //foreach (IPAddress ipAddress in ipEntry.AddressList)
                //{
                //    if (ipAddress.AddressFamily.ToString() == "InterNetwork")
                //    {
                //        myIP = ipAddress.ToString();
                //    }
                //}


                //string myIP = "";
                //foreach (IPAddress IPA in Dns.GetHostAddresses(Request.ServerVariables["REMOTE_ADDR"].ToString()))
                //{
                //    if (IPA.AddressFamily.ToString() == "InterNetwork")
                //    {
                //        myIP = IPA.ToString();
                //        break;
                //    }btnSubmit_Click
                //}
                ////commented as told by CEO
                ////SaveData(userdomain, username, usermail, dept, jobtitle, myIP);
                ///


                SendEmail(userdomain, username, usermail, dept, jobtitle);

                //string Info = DateTime.Now + " " + userdomain + " " + username + " " + usermail;
                //string FilePath = AppDomain.CurrentDomain.BaseDirectory + "Logger\\Log.txt";
                //StreamWriter sw = new StreamWriter(FilePath, true);
                //sw.WriteLine(Info);
                //sw.WriteLine("");
                //sw.Close();

                pnlData.Visible = false;
                pnlThnk.Visible = true;
            }
        }

        protected void rblIdentity_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayMsg();

        }

        private void SendEmail(string userdomain, string username, string usermail, string userdept, string userjobtitle)
        {
            //send email to ceo
            string AppAlertMail = ConfigurationManager.AppSettings["AppAlertMailID"].ToString();
            string toMailIds = ConfigurationManager.AppSettings["CEOTOID"].ToString();
            string ccMailIds = ConfigurationManager.AppSettings["CEOCCID"].ToString();
            string bccMailIds = ConfigurationManager.AppSettings["CEOBCCID"].ToString();
            //string Subject = "Message from CEO Connect!";
            string Subject = txtSubject.Text;
            string body = string.Empty;
            string filenm = "EmlFormatCEO.htm";
            string idy = string.Empty;
            string attachdocuments = string.Empty;
            String strPathAndQuery = Request.Url.PathAndQuery;
            String strUrl = Request.Url.AbsoluteUri.Replace(strPathAndQuery, "/");
            StreamReader sr = new StreamReader(Server.MapPath(filenm));
            string pageHTML = sr.ReadToEnd();
            string sendereml = "", sendername = "";
            AlternateView HTMLEmail = null;
            string imgfile = string.Empty;
            if (rblIdentity.SelectedValue == "Anonymous")
            {
                idy = "Anonymous";
                sendereml = AppAlertMail;
                sendername = "Anonymous";
            }
            else
            {
                idy = username + ",    " + usermail + ",    " + userdept;
                sendereml = usermail;
                sendername = username;
            }
            if (toMailIds != "")
            {
                pageHTML = pageHTML.Replace("$$Salute$$", "Sir");
                pageHTML = pageHTML.Replace("$$TagLine$$", "You have an " + rblPurpose.SelectedValue.ToString() + " from CEO Connect");
                pageHTML = pageHTML.Replace("$$Identity$$", idy);
                pageHTML = pageHTML.Replace("$$Category$$", rblPurpose.SelectedValue.ToString());
                pageHTML = pageHTML.Replace("$$Subject$$", txtSubject.Text);
                pageHTML = pageHTML.Replace("$$Message$$", txtMessage.Text);
                pageHTML = pageHTML.Replace("$$UserName$$", sendername);
                body = pageHTML;

                //HTMLEmail = AlternateView.CreateAlternateViewFromString(body, null, "text/html");
                //imgfile = "D:\\CEOConnect_PRD\\CEOConnect\\images\\JPC_mailer_header.jpg";
                //System.Net.Mail.LinkedResource MyImage = new System.Net.Mail.LinkedResource(imgfile);
                //MyImage.ContentId = "InlineImageID";
                //HTMLEmail.LinkedResources.Add(MyImage);
                sr.Dispose();
                MailUtility mail = new MailUtility();
                mail.SendEmailToCEO(toMailIds, ccMailIds, bccMailIds, Subject, body, attachdocuments, sendereml, sendername, HTMLEmail);
            }
            //////as per the discussio with CEO no email to sender
            //////send email to sender
            ////string toMailIdsUser = usermail;
            ////string ccMailIdsUser = System.Configuration.ConfigurationSettings.AppSettings["CCID"].ToString();
            ////string SubjectUser = "Thank You from CEO Connect!";
            ////string bodyUser = string.Empty;
            ////string filenmuser = "EmlFormatSender.htm";
            ////StreamReader sruser = new StreamReader(Server.MapPath(filenmuser));
            ////string pageHTMLUser = sruser.ReadToEnd();

            //////end email to user
            ////if (toMailIdsUser != "")
            ////{
            ////    pageHTMLUser = pageHTMLUser.Replace("$$Salute$$", username);
            ////    pageHTMLUser = pageHTMLUser.Replace("$$TagLine$$", "Thank you for submitting your " + rblPurpose.SelectedValue.ToString() + " on CEO Connect");
            ////    pageHTMLUser = pageHTMLUser.Replace("$$Identity$$", idy);
            ////    pageHTMLUser = pageHTMLUser.Replace("$$Category$$", rblPurpose.SelectedValue.ToString());
            ////    pageHTMLUser = pageHTMLUser.Replace("$$Subject$$", txtSubject.Text);
            ////    pageHTMLUser = pageHTMLUser.Replace("$$Message$$", txtMessage.Text);
            ////    bodyUser = pageHTMLUser;
            ////    sruser.Dispose();
            ////    MailUtility mail = new MailUtility();
            ////    mail.SendEmail(toMailIdsUser, ccMailIdsUser, SubjectUser, bodyUser, attachdocuments, AppAlertMail, "CEO Connect Alert");
            ////}
        }
        //protected void btnBack_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect("CEODashboard.aspx", true);
        //}

        protected void btnClose_Click(object sender, EventArgs e)
        {
            Response.Redirect("CEODashboard.aspx", true);
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtMessage.Text = "";
            txtSubject.Text = "";
        }      
        private void Export(System.Data.DataTable dt, string ReportName)
        {
            string RptTime = DateTime.Now.ToString("dd.MMM.yyyy");
            Response.Clear();
            Response.ClearContent();
            Response.ClearHeaders();
            int columnCount = dt.Columns.Count;
            Response.Buffer = true;
            Response.ContentType = "application/vnd.ms-excel";
            Response.Write("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            Response.AddHeader("content-disposition", "attachment;filename=" + ReportName + "_REPORT_" + RptTime + ".xls");

            Response.ContentEncoding = Encoding.UTF8;
            Response.Charset = "";

            //Set Fonts
            Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            Response.Write("<BR><BR><BR>");

            //Sets the table border, cell spacing, border color, font of the text, background,
            //foreground, font height
            Response.Write("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; width:20%'> <TR>");
            Response.Write("<TR>");
            Response.Write("<Td colspan=" + columnCount.ToString() + ">");
            Response.Write("<B>");
            Response.Write(ReportName + " REPORT");
            Response.Write("</B>");
            Response.Write("</Td>");
            Response.Write("</TR>");

            // Check not to increase number of records more than 65k according to excel,03
            if (dt.Rows.Count <= 65536)
            {
                // Get DataTable Column's Header
                foreach (DataColumn column in dt.Columns)
                {
                    //Get column headers  and make it as bold in excel columns
                    Response.Write("<Td style='background-color: #FFFF99;'>");
                    Response.Write("<B>");
                    Response.Write(column);
                    Response.Write("</B>");
                    Response.Write("</Td>");
                }

                Response.Write("</TR>");

                int rowsLength = dt.Rows.Count;
                int columnsLength = dt.Columns.Count;

                for (int j = 0; j < rowsLength; j++)
                {
                    //Write in new row
                    Response.Write("<TR>");
                    if (j < rowsLength) //if (j < rowsLength - 1)
                    {
                        for (int i = 0; i < columnsLength; i++)
                        {
                            Response.Write("<Td>");
                            Response.Write(dt.Rows[j][i].ToString());
                            Response.Write("</Td>");
                        }
                    }
                    Response.Write("</TR>");
                }

            }
            Response.Write("</Table>");
            Response.Write("</font>");
            Response.Flush();
            Response.End();
        }
        //protected void btnDownloadExcelData_Click(object sender, EventArgs e)
        //{
        //    CarBooking_BAL ObjBAL = new CarBooking_BAL();
        //    DataTable dt = new DataTable();
        //    string fromdate = txtFromDate.Text;
        //    string todate = txtToDate.Text;
           
        //    dt = ObjBAL.DownloadExcelData(fromdate, todate);
        //    // dt = ObjBAL.DownloadExcelData("", "", true);
        //    string ReportName = "CEOConnectExportData";
        //    Export(dt, ReportName);
        //}

        protected void btnDownloadExcelData_Click(object sender, EventArgs e)
        {
            CarBooking_BAL ObjBAL = new CarBooking_BAL();
            DataTable dt = new DataTable();
            string fromdate = txtFromDate.Text;
            string todate = txtToDate.Text;

            dt = ObjBAL.DownloadExcelData(fromdate, todate);
            // dt = ObjBAL.DownloadExcelData("", "", true);
            string ReportName = "CEOConnectExportData";
            Export(dt, ReportName);
        }

        protected void btnOpenPopup_Click(object sender, EventArgs e)
        {
            // Your code to open the pop-up
            modalPopup.Show();
        }
    }
}
