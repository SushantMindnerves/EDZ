using EmployeeDigitalZone.GEO;
using EmployeeDigitalZone.Models;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace EmployeeDigitalZone.DAL
{
    public class UserInfoDAL
    {
        private readonly string ConnStrSap;
        private readonly string ConnStrHRWorkFlow;
        DBConnection Conn = null;
        public UserInfoDAL()
        {
            ConnStrSap = ConfigurationManager.ConnectionStrings["SqlConnString_SAPHR"].ToString();
            ConnStrHRWorkFlow = ConfigurationManager.ConnectionStrings["SqlConnStringHR_WorkFlows"].ToString();
            Conn = new DBConnection();
        }

       
        public int getManagerCount(string DomainId)
        {
            int ManagerCount =0;
            List<SqlParameter> Input = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.NVarChar, Value= DomainId }
            };
            DataTable dt = Conn.ExecuteReader("Usp_get_ManagerCount", Input);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                ManagerCount =Convert.ToInt32(dr["ManagerCount"]);
            }
            return ManagerCount;
        }

        public UserInfoModel GetLoggedUserInfo(string DomainId)
        {
            DataSet ds = new DataSet();
            UserInfoModel usr = new UserInfoModel();          
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ConnStrSap))
                {
                    ds.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[GetEmployeeBasic]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@empCode", string.Empty);
                    sqlCmd.Parameters.AddWithValue("@emailId", string.Empty);
                    sqlCmd.Parameters.AddWithValue("@domainId", DomainId);
                    adp.Fill(ds);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                usr.DomainID = dr["DomainId"].ToString();
                usr.Name = dr["EmpName"].ToString();
                usr.EMailId = dr["EmailId"].ToString();
                usr.EmpCode = dr["EmpCode"].ToString();             
                usr.CompanyName= dr["CompanyName"].ToString();
                usr.Designation = dr["Designation"].ToString();
                usr.Grade = dr["EmpGrade"].ToString();
                usr.Department = dr["DeptName"].ToString();
                usr.BasicSalary = dr["BasicSalary"].ToString()==null?0:Convert.ToDecimal(dr["BasicSalary"].ToString());
                usr.DateOfBirth = dr["DateOfBirth"].ToString();
                usr.location = dr["locationtype"].ToString();                
            }
            return usr;
        }



        public List<GeoPoint> GetGeoFencingDetails()
        {
            List<GeoPoint> geoPoints = new List<GeoPoint>();
            DataSet ds = new DataSet();

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ConnStrSap))
                {
                    SqlCommand sqlCmd = new SqlCommand("[USP_Get_GeoFencing]", sqlConn);
                    sqlCmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    adp.Fill(ds);
                }
            }
            catch (Exception exp)
            {
                throw; // Better: log the exception instead of rethrowing raw
            }

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    GeoPoint point = new GeoPoint
                    {
                        Latitude = dr["Lattitude"] != DBNull.Value ? Convert.ToDouble(dr["Lattitude"]) : 0,
                        Longitude = dr["Longitude"] != DBNull.Value ? Convert.ToDouble(dr["Longitude"]) : 0,
                        Name = dr.Table.Columns.Contains("Fencing_Name") && dr["Fencing_Name"] != DBNull.Value ? dr["Fencing_Name"].ToString() : string.Empty,
                        distance = dr["Distance"] != DBNull.Value ? Convert.ToDouble(dr["Distance"]) : 0, // You can calculate later based on user location
                    };
                    geoPoints.Add(point);
                }
            }

            return geoPoints;
        }

        public string GetIpRanges()
        {
            string ipRanges = "";
            DataSet ds = new DataSet();

            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ConnStrSap))
                {
                    SqlCommand sqlCmd = new SqlCommand("[Usp_Get_IpRanges]", sqlConn);
                    sqlCmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    adp.Fill(ds);
                }
            }
            catch (Exception exp)
            {
                throw; // Better: log the exception instead of rethrowing raw
            }

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {

                    string ip = dr.Table.Columns.Contains("ipRange") && dr["ipRange"] != DBNull.Value ? dr["ipRange"].ToString() : string.Empty;
                    if (!string.IsNullOrEmpty(ip))
                    {
                        ipRanges = ipRanges + "," + ip;
                    }                    
                }
            }

            return ipRanges;
        }


        public UserInfoModel GetLoggedUserInfoFromHrWorkFlow(string DomainId)
        {
            DataSet ds = new DataSet();
            UserInfoModel usr = new UserInfoModel();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ConnStrHRWorkFlow))
                {
                    ds.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SP_GET_EDZ_UserMaster]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);                  
                    sqlCmd.Parameters.AddWithValue("@DomainId", DomainId);
                    adp.Fill(ds);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                usr.DomainID = dr["DomainId"].ToString();
                usr.Name = dr["EmpName"].ToString();
                usr.EMailId = dr["EmailID"].ToString();
                usr.Roles = dr["RoleId"].ToString();               
            }
            return usr;
        }


        public DataTable CheckIsVendor(string DomainId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ConnStrSap))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[GetLeftEmpDetails]", sqlConn);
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

        public long ErrorLog_LoginFailed(string LogFailed_DomainId, string LogFailed_IPAddress, string LogFailed_ErrorMsg)
        {
            long res = 0;
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@DomainId", SqlDbType=SqlDbType.VarChar, Value=LogFailed_DomainId },
                new SqlParameter { ParameterName="@IPAddress", SqlDbType=SqlDbType.VarChar, Value=LogFailed_IPAddress },
                new SqlParameter { ParameterName="@ErrorMessge", SqlDbType=SqlDbType.VarChar, Value=LogFailed_ErrorMsg },
                new SqlParameter { ParameterName="@CreatedBy", SqlDbType=SqlDbType.VarChar, Value=LogFailed_DomainId }
               // new SqlParameter { ParameterName="@ErrorMessge", SqlDbType=SqlDbType.NVarChar, Value=ErrorMsg }
                
            };
            res = Conn.ExecuteScalar("USP_InsUpd_ErrorLog_LoginTime", lstparam);
            return res;
        }

        public UserInfoModel GetLoggedUserInfoFromHrWorkFlowSuzNiti(string DomainId)
        {
            DataSet ds = new DataSet();
            UserInfoModel usr = new UserInfoModel();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ConnStrHRWorkFlow))
                {
                    ds.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SP_GET_EDZ_UserMaster_SuzNiti]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@DomainId", DomainId);
                    adp.Fill(ds);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];
                usr.DomainID = dr["DomainId"].ToString();
                usr.Name = dr["EmpName"].ToString();
                usr.EMailId = dr["EmailID"].ToString();
                usr.Roles = dr["RoleId"].ToString();
            }
            return usr;
        }
    }
}