using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace EmployeeDigitalZone.Models
{
    public class DBConnectionSAPHR
    {
        private readonly string SqlConnString_SAPHR;
        public DBConnectionSAPHR()
        {
            SqlConnString_SAPHR = ConfigurationManager.ConnectionStrings["SqlConnString_SAPHR"].ToString();
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(SqlConnString_SAPHR);
        }

        // get data , sp returns one table
        public DataTable ExecuteReader(string SP_Name, List<SqlParameter> _param = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(SqlConnString_SAPHR))
            {
                SqlCommand cmd = new SqlCommand(SP_Name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        // post data
        public int ExecuteNonQuery(string SpName, List<SqlParameter> _param)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(SqlConnString_SAPHR))
            {
                SqlCommand cmd = new SqlCommand(SpName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }

        public long ExecuteScalar(string SpName, List<SqlParameter> _param)
        {
            long res = 0;
            using (SqlConnection conn = new SqlConnection(SqlConnString_SAPHR))
            {
                SqlCommand cmd = new SqlCommand(SpName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                res = Convert.ToInt64(cmd.ExecuteScalar());
                conn.Close();
            }
            return res;
        }

        // post data with transaction
        public long ExecuteScalar(SqlConnection conn, SqlTransaction sqlTrans, string SpName, List<SqlParameter> _param)
        {
            long res = 0;
            SqlCommand cmd = new SqlCommand(SpName, conn);
            if (sqlTrans != null)
                cmd.Transaction = sqlTrans;
            cmd.CommandType = CommandType.StoredProcedure;
            if (_param != null)
                cmd.Parameters.AddRange(_param.ToArray());
            res = Convert.ToInt64(cmd.ExecuteScalar());
            return res;
        }

        // get data and sp returns more then one
        public DataSet ExecuteReaderds(string SP_Name, List<SqlParameter> _param = null)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(SqlConnString_SAPHR))
            {
                SqlCommand cmd = new SqlCommand(SP_Name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                //_Rsp.sData = ((ds!= null && ds.Tables.Count > 0) ? ds.Tables[0] : null);
            }
            return ds;
        }


        public ClsResponse GetEmployeeBasic(string domainId)
        {
            ClsResponse _Rsp = new ClsResponse();
            try
            {
                using (SqlConnection conn = new SqlConnection(SqlConnString_SAPHR))
                {
                    DataSet ds = new DataSet();
                    SqlCommand cmd = new SqlCommand("[dbo].[GetEmployeeBasic]", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@empCode", SqlDbType.VarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, string.Empty));
                    cmd.Parameters.Add(new SqlParameter("@emailId", SqlDbType.VarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, string.Empty));
                    cmd.Parameters.Add(new SqlParameter("@domainId", SqlDbType.VarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, domainId));
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    _Rsp.sData = ((ds!= null && ds.Tables.Count > 0) ? ds.Tables[0] : null);
                    _Rsp.IsSuccess = true;
                    _Rsp.Msg = "success";
                }
            }
            catch (Exception exp)
            {
                _Rsp.sData = null;
                _Rsp.IsSuccess = false;
                _Rsp.Msg = exp.Message.ToString();
            }
            return _Rsp;
        }

    }
}