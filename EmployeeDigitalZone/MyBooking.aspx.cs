using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BAL;
using System.Data;
using EmployeeDigitalZone.CommonCls;
using Entity;
using System.Net.Mail;
using EmployeeDigitalZone.Models;

namespace EmployeeDigitalZone
{
    public partial class MyBooking : System.Web.UI.Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {

            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            if (!Page.IsPostBack)
            {
                if (user !=null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                {
                   
                }
                else
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Login.aspx", false);
                }
            }


        }



        public string GetData()
        {
            UserInfoModel user = (UserInfoModel)Session["__userDetails"];
            string data = string.Empty;
            if (!Page.IsPostBack)
            {
                CarBooking_BAL ObjBAL = new CarBooking_BAL();
                DataTable dt = new DataTable();
                try
                {
                    if (user != null && !string.IsNullOrEmpty(Convert.ToString(user.DomainID)))
                    {
                        data += "<tr><td colspan='7'>No record found! </td></tr>";
                        ClsUser SessionUserCls = (ClsUser)(Session["User"]);
                        string LoginMode = "AffectedUser";
                        if (!string.IsNullOrEmpty(LoginMode))
                        {
                            string LoginUserDomainID = Convert.ToString(user.DomainID);
                            // dt = ObjBAL.GetCBBooking(LoginUserDomainID);

                            dt = ObjBAL.GetCBMyBooking(LoginUserDomainID);
                            if (dt != null && dt.Rows.Count > 0)
                            {
                                data = string.Empty;
                                //  int iCount = 0;
                                foreach (DataRow drr in dt.Rows)
                                {
                                    string RequestID = Convert.ToString(drr["Id"]);
                                    if (!string.IsNullOrEmpty(RequestID))
                                    {
                                        //  iCount++;
                                        RequestID = CommonCls.Function.Encrypt(RequestID);



                                        string link = string.Format("CarBooking.aspx?RequestID={0}&Action={1}", RequestID, "View");
                                        string htmllink = @"<a href=" + link + ">View</a>";

                                        data += "<tr><td>" + Convert.ToString(drr["Id"]) + "</td><td>" + Convert.ToString(drr["TravellerName"]) +
                                             "</td><td>" + Convert.ToString(drr["TravelFromDate"]) + "</td><td>" + Convert.ToString(drr["TravelToDate"]) + 
                                             "</td><td>" + Convert.ToString(drr["BookingLocation"])  + "</td><td>" + Convert.ToString(drr["ToPlace"]) + 
                                             "</td><td>" + Convert.ToString(drr["Status"]) + "</td><td style='font-size: larger !important;'>" + htmllink + "</td></tr>";
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception exp)
                {
                    throw exp;
                }
                finally
                {
                    if (dt != null)
                        dt.Dispose();
                    ObjBAL = null;
                }

            }
            return data;
        }




    }
}