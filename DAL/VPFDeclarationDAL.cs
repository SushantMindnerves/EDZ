using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class VPFDeclarationDAL : DODBInteractionBase
    {

        public DataTable GetVPFDeclaration(string EmpCode)
        {
            string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yyyy") : DateTime.Now.ToString("yyyy"));
            string CurrentFIYear = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;

            string prefyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.ToString("yyyy") : DateTime.Now.AddYears(-1).ToString("yyyy"));
            string PreviousFIYear = Convert.ToString(Convert.ToInt16(prefyrYear) - 1) + "-" + prefyrYear;

            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "GetVPFDeclaration";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@EmpCode", EmpCode);
                cmd.Parameters.AddWithValue("@PreviousFIYear", PreviousFIYear);
                cmd.Parameters.AddWithValue("@CurrentFIYear", CurrentFIYear);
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

        //***************superannotionDeclartion********************************
        public DataTable GetSuperannuationDeclaration(string EmpCode)
        {
            string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yyyy") : DateTime.Now.ToString("yyyy"));
            string CurrentFIYear = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;

            string prefyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.ToString("yyyy") : DateTime.Now.AddYears(-1).ToString("yyyy"));
            string PreviousFIYear = Convert.ToString(Convert.ToInt16(prefyrYear) - 1) + "-" + prefyrYear;

            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Get_Superannotion_Declartion";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@EmpCode", EmpCode);
                cmd.Parameters.AddWithValue("@PreviousFIYear", PreviousFIYear);
                cmd.Parameters.AddWithValue("@CurrentFIYear", CurrentFIYear);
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
        public bool InsertVPFDeclaration(string EMPCode, int EMPVPFPercent,string FIYEAR)
        {
             SqlCommand cmd = new SqlCommand();
            try
            {
                using (SqlConnection con = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    con.Open();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;

                    cmd.CommandText = "InsertVPFDeclaration";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@EMPCode", EMPCode);
                    cmd.Parameters.AddWithValue("@EMPVPFPercent", EMPVPFPercent);
                    cmd.Parameters.AddWithValue("@FIYEAR", FIYEAR);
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

        public bool InsertSuperannuationDeclaration(string EMPCode, int EMPSupPercent, string FIYEAR)
        {
            SqlCommand cmd = new SqlCommand();
            try
            {
                using (SqlConnection con = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    con.Open();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;

                    cmd.CommandText = "InsertSuperAnnuationDeclaration";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@EMPCode", EMPCode);
                    cmd.Parameters.AddWithValue("@EMPSUPERVPFPercent", EMPSupPercent);
                    cmd.Parameters.AddWithValue("@FIYEAR", FIYEAR);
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


    }
}
