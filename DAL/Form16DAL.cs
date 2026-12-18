using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Form16DAL : DODBInteractionBase
    {

        public bool CreateForm16Request(string DomainId, int FIYEAR)
        {
            SqlCommand cmd = new SqlCommand();
            try
            {
                using (SqlConnection con = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    con.Open();

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;

                    cmd.CommandText = "CreateForm16Request";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@DomainId", DomainId);
                    cmd.Parameters.AddWithValue("@FIYear", FIYEAR);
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
