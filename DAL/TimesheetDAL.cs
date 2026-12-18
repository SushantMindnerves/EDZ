using Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TimesheetDAL : DODBInteractionBase
    {
        public DataTable GetTimesheet(string DomainId, DateTime? TaskDate=null) {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[GetEmployeeTimesheet]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@DomainId", DomainId);
                cmd.Parameters.AddWithValue("@iDate", TaskDate);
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
        
        public DataTable GetTask(string DomainId, DateTime? TaskDate = null)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Usp_Get_Tasks]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@DomainId", DomainId);
                cmd.Parameters.AddWithValue("@iDate", TaskDate);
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
        public DataTable GetMyTimesheets(string DomainId)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Usp_Get_MyTimesheetsRecord]";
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

        public DataTable GetPendingTimesheet(string DomainId)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Usp_Get_PendingTimesheet]";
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

        public long CreateTask(string DomainId,DateTime TaskDate,int status,string ActionBy, long? TaskId=null, string InitRemark=null)
        {
            long res = 0;
            try
            {
                using (SqlConnection conn=new SqlConnection(ConfigurationManager.ConnectionStrings["SqlConnStringHR_WorkFlows"].ToString()))
                {
                    SqlCommand cmd = new SqlCommand("Usp_InsUpd_Tasks", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@TaskId", TaskId);
                    cmd.Parameters.AddWithValue("@DomainId", DomainId);
                    cmd.Parameters.AddWithValue("@StatusId", status);
                    cmd.Parameters.AddWithValue("@TaskDate", TaskDate);
                    cmd.Parameters.AddWithValue("@ActionBy", ActionBy);
                    cmd.Parameters.AddWithValue("@ReInitRemark", InitRemark);
                    conn.Open();
                    res = Convert.ToInt64(cmd.ExecuteScalar());
                }
            }catch(Exception ex) { }
            return res;
        }

        public long CreateTimeSheet(long TaskId, TimesheetEntry _entry, string ActionBy)
        {
            long res = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlConnStringHR_WorkFlows"].ToString()))
                {
                    SqlCommand cmd = new SqlCommand("Usp_InsUpd_TimesheetEntry", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@TimesheetId", _entry.Id);
                    cmd.Parameters.AddWithValue("@TaskId", TaskId);
                    cmd.Parameters.AddWithValue("@Title", _entry.Title);
                    cmd.Parameters.AddWithValue("@ActivityType", _entry.ActivityType);
                    cmd.Parameters.AddWithValue("@Description", _entry.Descriptions);
                    cmd.Parameters.AddWithValue("@StartTime", _entry.StartTime);
                    cmd.Parameters.AddWithValue("@EndTime", _entry.EndTime);
                    cmd.Parameters.AddWithValue("@ActionBy", ActionBy);
                    conn.Open();
                    res = Convert.ToInt64(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex) { }
            return res;
        }

        public int ApproveTimesheet(Timesheet objSheet)
        {
            int res = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlConnStringHR_WorkFlows"].ToString()))
                {
                    SqlCommand cmd = new SqlCommand("Usp_ApproveTimesheet", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@TaskId", objSheet.TaskId);
                    cmd.Parameters.AddWithValue("@StatusId", objSheet.StatusId);
                    cmd.Parameters.AddWithValue("@Remark", objSheet.Remark);
                    cmd.Parameters.AddWithValue("@ActionBy", objSheet.ActionBy);
                    conn.Open();
                    res = Convert.ToInt32(cmd.ExecuteNonQuery());
                }
            }
            catch (Exception ex) { }
            return res;
        }

        public DataTable GetMailTemplate(long TaskId)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Usp_Get_MailTemplate]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@TaskId", TaskId);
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

        public DataTable GetTimesheetReport(DateTime fromDate,DateTime toDate)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Usp_Get_TimesheetReport]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
                cmd.Parameters.AddWithValue("@toDate", toDate);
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

        public DataTable GetReportingEmployees(string DomainId)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Usp_Get_ReportingEmployees]";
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

        public DataTable GetEpunchValidation(string DomainId)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Usp_ValidateTasks]";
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

        public DataTable GetMgrReport(string MgrDomainId, DateTime fromDate, DateTime toDate, string EmpDomain)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Usp_Get_ManagerReport]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("@MgrDomainId", MgrDomainId);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);
                cmd.Parameters.AddWithValue("@EmpDomain", EmpDomain);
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

        public int InsertExcelData(string jsondata)
        {
            DataTable dt = new DataTable();
            SqlConnection conn=new SqlConnection();         
            int res=0;
            try
            {
                using ( conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlConnStringHR_WorkFlows"].ToString()))
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "[InsertExcelEmployeeData]";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = conn;
                    cmd.Parameters.AddWithValue("@jsonData", jsondata);
                    conn.Open();
                     res = Convert.ToInt32(cmd.ExecuteNonQuery());
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();                
            }
            finally
            {
                conn.Close();              
            }
            return res;
        }

        public DataTable ValidateTask(string DomainId)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = null;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[dbo].[Usp_ValidateTasks]";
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
