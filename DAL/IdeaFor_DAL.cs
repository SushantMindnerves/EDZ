using Entity;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace DAL
{
    public class IdeaFor_DAL
    {
        /// Connection string for database
        private string connectionString = string.Empty;
        DataSet dataSet = new DataSet();
        DataTable dataTable = new DataTable();

        public IdeaFor_DAL()
        {
            connectionString = ConfigurationManager.AppSettings["Idea4MoreSqlConnString"].ToString();
        }

        // Gettting Grid View Idea List using DomainID
        public DataSet GetGrdViewIdeaForList(string LoginUserDomainID)
        {
            dataSet.Reset();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(connectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[usp_getIdeaForList]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@loginUserDomainID", LoginUserDomainID ?? "");
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dataSet);
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                dataSet.Reset();
                throw exp;
            }
            return dataSet;
        }

        // Gettting Grid View Idea List using DomainID
        public DataSet GetGrdViewIdeaForListUsingDomainId(string LoginUserDomainID)
        {
            dataSet.Reset();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(connectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[usp_getIdeaListByDomainId]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@loginUserDomainID", LoginUserDomainID ?? "");
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dataSet);
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                dataSet.Reset();
                throw exp;
            }
            return dataSet;
        }

        // Gettting Idea Details using RequestID
        public DataSet ToFetchIdeaForMoreByID(string RequestID)
        {
            dataSet.Reset();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(connectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[usp_getIdeaForbyId]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@Ideas4MoreDataId", RequestID ?? "");
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dataSet);
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                dataSet.Reset();
                throw exp;
            }
            return dataSet;
        }

        // Gettting Business Unit Details using BusinessUnitId
        public DataTable GetBusinessUnit(int BusinessUnitId)
        {
            dataTable.Reset();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(connectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[SP_GetBusinessUnit]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@BusinessUnitId", BusinessUnitId);
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dataTable);
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                dataTable.Reset();
                throw exp;
            }
            return dataTable;
        }

        // Saving data for suggestions
        public string SaveData(IdeaFor objIdeaFor)
        {
            string result = string.Empty;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(connectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[SP_InsertIdeasSuggestion]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@Ideas4MoreDataId", objIdeaFor.Ideas4MoreDataId);
                        sqlCmd.Parameters.AddWithValue("@UserIdentity", objIdeaFor.UserIdentity ?? "");
                        sqlCmd.Parameters.AddWithValue("@Purpose", objIdeaFor.Purpose ?? "");
                        sqlCmd.Parameters.AddWithValue("@TypeOfIdeaSuggestion", objIdeaFor.TypeOfIdeaSuggestion ?? "");
                        sqlCmd.Parameters.AddWithValue("@DedicatedTo", objIdeaFor.DedicatedTo ?? "");
                        sqlCmd.Parameters.AddWithValue("@BusinessUnitId", objIdeaFor.BusinessUnitId);
                        sqlCmd.Parameters.AddWithValue("@categorization", objIdeaFor.categorization);
                        sqlCmd.Parameters.AddWithValue("@Message", objIdeaFor.Message ?? "");
                        sqlCmd.Parameters.AddWithValue("@UserDomain", objIdeaFor.UserDomain ?? "");
                        sqlCmd.Parameters.AddWithValue("@Username", objIdeaFor.UserName ?? "");
                        sqlCmd.Parameters.AddWithValue("@UserEmail", objIdeaFor.UserEmail ?? "");
                        sqlCmd.Parameters.AddWithValue("@UserDepartment", objIdeaFor.UserDepartment ?? "");
                        objIdeaFor.Ideas4MoreDataId = Convert.ToInt32(sqlCmd.ExecuteScalar());
                        result = "success";
                    };
                }
            }
            catch (Exception exp)
            {
                exp.Message.ToString();
                result = "failed";
            }

            return result;
        }

        // Saving data for approval
        public string SaveapprovalData(IdeaFor objIdeaFor)
        {
            string result = string.Empty;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(connectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[SP_InsertIdeasApproval]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@Ideas4MoreDataId", objIdeaFor.Ideas4MoreDataId);
                        sqlCmd.Parameters.AddWithValue("@approvalStatus", objIdeaFor.ApprovalStatus ?? "");
                        sqlCmd.Parameters.AddWithValue("@approvalComments", objIdeaFor.Comment ?? "");
                        sqlCmd.Parameters.AddWithValue("@categorization", objIdeaFor.categorization);
                        sqlCmd.Parameters.AddWithValue("@UserDomain", objIdeaFor.UserDomain ?? "");
                        sqlCmd.ExecuteNonQuery();
                        result = "success";
                    };
                }
            }
            catch (Exception exp)
            {
                exp.Message.ToString();
                result = "failed";
            }

            return result;
        }

        // Sending Email
        public void SendEmail(IdeaFor objIdeaFor)
        {
            DataTable dtEmailNotification = getEmailDetails(objIdeaFor.Ideas4MoreDataId);
            if (dtEmailNotification.Rows.Count > 0)
            {
                MailMessage msg = new MailMessage();
                string fromAddress = ConfigurationManager.AppSettings["AppAlertMailID"].ToString(); // "application_alert@suzlon.com";
                msg.From = new MailAddress(fromAddress, "Digital Idea Box");
                string mailsubject = string.Empty, mailto = string.Empty;
                foreach (DataRow dr in dtEmailNotification.Rows)
                {
                    mailsubject = string.Empty;
                    mailto = string.Empty;

                    mailsubject = dr["MailSubject"].ToString();
                    mailsubject = mailsubject.Replace("#IdeaID#", objIdeaFor.Ideas4MoreDataId.ToString());

                    msg.To.Clear();
                    msg.CC.Clear();
                    msg.Bcc.Clear();
                    msg.Attachments.Clear();

                    string mailBody = dr["MailBody"].ToString();
                    mailBody = mailBody.Replace("#EmpName#", objIdeaFor.UserName);
                    mailBody = mailBody.Replace("#IdeaID#", objIdeaFor.Ideas4MoreDataId.ToString());
                    string mailTo = string.Empty;
                    mailTo = dr["EmailId"].ToString().Trim() ?? "";
                    if (string.IsNullOrEmpty(mailTo))
                        mailTo = objIdeaFor.UserEmail;
                    msg.To.Add(mailTo);
                    if (msg.To.Count > 0)
                    {
                        msg.Subject = mailsubject.Trim(); // Getting Subject Of Email;
                        msg.Body = mailBody.Trim();
                        var smtp = new SmtpClient();
                        {
                            smtp.Host = ConfigurationManager.AppSettings["SMTPClient"].ToString();
                            smtp.EnableSsl = true;
                            smtp.UseDefaultCredentials = false;
                        }
                        msg.IsBodyHtml = true;
                        ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                        smtp.Send(msg);
                        smtp.Dispose();
                    }
                }
            }
        }

        // Getting Email Details
        private DataTable getEmailDetails(int IdeaId)
        {
            dataTable.Reset();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(connectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[usp_getMailDetails]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@IdeaId", IdeaId);
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dataTable);
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                dataTable.Reset();
                throw exp;
            }
            return dataTable;
        }
    }
}
