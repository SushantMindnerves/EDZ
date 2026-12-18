using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
   public class CarBooking_BAL
    {
        public DataTable GetCBCityMst()
        {
            CarBooking_DAL ObjDAL = new CarBooking_DAL();
            return ObjDAL.GetCBCityMst();
        }

        public DataTable GetCBStatus()
        {
            CarBooking_DAL ObjDAL = new CarBooking_DAL();
            return ObjDAL.GetCBStatus();
        }
        public DataTable GetCBEmailDetails(string City)
        {
            CarBooking_DAL ObjDAL = new CarBooking_DAL();
            return ObjDAL.GetCBEmailDetails(City);
        }
        public DataTable GetCBAdminUser(string domainId, string cityId)
        {
            CarBooking_DAL ObjDAL = new CarBooking_DAL();
            return ObjDAL.GetCBAdminUser(domainId, cityId);
        }
        public DataTable GetCBBooking(string DomainId)
        {
            CarBooking_DAL ObjDAL = new CarBooking_DAL();
            return ObjDAL.GetCBBooking(DomainId);
        }

        public DataTable GetCBMyBooking(string DomainId)
        {
            CarBooking_DAL ObjDAL = new CarBooking_DAL();
            return ObjDAL.GetCBMyBooking(DomainId);
        }

        public DataTable USP_Get_Login_User_Details(string domainId)
        {
            CarBooking_DAL ObjDAL = new CarBooking_DAL();
            return ObjDAL.USP_Get_Login_User_Details(domainId);
        }
        public DataTable GetCBReport(string Id, string TravelFromDate, string TravelToDate, string StatusId)
        {
            CarBooking_DAL objDAL = new CarBooking_DAL();
            return objDAL.GetCBReport(Id, TravelFromDate, TravelToDate, StatusId);
        }

        public int SubmitCBTravelInfo(Entity.CBTravelInfoInsert objCB)
        {
            CarBooking_DAL ObjDAL = new CarBooking_DAL();
            return ObjDAL.SubmitCBTravelInfo(objCB);
        }

        public int UpdateCBRequestStatus(string Id, int StatusId, string Comments, string ActionTakenBy)
        {
            CarBooking_DAL ObjDAL = new CarBooking_DAL();
            return ObjDAL.UpdateCBRequestStatus(Id, StatusId, Comments, ActionTakenBy);
        }
        public int InsertCEOConnectMailDetails(string domainid, string emailid, string name, string selectedIdentity, string selectedrblPurpose, string subject, string message)
        {
            CarBooking_DAL ObjDAL = new CarBooking_DAL();
            return ObjDAL.InsertCEOConnectMailDetails(domainid, emailid, name, selectedIdentity, selectedrblPurpose, subject, message);
        }
       
        public DataTable DownloadExcelData(string fromDate, string toDate)
        {
            CarBooking_DAL objDAL = new CarBooking_DAL();
            return objDAL.DownloadExcelData(fromDate, toDate);
        }
    }
}
