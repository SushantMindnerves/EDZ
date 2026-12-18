using EmployeeDigitalZone.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Web;

namespace EmployeeDigitalZone.DAL
{
    public class MobileAPKRepositoryDAL
    {
        private string dbConnString;
        List<string> reData = new List<string>();

        public MobileAPKRepositoryDAL()
        {
            this.dbConnString = ConfigurationManager.ConnectionStrings["DBConnFileRep"].ToString(); 
        }

        public List<MOBILE_APK_Model> getMobileAPK() {
            DataTable dt = CallStoreProcedure("GETMobileAPKDetails", null);
            List<MOBILE_APK_Model> lst = new List<MOBILE_APK_Model>();
            foreach (DataRow dr in dt.Rows)
            {
                MOBILE_APK_Model obj = new MOBILE_APK_Model();
                obj.Id = (long)Convert.ToDouble(dr[0].ToString());
                obj.MobilityProject = dr[1].ToString();
                obj.Links = dr[2].ToString();
                lst.Add(obj);
            }

            return lst;
        }

        public MOBILE_APK_Model GETMOBILE_APK_BY_ID(long Id)
        {
            List<SqlParameter> sqlp = new List<SqlParameter>();
            SqlParameter UUID = new SqlParameter();
            UUID.ParameterName = "Id";
            UUID.Value = Id;
            sqlp.Add(UUID);


            DataTable dt = CallStoreProcedure("GETMOBILE_APK_BY_ID", sqlp);
            List<MOBILE_APK_Model> lst = new List<MOBILE_APK_Model>();
            foreach (DataRow dr in dt.Rows)
            {
                MOBILE_APK_Model obj = new MOBILE_APK_Model();
                obj.Id = (long)Convert.ToDouble(dr[0].ToString());
                obj.MobilityProject = dr[1].ToString();
                obj.Links = dr[2].ToString();

                return obj;
            }
            return null;
        }

        private DataTable CallStoreProcedure(string SP_Name, List<SqlParameter> _param = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(this.dbConnString))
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


        public List<MYTASK_Model> getMYTASK(string DomainId)
        {
            List<SqlParameter> sqlp = new List<SqlParameter>();
            SqlParameter UUID = new SqlParameter();
            UUID.ParameterName = "DomainId";
            UUID.Value = DomainId;
            sqlp.Add(UUID);
            DataTable dt = CallStoreProcedure("GETMyTaskLIstDetails", sqlp);
            List<MYTASK_Model> lst = new List<MYTASK_Model>();
            foreach (DataRow dr in dt.Rows)
            {
                MYTASK_Model obj = new MYTASK_Model();
                obj.ID = (long)Convert.ToDouble(dr[0].ToString());
                obj.Application = dr[1].ToString();
                obj.Links = dr[2].ToString();
                obj.RequestDate = dr[3].ToString();
                obj.Status = dr[4].ToString();
                obj.Performer = dr[5].ToString();
                lst.Add(obj);
            }

            return lst;
        }
    }
}