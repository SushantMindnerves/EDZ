using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Entity;

namespace DAL
{
    public class UserMst_DAL: DODBInteractionBase
    {
        public DataTable ValidateUser(EmployeeMaster objEmployeeMaster)
        {            
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[ER.ValidateUser]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                //cmd.Parameters.AddWithValue("EMPCode",objEmployeeMaster.EMPCode);
                //cmd.Parameters.AddWithValue("UserPwd",objEmployeeMaster.DOB);
                cmd.Parameters.AddWithValue("EmailId", objEmployeeMaster.EmailID);
                sqMainConnection.Open();
                da = new SqlDataAdapter(cmd);               
                da.Fill(dt);
                

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                sqMainConnection.Close();
                da.Dispose();
            }
            return dt;
        }

        public int InsertAttachment(Attachment objAtt)
        {
            int iResult = 0;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Usp_Ins_EmpInsuranceAttachments";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@DomainId", objAtt.DomainId);
                cmd.Parameters.AddWithValue("@FileName", objAtt.FileName);
                cmd.Parameters.AddWithValue("@RefName", objAtt.RefName);
                cmd.Parameters.AddWithValue("@ActionBy", objAtt.ActionBy);
                sqMainConnection.Open();
                iResult = cmd.ExecuteNonQuery();
            }
            catch (Exception exp)
            {
                iResult = 0;
                throw exp;
            }
            finally
            {
                sqMainConnection.Close();
            }
            return iResult;
        }

        public DataTable GetInsuranceAttachment(string DomainId)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Usp_Get_EmpInsuranceAttachments]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@DomainId", DomainId);
                sqMainConnection.Open();
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                sqMainConnection.Close();
                da.Dispose();
            }
            return dt;
        }

        public DataTable CheckExternalUser(string DomainId)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Usp_Get_ValidateExternalUser]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@DomainId", DomainId);
                sqMainConnection.Open();
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                sqMainConnection.Close();
                da.Dispose();
            }
            return dt;
        }
    }
}
