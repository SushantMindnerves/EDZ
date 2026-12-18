using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;

namespace DAL
{
    public class DAL_SSD : DODBInteractionBase
    {
        DataTable dt = null;
        //string sqlSSDConnection = System.Configuration.ConfigurationManager.AppSettings["SqlConnStringHR_WorkFlows"].ToString();
        string sqlSAPHRConnection = System.Configuration.ConfigurationManager.AppSettings["SqlConnString"].ToString();

        public DataTable GetDataTableFromQuery(string sQuery)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand(sQuery, sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.Text;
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



        public DataTable GetCategory(int VerticalId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getCategory]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@VerticalId", VerticalId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }


        public DataTable GetSubCategory(int VerticalId, int CatId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getSubCategory]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@VerticalId", VerticalId);
                    sqlCmd.Parameters.AddWithValue("@CatId", CatId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            return dt;
        }



        public DataTable GetStatus()
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getStatus]", sqlConn);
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
        public DataTable GetCategory_Corp()
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getCategory_Corp]", sqlConn);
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
        public DataTable GetSubCat_Corp(string CategoryId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getSubCat_Corp]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@CatId", CategoryId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            return dt;
        }

        public DataTable GetPriority()
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getPriority]", sqlConn);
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

        public DataTable GetAssignee(int verticalMapId, string domainId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getVerticalAssignee]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.Add("@VerMapId", SqlDbType.Int).Value = verticalMapId;
                    sqlCmd.Parameters.Add("@DomainId", SqlDbType.NVarChar).Value = domainId;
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

        

    


        public DataTable GetEmployeeBasic(string SearchKey, string sflag)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqlSAPHRConnection))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[GetEmployeeBasic]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.Add("@empCode", SqlDbType.NVarChar).Value = (sflag.ToUpper() == "empCode".ToUpper() ? SearchKey : "");
                    sqlCmd.Parameters.Add("@emailId", SqlDbType.NVarChar).Value = (sflag.ToUpper() == "emailId".ToUpper() ? SearchKey : "");
                    sqlCmd.Parameters.Add("@domainId", SqlDbType.NVarChar).Value = (sflag.ToUpper() == "domainId".ToUpper() ? SearchKey : "");
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            return dt;
        }

        

     

        public DataTable GetEmployeeAutoComplete(string SearchKey, string sflag)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqlSAPHRConnection))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.GetEmployeeBasicForAutoComplete]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.Add("@empCode", SqlDbType.NVarChar).Value = (sflag.ToUpper() == "empCode".ToUpper() ? SearchKey : "");
                    sqlCmd.Parameters.Add("@emailId", SqlDbType.NVarChar).Value = (sflag.ToUpper() == "emailId".ToUpper() ? SearchKey : "");
                    sqlCmd.Parameters.Add("@domainId", SqlDbType.NVarChar).Value = (sflag.ToUpper() == "domainId".ToUpper() ? SearchKey : "");
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            return dt;
        }


        public DataTable GetVerticalTreeViewData(int VerticalId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getVerticalTreeView]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@VerticalId", VerticalId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        

        

        public DataTable GetVerticalTreeViewGroup()
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getVerticalTreeViewGroup]", sqlConn);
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
        public DataTable GetVerticalTreeViewGroup_CorpCom()
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getVerticalTreeViewGroup_CorpCom]", sqlConn);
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



        public DataTable GetVerticalAssigneeDetails(int VerMapId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getVerticalAssigneeDetails]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@VerMapId", VerMapId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        
         
        public int SaveTicketDetails(Entity.SSDTicketDetails ObjSSD)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {

                    SqlCommand sqlCmd = new SqlCommand("[SSD.SAVETICKETDETAILS]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@VerMapId", ObjSSD.VerMapId);
                    sqlCmd.Parameters.AddWithValue("@RequesterId", ObjSSD.RequesterId);
                    sqlCmd.Parameters.AddWithValue("@RequesterName", ObjSSD.RequesterName);
                    sqlCmd.Parameters.AddWithValue("@RequesterEmail", ObjSSD.RequesterEmail);
                    sqlCmd.Parameters.AddWithValue("@Description", ObjSSD.Description);
                    sqlCmd.Parameters.AddWithValue("@AssigneeId", ObjSSD.AssigneeId);
                    sqlCmd.Parameters.AddWithValue("@Status", ObjSSD.Status);
                    sqlCmd.Parameters.AddWithValue("@AffectedEndUserId", ObjSSD.AffectedEndUserId);
                    sqlCmd.Parameters.AddWithValue("@AffectedEndUserName", ObjSSD.AffectedEndUserName);
                    // sqlCmd.Parameters.AddWithValue("@IsSelf", ObjSSD.IsSelf);
                    // sqlCmd.Parameters.AddWithValue("@Priority", ObjSSD.Priority);
                    //sqlCmd.Parameters.AddWithValue("@RequesterEmpCode", ObjSSD.RequsterEmpCode);
                    sqlCmd.Parameters.AddWithValue("@Company", ObjSSD.Company);
                    sqlCmd.Parameters.AddWithValue("@Location", ObjSSD.Location);
                    sqlCmd.Parameters.AddWithValue("@EmployeeExtension", ObjSSD.EmployeeExtension);
                    sqlCmd.Parameters.AddWithValue("@RequesterDeptName", ObjSSD.RequesterDeptName);
                    sqlCmd.Parameters.AddWithValue("@RequestType", ObjSSD.RequestType);
                    sqlCmd.Parameters.Add("@InsertedIdentity", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCmd.ExecuteNonQuery();
                    iResult = Convert.ToInt32(sqlCmd.Parameters["@InsertedIdentity"].Value);
                }
            }
            catch (Exception exp)
            {
                iResult = 0;
                //string error = exp.ToString();
                throw exp;
            }

            return iResult;
        }

        public int SaveCorpTicketDetails(Entity.SSDTicketDetails ObjSSD)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {

                    SqlCommand sqlCmd = new SqlCommand("[Corp_SAVETICKETDETAILS]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@VerMapId", ObjSSD.VerMapId);
                    sqlCmd.Parameters.AddWithValue("@RequesterId", ObjSSD.RequesterId);
                    sqlCmd.Parameters.AddWithValue("@RequesterName", ObjSSD.RequesterName);
                    sqlCmd.Parameters.AddWithValue("@RequesterEmail", ObjSSD.RequesterEmail);
                    sqlCmd.Parameters.AddWithValue("@Description", ObjSSD.Description);
                    sqlCmd.Parameters.AddWithValue("@AssigneeId", ObjSSD.AssigneeId);
                    sqlCmd.Parameters.AddWithValue("@Status", ObjSSD.Status);
                    sqlCmd.Parameters.AddWithValue("@AffectedEndUserId", ObjSSD.AffectedEndUserId);
                    sqlCmd.Parameters.AddWithValue("@AffectedEndUserName", ObjSSD.AffectedEndUserName);
                    // sqlCmd.Parameters.AddWithValue("@IsSelf", ObjSSD.IsSelf);
                    // sqlCmd.Parameters.AddWithValue("@Priority", ObjSSD.Priority);
                    //sqlCmd.Parameters.AddWithValue("@RequesterEmpCode", ObjSSD.RequsterEmpCode);
                    sqlCmd.Parameters.AddWithValue("@Company", ObjSSD.Company);
                    sqlCmd.Parameters.AddWithValue("@Location", ObjSSD.Location);
                    sqlCmd.Parameters.AddWithValue("@EmployeeExtension", ObjSSD.EmployeeExtension);
                    sqlCmd.Parameters.AddWithValue("@RequesterDeptName", ObjSSD.RequesterDeptName);
                    sqlCmd.Parameters.AddWithValue("@RequestType", ObjSSD.RequestType);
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


        public int UPDATETicketDetails(Entity.SSDTicketDetails ObjSSD)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {

                    SqlCommand sqlCmd = new SqlCommand("[SSD.UPDATETICKETDETAILS]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;

                    sqlCmd.Parameters.AddWithValue("@AssigneeRemarks", ObjSSD.AssigneeRemarks);
                    sqlCmd.Parameters.AddWithValue("@Status", ObjSSD.Status);
                    sqlCmd.Parameters.AddWithValue("@RequestID", ObjSSD.RequestID);
                    sqlCmd.Parameters.AddWithValue("@ModifiedBy", ObjSSD.ModifiedBy);
                    sqlCmd.Parameters.AddWithValue("@EmployeeExtension", ObjSSD.EmployeeExtension);
                    sqlCmd.Parameters.AddWithValue("@AssigneeId", ObjSSD.AssigneeId);
                    sqlCmd.Parameters.AddWithValue("@VerMapId", ObjSSD.VerMapId);
                    sqlCmd.Parameters.AddWithValue("@RequesterDescription", ObjSSD.Description);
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


        public int UPDATECorpTicketDetails(Entity.SSDTicketDetails ObjSSD)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {

                    SqlCommand sqlCmd = new SqlCommand("[Corp_UPDATETICKETDETAILS]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;

                    sqlCmd.Parameters.AddWithValue("@AssigneeRemarks", ObjSSD.AssigneeRemarks);
                    sqlCmd.Parameters.AddWithValue("@Status", ObjSSD.Status);
                    sqlCmd.Parameters.AddWithValue("@RequestID", ObjSSD.RequestID);
                    sqlCmd.Parameters.AddWithValue("@ModifiedBy", ObjSSD.ModifiedBy);
                    sqlCmd.Parameters.AddWithValue("@EmployeeExtension", ObjSSD.EmployeeExtension);
                    sqlCmd.Parameters.AddWithValue("@AssigneeId", ObjSSD.AssigneeId);
                    sqlCmd.Parameters.AddWithValue("@VerMapId", ObjSSD.VerMapId);
                    sqlCmd.Parameters.AddWithValue("@RequesterDescription", ObjSSD.Description);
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


        //public DataTable GetTicketCount(string domainId)
        //{
        //    try
        //    {
        //        dt = new DataTable();
        //        using (SqlConnection sqlConn = new SqlConnection(sqlSSDConnection))
        //        {
        //            dt.Clear();
        //            SqlCommand sqlCmd = new SqlCommand("[getVerticalTreeView]", sqlConn);
        //            sqlConn.Close();
        //            sqlConn.Open();
        //            sqlCmd.CommandType = CommandType.StoredProcedure;
        //            SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
        //            sqlCmd.Parameters.AddWithValue("@domainId", domainId);
        //            adp.Fill(dt);
        //        }
        //    }
        //    catch (Exception exp)
        //    {
        //        throw exp;
        //    }

        //    return dt;
        //}



        public DataTable GetGrdViewTicketsSummary(string LoginUserDomainID, string LoginMode)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getTicketSummaryDetails]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@LoginUserDomainID", LoginUserDomainID);
                    sqlCmd.Parameters.AddWithValue("@LoginMode", LoginMode);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }
        public DataTable GetGrdViewTicketsSummary_AssigneeCorp(string LoginUserDomainID, string LoginMode)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getTicketSummaryDetails_Corp]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@LoginUserDomainID", LoginUserDomainID);
                    sqlCmd.Parameters.AddWithValue("@LoginMode", LoginMode);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }
        public DataTable GetGrdViewTicketsSummary_Corp(string LoginUserDomainID, string LoginMode)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getTicketSummaryDetails_Corp]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@LoginUserDomainID", LoginUserDomainID);
                    sqlCmd.Parameters.AddWithValue("@LoginMode", LoginMode);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }



        public DataTable GetTicketsDetailsViewMode(string RequestID)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getTicketDetailsViewMode]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@RequestID", RequestID);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        
          


        public DataTable GetAssigneeDetails(string LoginDomainID)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.getAssigneeDetails]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@LoginDomainID", LoginDomainID);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        public int InsertActivityLog(SSDActivityLog objSSDLog)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    SqlCommand sqlCmd = new SqlCommand("[SSD.InsertActivityLog]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@Action", objSSDLog.Action);
                    sqlCmd.Parameters.AddWithValue("@ActionTakenBy", objSSDLog.ActionTakenBy);
                    sqlCmd.Parameters.AddWithValue("@Status", objSSDLog.Status);
                    sqlCmd.Parameters.AddWithValue("@RequestId", objSSDLog.RequestId);
                    sqlCmd.ExecuteNonQuery();
                }
            }
            catch (Exception exp)
            {
                iResult = 0;
                throw exp;
            }
            return iResult;
        }

        public int InsertCorpActivityLog(SSDActivityLog objSSDLog)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    SqlCommand sqlCmd = new SqlCommand("[Corp_InsertActivityLog]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@Action", objSSDLog.Action);
                    sqlCmd.Parameters.AddWithValue("@ActionTakenBy", objSSDLog.ActionTakenBy);
                    sqlCmd.Parameters.AddWithValue("@Status", objSSDLog.Status);
                    sqlCmd.Parameters.AddWithValue("@RequestId", objSSDLog.RequestId);
                    sqlCmd.ExecuteNonQuery();
                }
            }
            catch (Exception exp)
            {
                iResult = 0;
                throw exp;
            }
            return iResult;
        }

        public DataTable GetAcitvityLog(int requestId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.GetActivityLog]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@RequestId", requestId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        



        public DataTable GetRequestDetailsReport(string DomainId, string FromDate, string ToDate, string Status, string LoginMode)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[SSD.GetRequestDetailsReport]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@DomainId", DomainId);
                    sqlCmd.Parameters.AddWithValue("@FromDate", FromDate);
                    sqlCmd.Parameters.AddWithValue("@ToDate", ToDate);
                    sqlCmd.Parameters.AddWithValue("@Status", Status);
                    sqlCmd.Parameters.AddWithValue("@LoginMode", LoginMode);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }


        public DataTable GetCorpRequestDetailsReport(string DomainId, string FromDate, string ToDate, string Status, string LoginMode)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[Corp_GetRequestDetailsReport]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@DomainId", DomainId);
                    sqlCmd.Parameters.AddWithValue("@FromDate", FromDate);
                    sqlCmd.Parameters.AddWithValue("@ToDate", ToDate);
                    sqlCmd.Parameters.AddWithValue("@Status", Status);
                    sqlCmd.Parameters.AddWithValue("@LoginMode", LoginMode);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        public string UpdateEmployeeData(string JsonData)
        {
            string sMessage = string.Empty;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    SqlCommand sqlCmd = new SqlCommand("[dbo].[EmployeeDataJson]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@JsonData", JsonData);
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

        public string UpdateEmployeeAadharData(string JsonData)
        {
            string sMessage = string.Empty;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    SqlCommand sqlCmd = new SqlCommand("[dbo].[EmployeeAadharDataJson]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@JsonData", JsonData);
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


        public DataTable GetEmployeeAadharCardData()
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[dbo].[GetEmployeeAadharData]", sqlConn);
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

        //CORP  Helpdesk

        public DataTable GetGrdViewCORPTicketsSummary(string LoginUserDomainID, string LoginMode)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[CORP_getTicketSummaryDetails]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@LoginUserDomainID", LoginUserDomainID);
                    sqlCmd.Parameters.AddWithValue("@LoginMode", LoginMode);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        public DataTable GetCorpStatus()
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[Corp_getStatus]", sqlConn);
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

        public DataTable GetCorpVerticalTreeViewGroup()
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[Corp_getVerticalTreeViewGroup]", sqlConn);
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

        public DataTable GetCorpVerticalTreeViewData(int VerticalId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[Corp_getVerticalTreeView]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@VerticalId", VerticalId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        public DataTable GetCorpVerticalAssigneeDetails(int VerMapId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[Corp_getVerticalAssigneeDetails]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@VerMapId", VerMapId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        public DataTable GetCorpTicketsDetailsViewMode(string RequestID)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[Corp_getTicketDetailsViewMode]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@RequestID", RequestID);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        public DataTable GetCorpAcitvityLog(int requestId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[Corp_GetActivityLog]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@RequestId", requestId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }

        public DataTable GetCorpAssignee(int verticalMapId, string domainId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[Corp_getVerticalAssignee]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.Add("@VerMapId", SqlDbType.Int).Value = verticalMapId;
                    sqlCmd.Parameters.Add("@DomainId", SqlDbType.NVarChar).Value = domainId;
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

        public DataTable GetCorpEmployeeBasic(string SearchKey, string sflag)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqlSAPHRConnection))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[GetEmployeeBasic]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.Add("@empCode", SqlDbType.NVarChar).Value = (sflag.ToUpper() == "empCode".ToUpper() ? SearchKey : "");
                    sqlCmd.Parameters.Add("@emailId", SqlDbType.NVarChar).Value = (sflag.ToUpper() == "emailId".ToUpper() ? SearchKey : "");
                    sqlCmd.Parameters.Add("@domainId", SqlDbType.NVarChar).Value = (sflag.ToUpper() == "domainId".ToUpper() ? SearchKey : "");
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            return dt;
        }

        public DataTable GetCorp_VerMapId(string CatId,string SubCatId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[dbo].[SSD.getCorp_VerMapId]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@CatId", CatId);
                    sqlCmd.Parameters.AddWithValue("@SubCatId", SubCatId);
                    adp.Fill(dt);
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return dt;
        }
        public DataTable GetCorp_CatSubCatId(string VerMapId)
        {
            try
            {
                dt = new DataTable();
                using (SqlConnection sqlConn = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    dt.Clear();
                    SqlCommand sqlCmd = new SqlCommand("[dbo].[SSD.getCorp_CatSubCatId]", sqlConn);
                    sqlConn.Close();
                    sqlConn.Open();
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adp = new SqlDataAdapter(sqlCmd);
                    sqlCmd.Parameters.AddWithValue("@VerMapId", VerMapId);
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
