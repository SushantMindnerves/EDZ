using System;
using System.Data;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Security.Principal;
using BAL;
using EmployeeDigitalZone.Models;

namespace EmployeeDigitalZone
{
    public partial class _default : System.Web.UI.Page
    {
        DBMethods objDB = new DBMethods();
        BCGBAL objBCGBAL = new BCGBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string sMessage = @"You are not able to login as your data is not synced in to the system, try after 24 hrs or raise an incident in IT Servicedesk --> IT – Applications --> SES – Suzlon Employee Services.";

            // GetCurrentLoggedinUser();
            if (user!=null && !string.IsNullOrEmpty(user.DomainID))
            {
                DataSet ds = objDB.GetEmployeeBasic(Convert.ToString(user.DomainID));

                if (ds != null && ds.Tables.Count > 0)
                {
                    DataTable dtUser = ds.Tables[0];
                    if (dtUser != null && dtUser.Rows.Count > 0)
                    {
                        DataRow dr = dtUser.Rows[0];
                        Session["EmpCode"] = dr["EmpCode"].ToString();
                        Session["EmailId"] = dr["EmailId"].ToString();
                        Session["EmpName"] = dr["EmpName"].ToString();
                        Session["CompanyName"] = dr["CompanyName"].ToString();
                        Session["Designation"] = dr["Designation"].ToString();
                        Session["EmpGrade"] = Convert.ToString(dr["EmpGrade"]);
                        Session["DeptName"] = Convert.ToString(dr["DeptName"]);
                        Session["BasicSalary"] = dr["BasicSalary"].ToString(); // add by Manish Date 20-03-2019
                        Session["EmpDOB"] = dr["DateOfBirth"].ToString(); // add by Manish Date 28-03-2019
                        Session["Emplocation"] = dr["locationtype"].ToString(); // add by Manish Date 09-04-2019
                        if (!string.IsNullOrEmpty(user.EmpCode) && objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(Session["EmpCode"]))))
                        {
                            if (Session["geturl"] != null)
                            {
                                string previousURL = Session["geturl"].ToString();
                                string previousURLreplace = previousURL.Replace(ConfigurationManager.AppSettings["LoginPathreplace"].ToString(), "");
                                Session["geturl"] = null;
                                Response.Redirect(previousURLreplace.ToString() + "", true);
                                // Response.Redirect("~" + previousURLreplace.ToString() + "", true); // For Production
                            }
                            else
                            {
                                Response.Redirect(ConfigurationManager.AppSettings["SuzlonDashboard"].ToString(),false);
                            }
                        }
                        else
                            Response.Redirect("BCGAcknowledgement.aspx");
                    }
                    else
                    {
                        //Session.Clear();
                        //Session.Abandon();
                        //ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('" + sMessage + "');window.location.href = 'default.aspx'"), true);
                         Response.Redirect(ConfigurationManager.AppSettings["VendorDashboard"].ToString(), false);
                    }
                }
                else
                {
                    //Session.Clear();
                    //Session.Abandon();
                    //ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('" + sMessage + "');window.location.href = 'default.aspx'"), true);
                    Response.Redirect(ConfigurationManager.AppSettings["VendorDashboard"].ToString(), false);
                }
            }
            else
            {
                Session.Clear();
                Session.Abandon();
                Response.Redirect("Login.aspx", false);
            }
        }


        private void GetCurrentLoggedinUser()
        {
            string userDomain = "";

            //get domain id of current logged in person on dev 
            //var identity = System.Security.Principal.WindowsIdentity.GetCurrent(); // For TFS/DEV

            //get domain id of current logged in person on production 
            var identity = HttpContext.Current.User.Identity as WindowsIdentity; // For production
            var currentLoginId = identity.Name;
            string[] arr = currentLoginId.Split('\\');
            userDomain = arr[1];
            //Session["domainId"] = userDomain;
            Session["domainId"] = "34116";
            //Session["domainId"] = "ratanm"; 
            //Session["domainId"] = "GDESHMU"; 
        }
    }
}