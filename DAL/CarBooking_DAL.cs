using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CarBooking_DAL : DODBInteractionBase
    {
        DataTable dt = null;
        //string sqlSSDConnection = System.Configuration.ConfigurationManager.AppSettings["SqlConnStringHR_WorkFlows"].ToString();
        string sqlSAPHRConnection = System.Configuration.ConfigurationManager.AppSettings["SqlConnString"].ToString();

        public DataTable GetCBCityMst()
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[CBCityMst]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }
        public DataTable USP_Get_Login_User_Details(string domainId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqlSAPHRConnection))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[USP_Get_Login_User_Details]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@domainId", domainId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }
        public DataTable GetCBEmailDetails(string City)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[CBEmailDetails]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@City", City);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        public DataTable GetCBAdminUser(string domainId, string cityId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[CBGetAdminUser]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@domainId", domainId);
                    sqlCmd.Parameters.AddWithValue("@cityId", cityId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        public DataTable GetCBBooking(string DomainId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[CBGetBooking]", sqlConn);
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

        public DataTable GetCBMyBooking(string DomainId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[CBGetMyBooking]", sqlConn);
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

        public DataTable GetCBReport(string Id, string TravelFromDate, string TravelToDate, string StatusId)
        {
            dt = new DataTable();
            using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                try
                {
                    dt.Clear();
                    SqlCommand sqlcmd = new SqlCommand("[CBGetReport]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlcmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlcmd);
                    sqlcmd.Parameters.AddWithValue("@Id", Id);
                    sqlcmd.Parameters.AddWithValue("@TravelFromDate", TravelFromDate);
                    sqlcmd.Parameters.AddWithValue("@TravelToDate", TravelToDate);
                    sqlcmd.Parameters.AddWithValue("@StatusId", StatusId);
                    adp.Fill(dt);

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            return dt;
        }

        public DataTable GetCBStatus()
        {
            dt = new DataTable();
            using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                try
                {
                    dt.Clear();
                    SqlCommand sqlcmd = new SqlCommand("[CBStatusMst]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlcmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlcmd);
                    
                    adp.Fill(dt);

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            return dt;
        }

        public int SubmitCBTravelInfo(Entity.CBTravelInfoInsert objCB)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {

                    SqlCommand sqlCmd = new SqlCommand("[CBTravelInfoInsert]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@DomainId", objCB.DomainId);
                    sqlCmd.Parameters.AddWithValue("@Name", objCB.Name);
                    sqlCmd.Parameters.AddWithValue("@EmpCode", objCB.EmpCode);
                    sqlCmd.Parameters.AddWithValue("@Email", objCB.EmailId);
                    sqlCmd.Parameters.AddWithValue("@TravellerName", objCB.TravellerName);
                    sqlCmd.Parameters.AddWithValue("@TravellerEmpCode", objCB.TravellerEmpCode);

                    sqlCmd.Parameters.AddWithValue("@TravellerEmail", objCB.TravellerEmail);
                    sqlCmd.Parameters.AddWithValue("@TravellerGrade", objCB.TravellerGrade);
                    sqlCmd.Parameters.AddWithValue("@TravellerDept", objCB.TravellerDept);
                    sqlCmd.Parameters.AddWithValue("@TravellerCompany", objCB.TravellerCompany);
                    sqlCmd.Parameters.AddWithValue("@TravellerDesignation", objCB.TravellerDesignation);
                    sqlCmd.Parameters.AddWithValue("@HODEmpCode", objCB.HODEmpCode);
                    //sqlCmd.Parameters.AddWithValue("@HODEmpCode", "33890");
                    sqlCmd.Parameters.AddWithValue("@Location", objCB.Location);
                    sqlCmd.Parameters.AddWithValue("@CostCenter", objCB.CostCenter);
                    sqlCmd.Parameters.AddWithValue("@MobileNo", objCB.MobileNo);
                    sqlCmd.Parameters.AddWithValue("@LandLineNo", objCB.LandLineNo);
                    sqlCmd.Parameters.AddWithValue("@Purpose", objCB.Purpose);
                    sqlCmd.Parameters.AddWithValue("@TotalPersons", objCB.TotalPersons);
                    sqlCmd.Parameters.AddWithValue("@TravelFromDate", objCB.TravelFromDate);
                    sqlCmd.Parameters.AddWithValue("@TravelToDate", objCB.TravelToDate);
                    sqlCmd.Parameters.AddWithValue("@BookingLocation", objCB.BookingLocation);
                    
                    sqlCmd.Parameters.AddWithValue("@ToPlace", objCB.ToPlace);
                    sqlCmd.Parameters.AddWithValue("@ReportingPlace", objCB.ReportingPlace);
                    sqlCmd.Parameters.AddWithValue("@ReportingTime", objCB.ReportingTime);
                    sqlCmd.Parameters.AddWithValue("@AdminContactNo", objCB.AdminContactNo);
                    sqlCmd.Parameters.AddWithValue("@FlightNo", objCB.FlightNo);
                    sqlCmd.Parameters.AddWithValue("@AirlineName", objCB.AirlineName);
                    sqlCmd.Parameters.AddWithValue("@FromToLoc", objCB.FromToLoc);
                    sqlCmd.Parameters.AddWithValue("@ArrDepTime", objCB.ArrDepTime);


                    sqlCmd.Parameters.AddWithValue("@Remarks", objCB.Remarks);
                    
                    sqlCmd.Parameters.Add("@InsertedIdentity", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCmd.ExecuteNonQuery();
                    iResult = Convert.ToInt32(sqlCmd.Parameters["@InsertedIdentity"].Value);
                }
            }
            catch (Exception exp)
            {
                iResult = 0;
                throw exp;
            }

            return iResult;
        }

        public int UpdateCBRequestStatus(string Id, int StatusId, string Comments, string ActionTakenBy)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {

                    SqlCommand sqlCmd = new SqlCommand("[CBRequestStatusUpdate]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;

                    sqlCmd.Parameters.AddWithValue("@Id", Id);
                   
                    sqlCmd.Parameters.AddWithValue("@StatusId", StatusId);
                    sqlCmd.Parameters.AddWithValue("@Comments", Comments);
                    sqlCmd.Parameters.AddWithValue("@ActionTakenBy", ActionTakenBy);
                    iResult = sqlCmd.ExecuteNonQuery();

                }
            }
            catch (Exception exp)
            {
                iResult = 0;
                throw exp;
            }

            return iResult;
        }
        public int InsertCEOConnectMailDetails(string domainid, string emailid, string name, string selectedIdentity, string selectedrblPurpose, string subject, string message)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {

                    SqlCommand sqlCmd = new SqlCommand("[Save_CEOConnect_MailDetails]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;

                    sqlCmd.Parameters.AddWithValue("@DomainID", domainid);

                    sqlCmd.Parameters.AddWithValue("@EMailId", emailid);
                    sqlCmd.Parameters.AddWithValue("@Name", name);
                    sqlCmd.Parameters.AddWithValue("@IdentityUser", selectedIdentity);
                    sqlCmd.Parameters.AddWithValue("@Category", selectedrblPurpose);
                    sqlCmd.Parameters.AddWithValue("@Subject", subject);
                    sqlCmd.Parameters.AddWithValue("@Message", message);
                    sqlCmd.Parameters.AddWithValue("@CreatedBy", domainid);
                    sqlCmd.Parameters.AddWithValue("@ModifiedBy", domainid);
                    iResult = sqlCmd.ExecuteNonQuery();

                }
            }
            catch (Exception exp)
            {
                iResult = 0;
                throw exp;
            }

            return iResult;
        }
        public DataTable DownloadExcelData(string fromDate, string toDate)
        {
            DataTable dt = new DataTable();

            using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
            {
                try
                {
                    sqlConn.Open();
                    SqlCommand sqlcmd = new SqlCommand("Get_CEOConnect_MailDetailsReport", sqlConn);
                    sqlcmd.CommandType = CommandType.StoredProcedure;
                    // Add parameters
                    sqlcmd.Parameters.AddWithValue("@FromDate", fromDate);
                    sqlcmd.Parameters.AddWithValue("@ToDate", toDate);

                    SqlDataAdapter adp = new SqlDataAdapter(sqlcmd);
                    adp.Fill(dt);
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            return dt;
        }
    }
}
