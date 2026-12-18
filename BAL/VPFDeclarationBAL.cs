using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
    public class VPFDeclarationBAL
    {

        public DataTable GetVPFDeclaration(string EmpCode)
        {
            try
            {
                VPFDeclarationDAL objDAL = new VPFDeclarationDAL();
                DataTable dt = objDAL.GetVPFDeclaration(EmpCode);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetSuperannuationDeclaration(string EmpCode)
        {
            try
            {
                VPFDeclarationDAL objDAL = new VPFDeclarationDAL();
                DataTable dt = objDAL.GetSuperannuationDeclaration(EmpCode);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public Boolean InsertVPFDeclaration(string EMPCode, int EMPVPFPercent, string EMPEmail, string EMPName)
        {
            string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yyyy") : DateTime.Now.ToString("yyyy"));
            string FIYEAR = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;

            Boolean response = false;
            try
            {
                VPFDeclarationDAL objDAL = new VPFDeclarationDAL();
                response = objDAL.InsertVPFDeclaration(EMPCode, EMPVPFPercent, FIYEAR);
                //if (response)
                //    SendMail(EMPEmail, EMPName, EMPVPFPercent, FIYEAR);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return response;
        }


        public Boolean InsertSuperannuationDeclaration(string EMPCode, int EMPSupPercent, string EMPEmail, string EMPName)
        {
            string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yyyy") : DateTime.Now.ToString("yyyy"));
            string FIYEAR = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;

            Boolean response = false;
            try
            {
                VPFDeclarationDAL objDAL = new VPFDeclarationDAL();
                response = objDAL.InsertSuperannuationDeclaration(EMPCode, EMPSupPercent, FIYEAR);
                //if (response)
                //    SendMail(EMPEmail, EMPName, EMPSupPercent, FIYEAR);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return response;
        }


        //protected void SendMail(string toMail, string empName, int empVPFPercent, string fyYear)
        //{
        //    string nextYear = (fyYear.Split('-'))[1];
        //    string Body = "Dear " + empName + " ,<br><br>Voluntary Provident Fund Declared For FY : " + fyYear + " is " + empVPFPercent + " %.<br /><br />";
        //    Body += "Please note that you cannot change or modify this % of contribution till 31st March " + nextYear + ".<br/>";
        //    Body += "<br/><br/>Thanks & Regards,<br/>HR SSC.<br/><br/> <b>Note:</b> This is a system-generated e-mail. Please DO NOT reply to it.<br/><br/>";
        //    Body = "<p style='font-family: Calibri;font - weight: 300;font - size: 10px;color:black '> " + Body + "<p/>";


        //    Mail objMail = new Mail()
        //    {
        //        Subject = string.Format("{0}{1}", "Voluntary Provident Fund Declaration For FY : ", fyYear),
        //        To = toMail,
        //        Body = Body
        //    };

        //    Utility.SendEmail(objMail);
        //}

       


    }
}