using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class BCGDAL : DODBInteractionBase
    {

        public bool BCGInsertAcceptedRecord(Int32 empCode)
        {
            SqlCommand cmd = new SqlCommand();
            try
            {
                using (SqlConnection con = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    con.Open();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;

                    cmd.CommandText = "BCGInsertAcceptedRecord";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@EmpCode", empCode);
                    cmd.ExecuteNonQuery();
                }


            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (blnMainConnectionIsCreatedLocal)
                {
                    // // Close connection.
                    sqMainConnection.Close();
                }
            }
            return true;
        }

        public bool IsBCGAccepted(Int32 EmpCode)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "IsBCGAccepted";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@EmpCode", EmpCode);
                sqMainConnection.Open();
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                if (dt != null && dt.Rows.Count > 0)
                    return true;
                else
                    return false;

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
        }
        public bool IsContractEmployee(Int32 EmpCode)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "USP_Cheeck_IsContractedEmployee";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@EmpCode", EmpCode);
                sqMainConnection.Open();
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                if (dt != null && dt.Rows.Count > 0)
                    return true;
                else
                    return false;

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
        }
    }
}

