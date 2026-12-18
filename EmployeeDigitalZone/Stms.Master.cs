using BAL;
using EmployeeDigitalZone.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class Stms : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {               
                if (!string.IsNullOrEmpty(Convert.ToString(Session["__userDetails"])))
                {
                    UserInfoModel user = (UserInfoModel)Session["__userDetails"];
                    if (!string.IsNullOrEmpty(Convert.ToString(user.Name)))
                        lblHEmpName.Text = Convert.ToString(user.Name);

                    //if (!string.IsNullOrEmpty(Convert.ToString(Session["EmpCode"])))
                    //    lblHEmpCode.Text = Convert.ToString(Session["EmpCode"]);

                    lblFY.Text = DateTime.Now.ToString("yyyy");
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Login.aspx", false);
                }                
            }
            //A1.Visible = false;
            //A1b.Visible = false;
            //if (Session["IsPunchedToDay"] != null && Convert.ToString(Session["IsPunchedToDay"]) == "YES")
            //{
            //    A1b.Visible = true;
            //}
            //else
            //{
            //    A1.Visible = true;
            //}
        }
        
        //protected void lnkLogout_Click(object sender, EventArgs e)
        //{
        //    Session.Clear();
        //    Session.Abandon();
        //    Response.Redirect("Login.aspx?signasdifusr=true", false);
        //}

        private void CheckstmsAdminRights(string DomainId)
        {
            Reports_BAL ObjBAL = new Reports_BAL();
            try
            {
                Session["WorkFlowReport"] = null;
                lnkReport.Visible = false;
                var dt = ObjBAL.GetVPFAdminRights(DomainId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach(DataRow dr in dt.Rows)
                    {
                        if (dr["WorkFlowName"].ToString().ToLower() == "stmsreport")
                        {
                            lnkReport.Visible = true;
                        }
                    }
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        protected void btnTimesheet_Click(object sender, EventArgs e)
        {
            TimesheetBAL objDb = new TimesheetBAL();
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (user != null)
            {
                if (objDb.GetEpunchValidation(user.DomainID))
                {
                    Response.Redirect("TimeSheet.aspx");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('You are not eligible for WFH !!');window.location ='TimesheetEPunch.aspx';", true);
                }
            }
            else
            {
                Response.Redirect("Login.aspx", false);
            }
        }
    }
}