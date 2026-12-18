using DAL;
using Entity;
using System.Data;

namespace BAL
{
    public class NoDuesCertificate_BAL
    {
        NoDuesCertificate_DAL objNoDuesCertificateDAL = new NoDuesCertificate_DAL();

        // Getting No Dues Initiator List Usign Employee Code
        public DataTable GetNoDuesInitiatorList(string EmployeeCode, string RoleID)
        {
            return objNoDuesCertificateDAL.GetNoDuesInitiatorList(EmployeeCode, RoleID);
        }

        // Getting Details Of Initiator Clearance By Using NDCInitiatorID
        public DataTable GetInitiatorDetailsForClearance(int NDCInitiatorID)
        {
            return objNoDuesCertificateDAL.GetInitiatorDetailsForClearance(NDCInitiatorID);
        }

        // Submitting No Dues Initiator Details
        public int SubmitNDCInitiator(NDCInitiator objNDCInitiator)
        {
            return objNoDuesCertificateDAL.SubmitNDCInitiator(objNDCInitiator);
        }

        // Submitting No Dues Clearance Details
        public int SubmitNDCClearance(NDCClearance objNDClearance)
        {
            return objNoDuesCertificateDAL.SubmitNDCClearance(objNDClearance);
        }

        public DataTable GetNDCRole(string domainid)
        {
            return objNoDuesCertificateDAL.GetNDCRole(domainid);
        }
        public bool GetLoginUserHaveClearanceAuthority(string DomainID)
        {
            return objNoDuesCertificateDAL.GetLoginUserHaveClearanceAuthority(DomainID);
        }

        // Getting Employee Reporting Line Using DomainID
        public DataTable GetEmployeeReportingLine(string domainid)
        {
            return objNoDuesCertificateDAL.GetEmployeeReportingLine(domainid);
        }

        // Getting Grade of employee using DomainID
        public string GetGradeUsingDomainId(string DomainId) {
            return objNoDuesCertificateDAL.GetGradeUsingDomainId(DomainId);
        }
    }
}
