using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class Reports_DAL : DODBInteractionBase
    {
        public DataTable GetRHComponentForGrade(DateTime DateFrom, DateTime DateTo)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {              
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[ER.GetEMPRHReport]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@DateFrom", DateFrom);
                cmd.Parameters.AddWithValue("@DateTo", DateTo);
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

        public DataTable GetChildDetail(DateTime DateFrom, DateTime DateTo)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[ER.GetEMPRHChildReport]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@DateFrom", DateFrom);
                cmd.Parameters.AddWithValue("@DateTo", DateTo);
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

        public DataTable GetVPFReport(string PreviousFIYear, string CurrentFIYear, string DECLARATIONDATE, string ReportType)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[GetVPFDeclarationReport]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@PreviousFIYear", PreviousFIYear);
                    sqlCmd.Parameters.AddWithValue("@CurrentFIYear", CurrentFIYear);
                    sqlCmd.Parameters.AddWithValue("@DECLARATIONDATE", DECLARATIONDATE);
                    sqlCmd.Parameters.AddWithValue("@ReportType", ReportType);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }




        public DataTable GetSuperannuationReport(string PreviousFIYear, string CurrentFIYear, string DECLARATIONDATE, string ReportType)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[GetSuperannuation DeclarationReport]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@PreviousFIYear", PreviousFIYear);
                    sqlCmd.Parameters.AddWithValue("@CurrentFIYear", CurrentFIYear);
                    sqlCmd.Parameters.AddWithValue("@DECLARATIONDATE", DECLARATIONDATE);
                    sqlCmd.Parameters.AddWithValue("@ReportType", ReportType);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        public DataTable GetVPFAdminRights(string DomainId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[GetVPFAdminRights]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@DomainId", DomainId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }


    }
}
