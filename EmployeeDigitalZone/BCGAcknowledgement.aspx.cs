using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BAL;
using EmployeeDigitalZone.Models;

namespace EmployeeDigitalZone
{

    public partial class BCGAcknowledgement : System.Web.UI.Page
    {
       // Int32 EmpCode;
        string EmailId = string.Empty;
        string EmpName = string.Empty;
        string CompanyName = string.Empty; string Designation = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                UserInfoModel user = (UserInfoModel)Session["__userDetails"];
                if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                   // EmpCode = Int32.Parse(Convert.ToString(user.EmpCode));
                    EmailId = Convert.ToString(user.EMailId);
                    EmpName = Convert.ToString(user.Name);
                    CompanyName = Convert.ToString(user.Department);
                    Designation = Convert.ToString(user.Designation);

                    if (!Page.IsPostBack)
                    {
                        lblEmpName.Text = EmpName;
                        lblEmpCode.Text = user.EmpCode.ToString();
                        lblCompanyName.Text = CompanyName;
                        lblDesignation.Text = Designation;

                    }
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
            catch
            {
                Response.Redirect("Login.aspx", false);
            }

        }


        protected void btnAccept_Click(object sender, EventArgs e)
        {
            Boolean status = false;

            try
            {
                UserInfoModel user = (UserInfoModel)Session["__userDetails"];
                BCGBAL objBAL = new BCGBAL();
                status = objBAL.BCGInsertAcceptedRecord(Int32.Parse(Convert.ToString(user.EmpCode)));

                if (status)
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Successfully Accepted Business Conduct Guidelines.');window.location.href = '"+ConfigurationManager.AppSettings["SuzlonDashboard"].ToString()+"'"), true);
                else
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('A problem has occurred, kindly try after some time.');window.location ='BCGAcknowledgement.aspx';", true);

            }
            catch (Exception ex)
            { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('A problem has occurred, kindly try after some time.');window.location ='BCGAcknowledgement.aspx';", true); }
        }
    }
}