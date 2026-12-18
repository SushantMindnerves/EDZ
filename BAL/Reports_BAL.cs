using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL;

namespace BAL
{
    public class Reports_BAL
    {
        public DataTable GetRHComponentForGrade(DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                Reports_DAL objDAL = new Reports_DAL();
                DataTable dt = objDAL.GetRHComponentForGrade(DateFrom, DateTo);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetChildDetail(DateTime DateFrom, DateTime DateTo)
        {
            try
            {
                Reports_DAL objDAL = new Reports_DAL();
                DataTable dt = objDAL.GetChildDetail(DateFrom, DateTo);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetVPFReport(string PreviousFIYear, string CurrentFIYear, string DECLARATIONDATE, string ReportType)
        {
            Reports_DAL objDAL = new Reports_DAL();
            return objDAL.GetVPFReport(PreviousFIYear, CurrentFIYear, DECLARATIONDATE, ReportType);
        }

        public DataTable GetSuperannuationReport(string PreviousFIYear, string CurrentFIYear, string DECLARATIONDATE, string ReportType)
        {
            Reports_DAL objDAL = new Reports_DAL();
            return objDAL.GetSuperannuationReport(PreviousFIYear, CurrentFIYear, DECLARATIONDATE, ReportType);
        }

        public DataTable GetVPFAdminRights(string DomainId)
        {
            Reports_DAL objDAL = new Reports_DAL();
            return objDAL.GetVPFAdminRights(DomainId);
        }

    }
}
