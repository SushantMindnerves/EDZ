using DAL;
using Entity;
using System.Data;

namespace BAL
{
    public class IdeaForBAL
    {
        IdeaFor_DAL objIdeaForDAL = new IdeaFor_DAL();

        // Gettting Grid View Idea List using DomainID
        public DataSet GetGrdViewIdeaForList(string LoginUserDomainID)
        {
            return objIdeaForDAL.GetGrdViewIdeaForList(LoginUserDomainID);
        }

        // Gettting Grid View Idea List using DomainID
        public DataSet GetGrdViewIdeaForListUsingDomainId(string LoginUserDomainID)
        {
            return objIdeaForDAL.GetGrdViewIdeaForListUsingDomainId(LoginUserDomainID);
        }

        // Gettting Idea Details using RequestID
        public DataSet ToFetchIdeaForMoreByID(string RequestID)
        {
            return objIdeaForDAL.ToFetchIdeaForMoreByID(RequestID);
        }

        // Gettting Business Unit Details using BusinessUnitId
        public DataTable GetBusinessUnit(int BusinessUnitId)
        {
            return objIdeaForDAL.GetBusinessUnit(BusinessUnitId);
        }

        // Saving data for suggestions
        public string SaveData(IdeaFor objIdeaFor) {
            return objIdeaForDAL.SaveData(objIdeaFor);
        }

        // Saving data for approval
        public string SaveapprovalData(IdeaFor objIdeaFor)
        {
            return objIdeaForDAL.SaveapprovalData(objIdeaFor);
        }

        // Sendning Email using Idea Number and Approval Status
        public void SendEmail(IdeaFor objIdeaFor) {
            objIdeaForDAL.SendEmail(objIdeaFor);
        }
    }
}
