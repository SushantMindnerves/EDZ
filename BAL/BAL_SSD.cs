using DAL;
using System.Data;
using System;
using BAL;

namespace BAL
{
    public class BAL_SSD
    {

        public DataTable GetDataTableFromQuery(string sQuery)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetDataTableFromQuery(sQuery);
        }
        public DataTable GetCategory(int VerticalId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCategory(VerticalId);
        }
        
        public DataTable GetSubCategory(int VerticalId, int CatId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetSubCategory(VerticalId,CatId);
        }

        public DataTable GetStatus()
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetStatus();
        }
        public DataTable GetCategory_Corp()
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCategory_Corp();
        }
        public DataTable GetSubCat_Corp(string CategoryId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetSubCat_Corp(CategoryId);
        }
        public DataTable GetCorpStatus()
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorpStatus();
        }

        

        public DataTable GetPriority()
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetPriority();
        }

        public DataTable GetAssignee(int VerticalMapId, string domainId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetAssignee(VerticalMapId,domainId);
        }

        public DataTable GetCorpAssignee(int VerticalMapId, string domainId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorpAssignee(VerticalMapId, domainId);
        }


        public DataTable GetEmployeeBasic(string SearchKey, string sflag)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetEmployeeBasic(SearchKey, sflag);
        }

        public DataTable GetCorpEmployeeBasic(string SearchKey, string sflag)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorpEmployeeBasic(SearchKey, sflag);
        }

        public DataTable GetEmployeeAutoComplete(string SearchKey, string sflag)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetEmployeeAutoComplete(SearchKey, sflag);
        }

        public DataTable GetVerticalTreeViewData(int VerticalId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetVerticalTreeViewData(VerticalId);
        }


        public DataTable GetCorpVerticalTreeViewData(int VerticalId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorpVerticalTreeViewData(VerticalId);
        }


        public DataTable GetVerticalTreeViewGroup()
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetVerticalTreeViewGroup();
        }
        public DataTable GetVerticalTreeViewGroup_CorpCpm()
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetVerticalTreeViewGroup_CorpCom();
        }

        public DataTable GetCorpVerticalTreeViewGroup()
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorpVerticalTreeViewGroup();
        }


        public DataTable GetVerticalAssigneeDetails(int VerMapId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetVerticalAssigneeDetails(VerMapId);
        }
        public DataTable GetCorpVerticalAssigneeDetails(int VerMapId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorpVerticalAssigneeDetails(VerMapId);
        }

        public int SaveTicketDetails(Entity.SSDTicketDetails ObjSSD)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.SaveTicketDetails(ObjSSD);
        }

        public int SaveCorpTicketDetails(Entity.SSDTicketDetails ObjSSD)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.SaveCorpTicketDetails(ObjSSD);
        }

        public int UPDATETicketDetails(Entity.SSDTicketDetails ObjSSD)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.UPDATETicketDetails(ObjSSD);
        }

        public int UPDATECorpTicketDetails(Entity.SSDTicketDetails ObjSSD)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.UPDATECorpTicketDetails(ObjSSD);
        }


        public DataTable GetGrdViewTicketsSummary(string LoginUserDomainID,string LoginMode)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetGrdViewTicketsSummary(LoginUserDomainID, LoginMode);
        }
        public DataTable GetGrdViewTicketsSummary_AssigneeCorp(string LoginUserDomainID, string LoginMode)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetGrdViewTicketsSummary_Corp(LoginUserDomainID, LoginMode);
        }
        public DataTable GetGrdViewTicketsSummary_Corp(string LoginUserDomainID, string LoginMode)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetGrdViewTicketsSummary_Corp(LoginUserDomainID, LoginMode);
        }

        public DataTable GetGrdViewCORPTicketsSummary(string LoginUserDomainID, string LoginMode)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetGrdViewCORPTicketsSummary(LoginUserDomainID, LoginMode);
        }
        

        public DataTable GetTicketsDetailsViewMode(string RequestID)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetTicketsDetailsViewMode(RequestID);
        }


        public DataTable GetCorpTicketsDetailsViewMode(string RequestID)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorpTicketsDetailsViewMode(RequestID);
        }

        public DataTable GetAssigneeDetails(string LoginDomainID)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetAssigneeDetails(LoginDomainID);
        }

        public int InsertActivityLog(Entity.SSDActivityLog ObjSSDLog)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.InsertActivityLog(ObjSSDLog);
        }

        public int InsertCorpActivityLog(Entity.SSDActivityLog ObjSSDLog)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.InsertCorpActivityLog(ObjSSDLog);
        }


        public DataTable GetAcitvityLog(int RequestId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetAcitvityLog(RequestId);
        }

        public DataTable GetCorpAcitvityLog(int RequestId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorpAcitvityLog(RequestId);
        }


        public DataTable GetRequestDetailsReport(string DomainId, string FromDate, string ToDate, string Status, string LoginMode)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetRequestDetailsReport(DomainId, FromDate, ToDate, Status,LoginMode);
        }

        public DataTable GetCorpRequestDetailsReport(string DomainId, string FromDate, string ToDate, string Status, string LoginMode)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorpRequestDetailsReport(DomainId, FromDate, ToDate, Status, LoginMode);
        }


        public string UpdateEmployeeData(string JsonData)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.UpdateEmployeeData(JsonData);
        }
        
        public string UpdateEmployeeAadharData(string JsonData)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.UpdateEmployeeAadharData(JsonData);
        }

        public DataTable GetEmployeeAadharCardData()
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetEmployeeAadharCardData();
        }
        public DataTable Corp_GetVerMapiId(string CatId,string SubCatId)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorp_VerMapId(CatId,SubCatId);
        }
        public DataTable Corp_GetCatSubCatId(string VerMapID)
        {
            DAL_SSD ObjDAL = new DAL_SSD();
            return ObjDAL.GetCorp_CatSubCatId(VerMapID);
        }

    }
}
