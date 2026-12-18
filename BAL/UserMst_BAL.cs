using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using DAL;
using System.Data;
using System.Data.SqlClient;

namespace BAL
{
    public class UserMst_BAL
    {
        public EmployeeMaster ValidateUser(EmployeeMaster objEmployeeMaster)
        {
            EmployeeMaster ResEmployeeMaster = null;
            try
            {
                UserMst_DAL objUserMst_DAL = new UserMst_DAL();
                DataTable result = objUserMst_DAL.ValidateUser(objEmployeeMaster);
                if (result != null && result.Rows.Count > 0)
                {
                    ResEmployeeMaster = new EmployeeMaster()
                    {
                        EMPCode = result.Rows[0]["EMPCode"].ToString(),
                        EmpName = result.Rows[0]["EmpName"].ToString(),
                        DOB = result.Rows[0]["DOB"].ToString(),
                        Grade = result.Rows[0]["Grade"].ToString(),
                        Location = result.Rows[0]["Location"].ToString(),
                        Company = result.Rows[0]["Company"].ToString(),
                        DeptName = result.Rows[0]["DeptName"].ToString(),
                        EmailID = result.Rows[0]["EmailID"].ToString(),
                        IsHRAdmin = Convert.ToBoolean(result.Rows[0]["IsHRAdmin"])
                    };
                }
                else
                {
                    ResEmployeeMaster = new EmployeeMaster();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ResEmployeeMaster;
        }

        public int UploadAttachment(Attachment obj)
        {
            UserMst_DAL objUserMst_DAL = new UserMst_DAL();
            return objUserMst_DAL.InsertAttachment(obj);
        }
        public DataTable GetInsuranceAttachment(string DomainId)
        {
            UserMst_DAL objUserMst_DAL = new UserMst_DAL();
            return objUserMst_DAL.GetInsuranceAttachment(DomainId);
        }
        public DataTable CheckExternalUser(string DomainId)
        {
            UserMst_DAL objUserMst_DAL = new UserMst_DAL();
            return objUserMst_DAL.CheckExternalUser(DomainId);
        }
        
    }
}
