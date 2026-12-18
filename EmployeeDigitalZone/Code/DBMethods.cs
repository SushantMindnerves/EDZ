using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using EmployeeDigitalZone.App_Code;

public class DBMethods : EmployeeDigitalZone.App_Code.DODBInteractionBase
{
    public DataSet GetEmployeeProfileByDomainId(String domainId)
    {
        DataSet dsProfile = new DataSet();
        SqlCommand cmdToExecute = new SqlCommand();
        cmdToExecute.CommandText = "GetEmployeeProfileByDomainId";
        cmdToExecute.CommandType = System.Data.CommandType.StoredProcedure;
        cmdToExecute.Connection = sqMainConnection;
        try
        {
            cmdToExecute.Parameters.Add(new SqlParameter("@domainId", SqlDbType.VarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, domainId));

            if (blnMainConnectionIsCreatedLocal)
            {
                // // Open connection.
                sqMainConnection.Open();
            }
            else
            {
                if (CPMainConnectionProvider.IsTransactionPending)
                {
                    cmdToExecute.Transaction = CPMainConnectionProvider.CurrentTransaction;
                }
            }
            // // Execute query.
            SqlDataAdapter da = new SqlDataAdapter(cmdToExecute);
            // // Execute query.
            da.Fill(dsProfile);

            return dsProfile;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (blnMainConnectionIsCreatedLocal)
            {
                // // Close connection.
                sqMainConnection.Close();
            }
            cmdToExecute.Dispose();
        }
    }

    public DataSet GetEmployeeBasic(String domainId)
    {
        DataSet dsProfile = new DataSet();
        SqlCommand cmdToExecute = new SqlCommand();
        cmdToExecute.CommandText = "GetEmployeeBasic";
        cmdToExecute.CommandType = System.Data.CommandType.StoredProcedure;
        cmdToExecute.Connection = sqMainConnection;
        try
        {
            cmdToExecute.Parameters.Add(new SqlParameter("@empCode", SqlDbType.VarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, string.Empty));
            cmdToExecute.Parameters.Add(new SqlParameter("@emailId", SqlDbType.VarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, string.Empty));
            cmdToExecute.Parameters.Add(new SqlParameter("@domainId", SqlDbType.VarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, domainId));

            if (blnMainConnectionIsCreatedLocal)
            {
                // // Open connection.
                sqMainConnection.Open();
            }
            else
            {
                if (CPMainConnectionProvider.IsTransactionPending)
                {
                    cmdToExecute.Transaction = CPMainConnectionProvider.CurrentTransaction;
                }
            }
            // // Execute query.
            SqlDataAdapter da = new SqlDataAdapter(cmdToExecute);
            // // Execute query.
            da.Fill(dsProfile);

            return dsProfile;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (blnMainConnectionIsCreatedLocal)
            {
                // // Close connection.
                sqMainConnection.Close();
            }
            cmdToExecute.Dispose();
        }
    }


    #region Employee Education
    public DataSet GetEmployeeEducationDetails(string strEmpCode, string strCertificate)
    {
        DataSet dsEmployeeEducationDetails = new DataSet();
        SqlCommand cmdToExecute = new SqlCommand();
        cmdToExecute.CommandText = "GetEmployeeEducationDetails";
        cmdToExecute.CommandType = System.Data.CommandType.StoredProcedure;
        cmdToExecute.Connection = sqMainConnection;
        try
        {
            cmdToExecute.Parameters.Add(new SqlParameter("@EmpCode", strEmpCode));
            cmdToExecute.Parameters.Add(new SqlParameter("@Certificate", strCertificate));

            if (blnMainConnectionIsCreatedLocal)
            {
                // // Open connection.
                sqMainConnection.Open();
            }
            else
            {
                if (CPMainConnectionProvider.IsTransactionPending)
                {
                    cmdToExecute.Transaction = CPMainConnectionProvider.CurrentTransaction;
                }
            }
            // // Execute query.
            SqlDataAdapter da = new SqlDataAdapter(cmdToExecute);
            // // Execute query.
            da.Fill(dsEmployeeEducationDetails);

            return dsEmployeeEducationDetails;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (blnMainConnectionIsCreatedLocal)
            {
                // // Close connection.
                sqMainConnection.Close();
            }
            cmdToExecute.Dispose();
        }
    }
    public string updateEducationDetails(string strEmpCode, string strCertificate, string strCourseType, string strBranchStudy, string strDuration, string strPeriods, string strDocuments)
    {
        string sMessage = string.Empty;
        try
        {
            using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
            {
                SqlCommand sqlCmd = new SqlCommand("UpdateEducationDetails", sqlConn);
                sqlConn.Close();
                sqlConn.Open();
                sqlCmd.CommandType = CommandType.StoredProcedure;
                sqlCmd.Parameters.AddWithValue("@EmpCode", strEmpCode);
                sqlCmd.Parameters.AddWithValue("@Certificate", strCertificate);
                sqlCmd.Parameters.AddWithValue("@CourseType", strCourseType);
                sqlCmd.Parameters.AddWithValue("@BranchStudy", strBranchStudy);
                sqlCmd.Parameters.AddWithValue("@Duration", strDuration);
                sqlCmd.Parameters.AddWithValue("@Periods", strPeriods);
                sqlCmd.Parameters.AddWithValue("@Documents", strDocuments);
                sqlCmd.ExecuteNonQuery();
                sMessage = "success";
            }
        }
        catch (Exception exp)
        {
            sMessage = "fail : " + exp.Message.ToString();
            throw exp;
        }
        return sMessage;

    }
    #endregion


    #region Employee Employment
    public DataSet GetEmployeeEmploymentDetails(string strEmpCode, string strCompany)
    {
        DataSet dsEmployeeEmploymentDetails = new DataSet();
        SqlCommand cmdToExecute = new SqlCommand();
        cmdToExecute.CommandText = "GetEmployeeEmploymentDetails";
        cmdToExecute.CommandType = System.Data.CommandType.StoredProcedure;
        cmdToExecute.Connection = sqMainConnection;
        try
        {
            cmdToExecute.Parameters.Add(new SqlParameter("@EmpCode", strEmpCode));
            cmdToExecute.Parameters.Add(new SqlParameter("@Company", strCompany));

            if (blnMainConnectionIsCreatedLocal)
            {
                // // Open connection.
                sqMainConnection.Open();
            }
            else
            {
                if (CPMainConnectionProvider.IsTransactionPending)
                {
                    cmdToExecute.Transaction = CPMainConnectionProvider.CurrentTransaction;
                }
            }
            // // Execute query.
            SqlDataAdapter da = new SqlDataAdapter(cmdToExecute);
            // // Execute query.
            da.Fill(dsEmployeeEmploymentDetails);

            return dsEmployeeEmploymentDetails;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (blnMainConnectionIsCreatedLocal)
            {
                // // Close connection.
                sqMainConnection.Close();
            }
            cmdToExecute.Dispose();
        }
    }

    public string updateEmploymentDetails(string strEmpCode, string strCompany, string strJobRole, string strIndustry, string strDocuments)
    {
        string sMessage = string.Empty;
        try
        {
            using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
            {
                SqlCommand sqlCmd = new SqlCommand("UpdateEmploymentDetails", sqlConn);
                sqlConn.Close();
                sqlConn.Open();
                sqlCmd.CommandType = CommandType.StoredProcedure;
                sqlCmd.Parameters.AddWithValue("@EmpCode", strEmpCode);
                sqlCmd.Parameters.AddWithValue("@Company", strCompany);
                sqlCmd.Parameters.AddWithValue("@JobRole", strJobRole);
                sqlCmd.Parameters.AddWithValue("@Industry", strIndustry);
                sqlCmd.Parameters.AddWithValue("@Documents", strDocuments);
                sqlCmd.ExecuteNonQuery();
                sMessage = "success";
            }
        }
        catch (Exception exp)
        {
            sMessage = "fail : " + exp.Message.ToString();
            throw exp;
        }
        return sMessage;
    } 
    #endregion
}
