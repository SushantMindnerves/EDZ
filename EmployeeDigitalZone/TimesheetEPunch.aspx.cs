using BAL;
using EmployeeDigitalZone.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeDigitalZone
{
    public partial class TimesheetEPunch : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            //TimesheetBAL objDb = new TimesheetBAL();

            //DataTable dt1 = new DataTable();

            //dt1 = objDb.GetTask(Session["domainId"].ToString());            
            //if (dt1 !=null && dt1.Rows.Count > 0)
            //{
            //    Response.Redirect("TimeSheet.aspx");
            //}

            if (!Page.IsPostBack)
            {
                if (Session["IsPunchedToDay"] != null && Convert.ToString(Session["IsPunchedToDay"]) == "YES")
                {
                    Response.Redirect("TimeSheet.aspx");
                }
                else {
                    DataTable dtTasks = new DataTable();

                    //if (string.IsNullOrEmpty(DomainId))
                    //{
                    TimesheetBAL objDb = new TimesheetBAL();
                    dtTasks = objDb.ValidateTask(user.DomainID);
                    if (dtTasks != null && dtTasks.Rows.Count > 0)
                    {
                        lbl_Noofwfh.InnerText = "No. of WFH availed : " + Convert.ToString(dtTasks.Rows[0]["NoFWFH"]) + " " + Convert.ToString(dtTasks.Rows[0]["NoFWFHDates"]);
                    }
                        //}
                        //else
                        //{
                        //    string Domain = Function.Decrypt(DomainId);
                        //    dtTasks = objDb.ValidateTask(Domain);
                        //}
                    }
                }
        }

        protected void btnEpunch_Click(object sender, EventArgs e)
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