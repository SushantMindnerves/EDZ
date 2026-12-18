using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BAL;
using EmployeeDigitalZone.Models;

namespace EmployeeDigitalZone
{
    public partial class Form16Request : System.Web.UI.Page
    {
        string domainId = string.Empty;
        BCGBAL objBCGBAL = new BCGBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (user!=null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
            {
                domainId = Convert.ToString(user.DomainID);

                if (!string.IsNullOrEmpty(Convert.ToString(user.EmpCode)))
                {
                    if (!objBCGBAL.IsBCGAccepted(Int32.Parse(Convert.ToString(user.EmpCode))))
                        Response.Redirect("BCGAcknowledgement.aspx");
                }

                if (!Page.IsPostBack)
                {
                    BindFinancialYear();
                }
            }
            else
            {
                Response.Redirect("Default.aspx");
            }

        }


        private void BindFinancialYear()
        {
            string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yyyy") : DateTime.Now.ToString("yyyy"));
            string CurrentFIYear = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;

            string prefyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.ToString("yyyy") : DateTime.Now.AddYears(-1).ToString("yyyy"));
            string PreviousFIYear = Convert.ToString(Convert.ToInt16(prefyrYear) - 1) + "-" + prefyrYear;

            ddlFYear.Items.Add(new ListItem() { Value = Convert.ToString(Convert.ToInt16(fyrYear) - 1), Text = CurrentFIYear });
            ddlFYear.Items.Add(new ListItem() { Value = Convert.ToString(Convert.ToInt16(prefyrYear) - 1), Text = PreviousFIYear });
        }


        protected void lnkSubmitRequest_Click(object sender, EventArgs e)
        {
            Boolean status = false;

            try
            {

                Form16BAL objBAL = new Form16BAL();
                status = objBAL.CreateForm16Request(domainId, int.Parse(ddlFYear.SelectedValue));

                if (status)
                    ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), string.Format("alert('Your request for Form-16 has been registered <br/>You will be getting an email from Payroll F&A SSC with in 48 Hrs.');window.location.href = 'Form16Request.aspx'"), true);
                else
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('A problem has occurred while creating Form-16 request, kindly try after some time.');window.location ='Form16Request.aspx';", true);

            }
            catch (Exception ex)
            { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('A problem has occurred, kindly try after some time.');window.location ='Form16Request.aspx';", true); }
        }
    }
}