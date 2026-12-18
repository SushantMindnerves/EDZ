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
    public class NoDuesCertificate_DAL
    {
        /// Connection string for database
        private string ndcConnectionString = string.Empty;
        private string connectionString = string.Empty;

        DataTable dt = new DataTable();

        public NoDuesCertificate_DAL()
        {
            connectionString = ConfigurationManager.AppSettings["SqlConnString"].ToString();
            ndcConnectionString = ConfigurationManager.AppSettings["SqlNDCConnString"].ToString();
        }

        // Getting No Dues Initiator List Usign Employee Code
        public DataTable GetNoDuesInitiatorList(string EmployeeCode, string RoleID)
        {
            dt.Reset();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ndcConnectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[usp_NDCInitiatorList]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode ?? "");
                        sqlCmd.Parameters.AddWithValue("@RoleID", RoleID ?? "");
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dt);
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                dt.Reset();
                throw exp;
            }
            return dt;
        }

        public DataTable GetNDCRole(string domainid)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ndcConnectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("usp_getndcrroleinfobydomainid", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@DomainID", domainid);
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dt);
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            return dt;
        }


        // Getting Details Of Initiator Clearance By Using NDCInitiatorID
        public DataTable GetInitiatorDetailsForClearance(int NDCInitiatorID)
        {
            dt.Reset();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ndcConnectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[usp_GETNDCInitiatorDataByNDCInitiatorID]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@NDCInitiatorID", NDCInitiatorID);
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dt);
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                dt.Reset();
                throw exp;
            }
            return dt;
        }

        // Submitting No Dues Initiator Details
        public int SubmitNDCInitiator(NDCInitiator objNDCInitiator)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ndcConnectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[usp_NDCInitiatorInsert_Update]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@NDCInitiatorID", objNDCInitiator.NDCInitiatorID);
                        sqlCmd.Parameters.AddWithValue("@EmployeeCode", objNDCInitiator.EmployeeCode ?? "");
                        sqlCmd.Parameters.AddWithValue("@EmployeeName", objNDCInitiator.EmployeeName ?? "");
                        sqlCmd.Parameters.AddWithValue("@EmailID", objNDCInitiator.EmailID ?? "");
                        sqlCmd.Parameters.AddWithValue("@PersonnelArea", objNDCInitiator.PersonnelArea ?? "");
                        sqlCmd.Parameters.AddWithValue("@Location", objNDCInitiator.Location ?? "");
                        sqlCmd.Parameters.AddWithValue("@EmployeeGroup", objNDCInitiator.EmployeeGroup ?? "");
                        sqlCmd.Parameters.AddWithValue("@EmployeeSubGroup", objNDCInitiator.EmployeeSubGroup ?? "");
                        sqlCmd.Parameters.AddWithValue("@Designation", objNDCInitiator.Designation ?? "");
                        sqlCmd.Parameters.AddWithValue("@DateOfJoining", objNDCInitiator.DateOfJoining);
                        sqlCmd.Parameters.AddWithValue("@LastDayOfWorking", objNDCInitiator.LastWorkingDay);
                        sqlCmd.Parameters.AddWithValue("@Department", objNDCInitiator.Department ?? "");
                        sqlCmd.Parameters.AddWithValue("@InitiatorStatus", objNDCInitiator.InitiatorStatus ?? "");
                        sqlCmd.Parameters.AddWithValue("@Remark", objNDCInitiator.Remark ?? "");
                        sqlCmd.Parameters.AddWithValue("@IsActive", objNDCInitiator.IsActive ?? "");
                        iResult = Convert.ToInt32(sqlCmd.ExecuteScalar());
                        if (objNDCInitiator.NDCInitiatorID == 0)
                            sendInitiatorMail(iResult, objNDCInitiator.EmployeeName ?? "");

                    };
                }
            }
            catch (Exception exp)
            {
                iResult = 0;
                throw exp;
            }

            return iResult;
        }

        private void sendInitiatorMail(int iResult, string EmployeeName)
        {
            DataTable dtEmailNotification = GetNDCalertNotification(iResult);
            if (dtEmailNotification.Rows.Count > 0)
            {
                var data = dtEmailNotification.Rows[0];
                MailMessage msg = new MailMessage();
                string fromAddress = ConfigurationManager.AppSettings["AppAlertMailID"].ToString();//"application_alert@suzlon.com";
                msg.From = new MailAddress(fromAddress, "NDC");
                msg.To.Clear();
                msg.CC.Clear();
                msg.Bcc.Clear();
                msg.Attachments.Clear();
                var emailTo = data["ToEmailID"].ToString().Split(',');
                foreach (var item in emailTo)
                {
                    if (!string.IsNullOrEmpty(item.ToString().Trim()))
                    {
                        msg.To.Add(item.ToString().Trim());
                    }
                }

                if (msg.To.Count > 0)
                {
                    msg.CC.Add("mandar.mindnerves@suzlon.com");
                    msg.Subject = "No Dues Certificate";// + MKT_GROUP_NAME.ToString();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("Dear Team,");
                    sb.Append("<br /><br />This is to inform new request raised from " + EmployeeName + " for NO DUE CERTIFICATE.");
                    sb.Append("<br /><br />To response this required <a href='" + ConfigurationManager.AppSettings["AplicationURL"] + "/NoDuesClearance.aspx?id=" + iResult.ToString() + "'>Click Here</a>.");
                    sb.Append("<br /><br />Thanks & Regards.");
                    sb.Append("<br />" + EmployeeName + "");
                    sb.Append("<br /><br /><b>Note:</b> This is a system-generated e-mail. Please <b>DO NOT</b> reply to it.");

                    msg.Body = sb.ToString();
                    // msg.Attachments.Add(new Attachment(@"" + p_strPath));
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

        // Getting Email Notification Details Using NDCInitiatorID
        public DataTable GetNDCalertNotification(int NDCInitiatorID)
        {
            dt.Reset();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ndcConnectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[usp_getNDCalertnotification]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@NDCInitiatorID", NDCInitiatorID);
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dt);
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                dt.Reset();
                throw exp;
            }
            return dt;
        }


        // Submitting No Dues Clearance Details
        public int SubmitNDCClearance(NDCClearance objNDClearance)
        {
            int iResult = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ndcConnectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[usp_NDCClearance_Update]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;

                        // NDCInitiatorID
                        sqlCmd.Parameters.AddWithValue("@NDCInitiatorID", objNDClearance.NDCInitiatorID);

                        // Direct Reportees
                        sqlCmd.Parameters.AddWithValue("@DirectReporteesEmployeeCode", objNDClearance.DirectReporteesEmployeeCode ?? "");
                        sqlCmd.Parameters.AddWithValue("@DirectReporteesEmployeeName", objNDClearance.DirectReporteesEmployeeName ?? "");

                        // Site Or Factory Accounts
                        sqlCmd.Parameters.AddWithValue("@SFASalaryTravelAdvance", objNDClearance.SFASalaryTravelAdvance ?? "");
                        sqlCmd.Parameters.AddWithValue("@SFASalaryTravelAdvanceAmount", objNDClearance.SFASalaryTravelAdvanceAmount);
                        sqlCmd.Parameters.AddWithValue("@SFASalaryTravelAdvanceName", objNDClearance.SFASalaryTravelAdvanceName ?? "");

                        sqlCmd.Parameters.AddWithValue("@SFAOpenUnsettledPOAdvances", objNDClearance.SFAOpenUnsettledPOAdvances ?? "");
                        sqlCmd.Parameters.AddWithValue("@SFAOpenUnsettledPOAdvancesAmount", objNDClearance.SFAOpenUnsettledPOAdvancesAmount);
                        sqlCmd.Parameters.AddWithValue("@SFAOpenUnsettledPOAdvancesName", objNDClearance.SFAOpenUnsettledPOAdvancesName ?? "");

                        // Corporate Administration
                        sqlCmd.Parameters.AddWithValue("@CorpAdmVehicle", objNDClearance.CorpAdmVehicle ?? "");
                        sqlCmd.Parameters.AddWithValue("@CorpAdmVehicleAmount", objNDClearance.CorpAdmVehicleAmount);
                        sqlCmd.Parameters.AddWithValue("@CorpAdmVehicleName", objNDClearance.CorpAdmVehicleName ?? "");

                        sqlCmd.Parameters.AddWithValue("@CorpAdmResidentialFacilities", objNDClearance.CorpAdmResidentialFacilities ?? "");
                        sqlCmd.Parameters.AddWithValue("@CorpAdmResidentialFacilitiesAmount", objNDClearance.CorpAdmResidentialFacilitiesAmount);
                        sqlCmd.Parameters.AddWithValue("@CorpAdmResidentialFacilitiesName", objNDClearance.CorpAdmResidentialFacilitiesName ?? "");

                        sqlCmd.Parameters.AddWithValue("@CorpAdmTelephoneMobile", objNDClearance.CorpAdmTelephoneMobile ?? "");
                        sqlCmd.Parameters.AddWithValue("@CorpAdmTelephoneMobileAmount", objNDClearance.CorpAdmTelephoneMobileAmount);
                        sqlCmd.Parameters.AddWithValue("@CorpAdmTelephoneMobileName", objNDClearance.CorpAdmTelephoneMobileName ?? "");

                        sqlCmd.Parameters.AddWithValue("@CorpAdmStationary", objNDClearance.CorpAdmStationary ?? "");
                        sqlCmd.Parameters.AddWithValue("@CorpAdmStationaryAmount", objNDClearance.CorpAdmStationaryAmount);
                        sqlCmd.Parameters.AddWithValue("@CorpAdmStationaryName", objNDClearance.CorpAdmStationaryName ?? "");

                        // CTD
                        sqlCmd.Parameters.AddWithValue("@CTDVisaCorporateCreditCard", objNDClearance.CTDVisaCorporateCreditCard ?? "");
                        sqlCmd.Parameters.AddWithValue("@CTDVisaCorporateCreditCardAmount", objNDClearance.CTDVisaCorporateCreditCardAmount);
                        sqlCmd.Parameters.AddWithValue("@CTDVisaCorporateCreditCardName", objNDClearance.CTDVisaCorporateCreditCardName ?? "");

                        sqlCmd.Parameters.AddWithValue("@CTDTravelClearance", objNDClearance.CTDTravelClearance ?? "");
                        sqlCmd.Parameters.AddWithValue("@CTDTravelClearanceAmount", objNDClearance.CTDTravelClearanceAmount);
                        sqlCmd.Parameters.AddWithValue("@CTDTravelClearanceName", objNDClearance.CTDTravelClearanceName ?? "");

                        // Corporate HR
                        sqlCmd.Parameters.AddWithValue("@CHBiometricPunchIDCard", objNDClearance.CHBiometricPunchIDCard ?? "");
                        sqlCmd.Parameters.AddWithValue("@CHBiometricPunchIDCardAmount", objNDClearance.CHBiometricPunchIDCardAmount);
                        sqlCmd.Parameters.AddWithValue("@CHBiometricPunchIDCardName", objNDClearance.CHBiometricPunchIDCardName ?? "");


                        // Corporate Accounts
                        sqlCmd.Parameters.AddWithValue("@CorpAccSalaryTravelAdvanceLoan", objNDClearance.CorpAccSalaryTravelAdvanceLoan ?? "");
                        sqlCmd.Parameters.AddWithValue("@CorpAccSalaryTravelAdvanceLoanAmount", objNDClearance.CorpAccSalaryTravelAdvanceLoanAmount);
                        sqlCmd.Parameters.AddWithValue("@CorpAccSalaryTravelAdvanceLoanName", objNDClearance.CorpAccSalaryTravelAdvanceLoanName ?? "");

                        sqlCmd.Parameters.AddWithValue("@CorpAccActualInvestProofForITax", objNDClearance.CorpAccActualInvestProofForITax ?? "");
                        sqlCmd.Parameters.AddWithValue("@CorpAccActualInvestProofForITaxAmount", objNDClearance.CorpAccActualInvestProofForITaxAmount);
                        sqlCmd.Parameters.AddWithValue("@CorpAccActualInvestProofForITaxName", objNDClearance.CorpAccActualInvestProofForITaxName ?? "");

                        sqlCmd.Parameters.AddWithValue("@CorpAccReimbPayableTaxable", objNDClearance.CorpAccReimbPayableTaxable ?? "");
                        sqlCmd.Parameters.AddWithValue("@CorpAccReimbPayableTaxableAmount", objNDClearance.CorpAccReimbPayableTaxableAmount);
                        sqlCmd.Parameters.AddWithValue("@CorpAccReimbPayableTaxableName", objNDClearance.CorpAccReimbPayableTaxableName ?? "");

                        sqlCmd.Parameters.AddWithValue("@CorpAccReimbPayableNonTaxable", objNDClearance.CorpAccReimbPayableNonTaxable ?? "");
                        sqlCmd.Parameters.AddWithValue("@CorpAccReimbPayableNonTaxableAmount", objNDClearance.CorpAccReimbPayableNonTaxableAmount);
                        sqlCmd.Parameters.AddWithValue("@CorpAccReimbPayableNonTaxableName", objNDClearance.CorpAccReimbPayableNonTaxableName ?? "");

                        sqlCmd.Parameters.AddWithValue("@CorpAccOpenUnsettledPOAdvances", objNDClearance.CorpAccOpenUnsettledPOAdvances ?? "");
                        sqlCmd.Parameters.AddWithValue("@CorpAccOpenUnsettledPOAdvancesAmount", objNDClearance.CorpAccOpenUnsettledPOAdvancesAmount);
                        sqlCmd.Parameters.AddWithValue("@CorpAccOpenUnsettledPOAdvancesName", objNDClearance.CorpAccOpenUnsettledPOAdvancesName ?? "");

                        // CLC
                        sqlCmd.Parameters.AddWithValue("@CLCCdBooks", objNDClearance.CLCCdBooks ?? "");
                        sqlCmd.Parameters.AddWithValue("@CLCCdBooksAmount", objNDClearance.CLCCdBooksAmount);
                        sqlCmd.Parameters.AddWithValue("@CLCCdBooksName", objNDClearance.CLCCdBooksName ?? "");

                        // Return Of IT Assets
                        sqlCmd.Parameters.AddWithValue("@ROITAssDesktopLaptopWorkStation", objNDClearance.ROITAssDesktopLaptopWorkStation ?? "");
                        sqlCmd.Parameters.AddWithValue("@ROITAssDesktopLaptopWorkStationAmount", objNDClearance.ROITAssDesktopLaptopWorkStationAmount);
                        sqlCmd.Parameters.AddWithValue("@ROITAssDesktopLaptopWorkStationName", objNDClearance.ROITAssDesktopLaptopWorkStationName ?? "");

                        sqlCmd.Parameters.AddWithValue("@ROITAssPenDriveCameraBlackberry", objNDClearance.ROITAssPenDriveCameraBlackberry ?? "");
                        sqlCmd.Parameters.AddWithValue("@ROITAssPenDriveCameraBlackberryAmount", objNDClearance.ROITAssPenDriveCameraBlackberryAmount);
                        sqlCmd.Parameters.AddWithValue("@ROITAssPenDriveCameraBlackberryName", objNDClearance.ROITAssPenDriveCameraBlackberryName ?? "");

                        // De - Activation Of IDs & Access
                        sqlCmd.Parameters.AddWithValue("@DAOIDAccessDomainEmailMobile", objNDClearance.DAOIDAccessDomainEmailMobile ?? "");
                        sqlCmd.Parameters.AddWithValue("@DAOIDAccessDomainEmailMobileAmount", objNDClearance.DAOIDAccessDomainEmailMobileAmount);
                        sqlCmd.Parameters.AddWithValue("@DAOIDAccessDomainEmailMobileName", objNDClearance.DAOIDAccessDomainEmailMobileName ?? "");

                        sqlCmd.Parameters.AddWithValue("@DAOIDAccessSAPPortalDashBoardOtherApplications", objNDClearance.DAOIDAccessSAPPortalDashBoardOtherApplications ?? "");
                        sqlCmd.Parameters.AddWithValue("@DAOIDAccessSAPPortalDashBoardOtherApplicationsAmount", objNDClearance.DAOIDAccessSAPPortalDashBoardOtherApplicationsAmount);
                        sqlCmd.Parameters.AddWithValue("@DAOIDAccessSAPPortalDashBoardOtherApplicationsName", objNDClearance.DAOIDAccessSAPPortalDashBoardOtherApplicationsName ?? "");

                        sqlCmd.Parameters.AddWithValue("@DAOIDAccessTelephone", objNDClearance.DAOIDAccessTelephone ?? "");
                        sqlCmd.Parameters.AddWithValue("@DAOIDAccessTelephoneAmount", objNDClearance.DAOIDAccessTelephoneAmount);
                        sqlCmd.Parameters.AddWithValue("@DAOIDAccessTelephoneName", objNDClearance.DAOIDAccessTelephoneName ?? "");

                        // Infosec Clearance
                        sqlCmd.Parameters.AddWithValue("@InfosecClearance", objNDClearance.InfosecClearance ?? "");
                        sqlCmd.Parameters.AddWithValue("@InfosecClearanceAmount", objNDClearance.InfosecClearanceAmount);
                        sqlCmd.Parameters.AddWithValue("@InfosecClearanceName", objNDClearance.InfosecClearanceName ?? "");

                        iResult = sqlCmd.ExecuteNonQuery();
                    };
                }
            }
            catch (Exception exp)
            {
                iResult = 0;
                throw exp;
            }

            return iResult;
        }

        // Checking Login User Is Clearancer Or Not
        public bool GetLoginUserHaveClearanceAuthority(string DomainID)
        {
            bool result = false;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ndcConnectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[usp_NDCLoginUserHaveClearanceAuthority]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@DomainID", DomainID);
                        result = Convert.ToBoolean(sqlCmd.ExecuteScalar());
                    };
                }
            }
            catch (Exception exp)
            {
                result = false;
                throw exp;
            }

            return result;
        }

        // Getting Employee Reporting Line Using DomainID
        public DataTable GetEmployeeReportingLine(string domainid)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(connectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[GetReportingLine]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@empCode", domainid);
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dt);
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            return dt;
        }


        // Getting Grade of employee using DomainID
        public string GetGradeUsingDomainId(string DomainId)
        {
            string result = string.Empty;
            DataTable dt = new DataTable();
            dt.Clear();
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(connectionString))
                {
                    using (SqlCommand sqlCmd = new SqlCommand("[GetEmployeeBasic]", sqlConn))
                    {
                        sqlConn.Close();
                        sqlConn.Open();
                        sqlCmd.CommandType = CommandType.StoredProcedure;
                        sqlCmd.Parameters.AddWithValue("@empCode", "");
                        sqlCmd.Parameters.AddWithValue("@emailId", "");
                        sqlCmd.Parameters.AddWithValue("@domainId", DomainId);
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlCmd))
                        {
                            da.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                result = dt.Rows[0]["EmpGrade"].ToString() ?? "";
                            }
                        }
                    };
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            return result;
        }

    }
}
