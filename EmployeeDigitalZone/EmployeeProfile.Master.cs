using BAL;
using EmployeeDigitalZone.Models;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

namespace EmployeeDigitalZone
{
    public partial class EmployeeProfile : System.Web.UI.MasterPage
    {
        public UserInfoModel user;
        protected void Page_Load(object sender, EventArgs e)
        {
            user = (UserInfoModel)Session["__userDetails"];
            if (user==null || string.IsNullOrEmpty(user.EmpCode))
            {
              //  Response.Redirect("Login.aspx", false);
                //   Response.Redirect("CallList.aspx", false);
            }

            if (user != null && !string.IsNullOrEmpty(user.Name))
                lblHEmpName.Text = Convert.ToString(user.Name);

            //if (!string.IsNullOrEmpty(Convert.ToString(Session["EmpCode"])))
            //lblHEmpCode.Text = Convert.ToString(Session["EmpCode"]);

            lblFY.Text = DateTime.Now.ToString("yyyy");

            if (!Page.IsPostBack)
            {
                #region Changes by manish Date 08-04-2020 for open salary Reimbursement Declaration direct ITD portal

                //if (!string.IsNullOrEmpty(Convert.ToString(Session["domainId"])))
                //{
                //    CheckVPFAdminRights();
                //}
                //else
                //{
                //    Session.Clear();
                //    Session.Abandon();
                //    Response.Redirect("Login.aspx", false);
                //}

                // added by manish Date 08-04-2020 for open salary Reimbursement Declaration direct ITD portal

                if (user !=null && !string.IsNullOrEmpty(user.DomainID))
                {
                    if (Convert.ToBoolean(Session["IsQueryStringUrl"]))
                    {
                       // lnkDashboard.Visible = false;
                        lnkMyProfile.Visible = false;
                        lnkWorkFlowReports.Visible = false;
                       // lnkLogout.Visible = false;
                    }
                    else
                    {
                        CheckVPFAdminRights(user.DomainID);
                    }

                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    
                }
                #endregion
            }
        }

        //protected void lnkLogout_Click(object sender, EventArgs e)
        //{
        //    Session.Clear();
        //    Session.Abandon();
        //    Response.Redirect("Login.aspx?signasdifusr=true", false);
        //}



        private void CheckVPFAdminRights(string domainId)
        {
            DataTable dt = new DataTable();
            Reports_BAL ObjBAL = new Reports_BAL();
            try
            {
                Session["WorkFlowReport"] = null;
                lnkWorkFlowReports.Visible = false;
                lnkAdmin.Visible = false;
                string DomainId = Convert.ToString(domainId);
                dt = ObjBAL.GetVPFAdminRights(DomainId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<WorkFlowReport> workflowList = new List<WorkFlowReport>();
                    WorkFlowReport workflowItem = null;
                    foreach (DataRow dr in dt.Rows)
                    {
                        workflowItem = new WorkFlowReport();
                        workflowItem.WorkFlowName = Convert.ToString(dr["WorkFlowName"]);
                        workflowList.Add(workflowItem);
                        if (workflowItem.WorkFlowName == "superadmin")
                            lnkAdmin.Visible = true;
                    }

                    if (workflowList != null && workflowList.Count > 0)
                    {
                        lnkWorkFlowReports.Visible = true;
                        Session["WorkFlowReport"] = workflowList;
                    }

                }
            }
            catch (Exception exp)
            {
                lnkWorkFlowReports.Visible = false;
                Session["WorkFlowReport"] = null;
                throw exp;
            }
            finally
            {
                if (dt != null)
                    dt.Dispose();
                ObjBAL = null;
            }
        }
    }
}
