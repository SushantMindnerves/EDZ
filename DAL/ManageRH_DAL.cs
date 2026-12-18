using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Entity;
using System.Reflection;

namespace DAL
{
   public class ManageRH_DAL: DODBInteractionBase
    {
        public DataSet GetRHComponentForGrade(EmployeeMaster objEmployeeMaster)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = null;
            try
            {
                string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));
                string Fyr = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;
                string Previous_Fyr = Convert.ToString(Convert.ToInt16(fyrYear) - 2) + "-" + Convert.ToString(Convert.ToInt16(fyrYear) - 1);
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[ER.GetRHComponentForGrade]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("Grade", objEmployeeMaster.Grade);
                cmd.Parameters.AddWithValue("EMPCode", objEmployeeMaster.EMPCode);
                cmd.Parameters.AddWithValue("FYR", Fyr);
                cmd.Parameters.AddWithValue("PreviousFYR", Previous_Fyr);
                cmd.Parameters.AddWithValue("EmpDOB", objEmployeeMaster.DOB == "" ? "" : Convert.ToDateTime(objEmployeeMaster.DOB).ToString("dd-MMM-yyyy"));
                sqMainConnection.Open();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds);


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
            return ds;
        }
        public DataSet InsertRHDeail(EMPRHDetailList objEMPRHDetailList, string EMPCode)
        {
            //string EmpRHDetailJson
            DataSet ds = new DataSet();
            SqlDataAdapter da = null;
            SqlTransaction sqlTrans = null;
            SqlCommand cmd = new SqlCommand();
            try
            {
                using (SqlConnection con = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    con.Open();
                    string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));
                    string Fyr = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;
                    
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    sqlTrans = con.BeginTransaction();
                    cmd.Transaction = sqlTrans;

                    cmd.CommandText = "[ER.DeleteEMPRhDetailNotSubmitted]";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("EMPCode", EMPCode);                    
                    cmd.Parameters.AddWithValue("FYR", Fyr);
                    cmd.ExecuteNonQuery();

                    #region Bulk Copy of Employee RH Detail


                    foreach (EMPRHDetail item in objEMPRHDetailList.lstEMPRHDetail)
                    {
                        item.FYR = Fyr;

                    }

                    foreach (EmpChildDetail item in objEMPRHDetailList.lstEMPChildDetail)
                    {
                        item.FYR = Fyr;
                    }

                    if (objEMPRHDetailList.lstEMPRHDetail.Count > 0)
                    {
                        DataTable dt = CreateDataTable(objEMPRHDetailList.lstEMPRHDetail);
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con, SqlBulkCopyOptions.Default, sqlTrans))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "[ER.EmpRHDetail]";

                            //[OPTIONAL]: Map the DataTable columns with that of the database table
                            sqlBulkCopy.ColumnMappings.Add("EMPCode", "EMPCode");
                            sqlBulkCopy.ColumnMappings.Add("RHCode", "RHCode");
                            sqlBulkCopy.ColumnMappings.Add("Amount", "Amount");
                            sqlBulkCopy.ColumnMappings.Add("OptedAmount", "OptedAmount");
                            sqlBulkCopy.ColumnMappings.Add("RemainingAmount", "RemainingAmount");
                            sqlBulkCopy.ColumnMappings.Add("FYR", "FYR");

                            sqlBulkCopy.WriteToServer(dt);

                        }                        
                    }

                    #endregion
                    #region Bulk Copy of Employee Child Detail
                    if (objEMPRHDetailList.lstEMPChildDetail.Count > 0)
                    {
                        DataTable dt1 = CreateDataTable(objEMPRHDetailList.lstEMPChildDetail);
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con, SqlBulkCopyOptions.Default, sqlTrans))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "[ER.EmpChildDetail]";

                            //[OPTIONAL]: Map the DataTable columns with that of the database table
                            sqlBulkCopy.ColumnMappings.Add("EMPCode", "EMPCode");
                            sqlBulkCopy.ColumnMappings.Add("ChildName", "ChildName");
                            sqlBulkCopy.ColumnMappings.Add("ChildGender", "ChildGender");
                            sqlBulkCopy.ColumnMappings.Add("ChildDOB", "ChildDOB");
                            sqlBulkCopy.ColumnMappings.Add("FYR", "FYR");
                            sqlBulkCopy.WriteToServer(dt1);
                        }
                        dt1 = null;
                    }
                    #endregion

                    cmd.CommandText = "[ER.InsertEMPRhDetail]";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("EMPCode", EMPCode);
                    cmd.Parameters.AddWithValue("IsCarLeaseOpted", objEMPRHDetailList.objEMPCarLeasedetail.IsCarLeaseOpted);
                    cmd.Parameters.AddWithValue("CCCapacityOwnedCar", objEMPRHDetailList.objEMPCarLeasedetail.CCCapacityOwnedCar);
                    cmd.Parameters.AddWithValue("FYR", Fyr);

                    // Modify by Manish Date 20-03-2019 
                    //cmd.Parameters.AddWithValue("ToatlMiscOptedAmount", objEMPRHDetailList.objEMPMiscAmountDetail.ToatlMiscOptedAmount);
                    //cmd.Parameters.AddWithValue("ToatlRemainingAmount", objEMPRHDetailList.objEMPMiscAmountDetail.RemainingMiscAmount);
                    //cmd.Parameters.AddWithValue("totalMiscAmount", objEMPRHDetailList.objEMPMiscAmountDetail.TotalMiscAmount);
                    //cmd.Parameters.AddWithValue("IsSubmit", 0);
                    da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    sqlTrans.Commit();
                    if (blnMainConnectionIsCreatedLocal)
                    {
                        // // Open connection.
                        sqMainConnection.Open();
                    }
                    else
                    {
                        if (CPMainConnectionProvider.IsTransactionPending)
                        {
                            cmd.Transaction = CPMainConnectionProvider.CurrentTransaction;
                        }
                    }
                }
                
              
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                throw ex;
            }
            finally
            {
                if (blnMainConnectionIsCreatedLocal)
                {
                    // // Close connection.
                    sqMainConnection.Close();
                }
                da.Dispose();
            }
            return ds;
        }
        public DataSet SubmitRHDeail(EMPRHDetailList objEMPRHDetailList, string EMPCode)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = null;
            SqlTransaction sqlTrans = null;
            SqlCommand cmd = new SqlCommand();
            try
            {
                using (SqlConnection con = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    con.Open();
                    string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));
                    string Fyr = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    sqlTrans = con.BeginTransaction();
                    cmd.Transaction = sqlTrans;

                    cmd.CommandText = "[ER.DeleteEMPRhDetailNotSubmitted]";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("EMPCode", EMPCode);
                    cmd.Parameters.AddWithValue("FYR", Fyr);
                    cmd.ExecuteNonQuery();

                    #region Bulk Copy of Employee RH Detail


                    foreach (EMPRHDetail item in objEMPRHDetailList.lstEMPRHDetail)
                    {
                        item.FYR = Fyr;
                        item.IsSubmit = true;
                        item.SubmitDate = DateTime.Now;

                    }
                    foreach (EmpChildDetail item in objEMPRHDetailList.lstEMPChildDetail)
                    {
                        item.FYR = Fyr;
                        item.IsSubmit = true;
                    }
                    if (objEMPRHDetailList.lstEMPRHDetail.Count > 0)
                    {
                        DataTable dt = CreateDataTable(objEMPRHDetailList.lstEMPRHDetail);
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con, SqlBulkCopyOptions.Default, sqlTrans))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "[ER.EmpRHDetail]";

                            //[OPTIONAL]: Map the DataTable columns with that of the database table
                            sqlBulkCopy.ColumnMappings.Add("EMPCode", "EMPCode");
                            sqlBulkCopy.ColumnMappings.Add("RHCode", "RHCode");
                            sqlBulkCopy.ColumnMappings.Add("Amount", "Amount");
                            sqlBulkCopy.ColumnMappings.Add("OptedAmount", "OptedAmount");
                            sqlBulkCopy.ColumnMappings.Add("RemainingAmount", "RemainingAmount");
                            sqlBulkCopy.ColumnMappings.Add("FYR", "FYR");
                            sqlBulkCopy.ColumnMappings.Add("IsSubmit", "IsSubmit");
                            sqlBulkCopy.ColumnMappings.Add("SubmitDate", "SubmitDate");
                            sqlBulkCopy.WriteToServer(dt);

                        }
                    }

                    #endregion
                    #region Bulk Copy of Employee Child Detail
                    if (objEMPRHDetailList.lstEMPChildDetail.Count > 0)
                    {
                        DataTable dt1 = CreateDataTable(objEMPRHDetailList.lstEMPChildDetail);
                        using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(con, SqlBulkCopyOptions.Default, sqlTrans))
                        {
                            //Set the database table name
                            sqlBulkCopy.DestinationTableName = "[ER.EmpChildDetail]";

                            //[OPTIONAL]: Map the DataTable columns with that of the database table
                            sqlBulkCopy.ColumnMappings.Add("EMPCode", "EMPCode");
                            sqlBulkCopy.ColumnMappings.Add("ChildName", "ChildName");
                            sqlBulkCopy.ColumnMappings.Add("ChildGender", "ChildGender");
                            sqlBulkCopy.ColumnMappings.Add("ChildDOB", "ChildDOB");
                            sqlBulkCopy.ColumnMappings.Add("FYR", "FYR");
                            sqlBulkCopy.ColumnMappings.Add("IsSubmit", "IsSubmit");
                            sqlBulkCopy.WriteToServer(dt1);
                        }
                        dt1 = null;
                    }
                    #endregion
                    #region Update Carlease detail
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[ER.updateCarLeaseData]";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("EMPCode", EMPCode);
                    cmd.Parameters.AddWithValue("FYR", Fyr);
                    cmd.ExecuteNonQuery();
                    #endregion
                    #region Update Miscellanious detail
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[ER.InsertEMPRhDetail]";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("EMPCode", EMPCode);
                    cmd.Parameters.AddWithValue("IsCarLeaseOpted", objEMPRHDetailList.objEMPCarLeasedetail.IsCarLeaseOpted);
                    cmd.Parameters.AddWithValue("CCCapacityOwnedCar", objEMPRHDetailList.objEMPCarLeasedetail.CCCapacityOwnedCar);
                    cmd.Parameters.AddWithValue("FYR", Fyr);

                    // Modify by Manish Date 20-03-2019 
                    //cmd.Parameters.AddWithValue("ToatlMiscOptedAmount", objEMPRHDetailList.objEMPMiscAmountDetail.ToatlMiscOptedAmount);
                    //cmd.Parameters.AddWithValue("ToatlRemainingAmount", objEMPRHDetailList.objEMPMiscAmountDetail.RemainingMiscAmount);
                    //cmd.Parameters.AddWithValue("totalMiscAmount", objEMPRHDetailList.objEMPMiscAmountDetail.TotalMiscAmount);
                    //cmd.Parameters.AddWithValue("IsSubmit", 1);
                    da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    #endregion
                    sqlTrans.Commit();
                    if (blnMainConnectionIsCreatedLocal)
                    {
                        // // Open connection.
                        sqMainConnection.Open();
                    }
                    else
                    {
                        if (CPMainConnectionProvider.IsTransactionPending)
                        {
                            cmd.Transaction = CPMainConnectionProvider.CurrentTransaction;
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                throw ex;
            }
            finally
            {
                if (blnMainConnectionIsCreatedLocal)
                {
                    // // Close connection.
                    sqMainConnection.Close();
                }
                da.Dispose();
            }
            return ds;
        }
        #region - CreateDataTable -
        public DataTable CreateDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            // TimeSheetPersistence TimeSheetPersistence = new TimeSheetPersistence(auditTrail);
            //TimeSheetPersistence.TimeSheetProjectMappingBulkUpload(dataTable);
            return dataTable;
        }
        #endregion


        public string InsertRHDeailNew(string EMPCode, string EmpRHDetailJson, string EmpChildDetailJson, string EMPCarLeaseJson,string OPType)
        {
            string sMessage = string.Empty;
            SqlTransaction sqlTrans = null;
            SqlCommand cmd = new SqlCommand();
            try
            {
                using (SqlConnection con = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    con.Open();
                    string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));
                    string Fyr = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    sqlTrans = con.BeginTransaction();
                    cmd.Transaction = sqlTrans;
                    cmd.CommandText = "[dbo].[ER.INSERTEmpRHDetailsJson]";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@JsonEmpRHDetailData", EmpRHDetailJson);
                    cmd.Parameters.AddWithValue("@JsonEmpChildDetailData", EmpChildDetailJson);
                    cmd.Parameters.AddWithValue("@JsonEmpCarLeasedetailData", EMPCarLeaseJson);
                    cmd.Parameters.AddWithValue("@EMPCode", EMPCode);
                    cmd.Parameters.AddWithValue("@FYR", Fyr);
                    cmd.Parameters.AddWithValue("@OPType", OPType);
                    cmd.ExecuteNonQuery();
                    sqlTrans.Commit();
                    if (blnMainConnectionIsCreatedLocal)
                    {
                        sqMainConnection.Open();
                    }
                    else
                    {
                        if (CPMainConnectionProvider.IsTransactionPending)
                        {
                            cmd.Transaction = CPMainConnectionProvider.CurrentTransaction;
                        }
                    }
                    sMessage = "success";
                }
            }
            catch (Exception ex)
            {
                sMessage = "fail";
                sqlTrans.Rollback();
                throw ex;
            }
            finally
            {
                if (blnMainConnectionIsCreatedLocal)
                {
                    // // Close connection.
                    sqMainConnection.Close();
                }
                
            }
            return sMessage;
        }


        public string SubmitRHDeailNew(string EMPCode, string EmpRHDetailJson, string EmpChildDetailJson, string EMPCarLeaseJson, string OPType)
        {
            string sMessage = string.Empty;
            SqlTransaction sqlTrans = null;
            SqlCommand cmd = new SqlCommand();
            try
            {
                using (SqlConnection con = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    con.Open();
                    string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));
                    string Fyr = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    sqlTrans = con.BeginTransaction();
                    cmd.Transaction = sqlTrans;
                    cmd.CommandText = "[dbo].[ER.INSERTEmpRHDetailsJson]";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@JsonEmpRHDetailData", EmpRHDetailJson);
                    cmd.Parameters.AddWithValue("@JsonEmpChildDetailData", EmpChildDetailJson);
                    cmd.Parameters.AddWithValue("@JsonEmpCarLeasedetailData", EMPCarLeaseJson);
                    cmd.Parameters.AddWithValue("@EMPCode", EMPCode);
                    cmd.Parameters.AddWithValue("@FYR", Fyr);
                    cmd.Parameters.AddWithValue("@OPType", OPType);
                    cmd.ExecuteNonQuery();
                    sqlTrans.Commit();
                    sMessage = "success";
                    #region Update Carlease detail
                    //cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.CommandText = "[ER.updateCarLeaseData]";
                    //cmd.Parameters.Clear();
                    //cmd.Parameters.AddWithValue("EMPCode", EMPCode);
                    //cmd.Parameters.AddWithValue("FYR", Fyr);
                    //cmd.ExecuteNonQuery();
                    #endregion

                    if (blnMainConnectionIsCreatedLocal)
                    {
                        sqMainConnection.Open();
                    }
                    else
                    {
                        if (CPMainConnectionProvider.IsTransactionPending)
                        {
                            cmd.Transaction = CPMainConnectionProvider.CurrentTransaction;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sMessage = "fail";
                sqlTrans.Rollback();
                throw ex;
            }
            finally
            {
                if (blnMainConnectionIsCreatedLocal)
                {
                    sqMainConnection.Close();
                }
            }
            return sMessage;
        }


        public DataSet GetEmployeeData(string EMPCode)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = null;
            SqlTransaction sqlTrans = null;
            SqlCommand cmd = new SqlCommand();
            try
            {
                using (SqlConnection con = new SqlConnection(sqMainConnection.ConnectionString))
                {
                    con.Open();
                    string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));
                    string Fyr = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con; 
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "[ER.GetEmployeeData]";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@EMPCode", EMPCode);
                    cmd.Parameters.AddWithValue("@FYR", Fyr);
                    da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    if(con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                throw ex;
            }
            finally
            {
                if (blnMainConnectionIsCreatedLocal)
                {
                    sqMainConnection.Close();
                }
                da.Dispose();
            }
            return ds;
        }
        public DataSet GetRHComponentForGradeReport(string EmpCode)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = null;
            try
            {
                string fyrYear = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));
                string Fyr = Convert.ToString(Convert.ToInt16(fyrYear) - 1) + "-" + fyrYear;
                string Previous_Fyr = Convert.ToString(Convert.ToInt16(fyrYear) - 2) + "-" + Convert.ToString(Convert.ToInt16(fyrYear) - 1);
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[ER.GetRHComponentForGradeReport]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.AddWithValue("EMPCode", EmpCode);
                cmd.Parameters.AddWithValue("FYR", Fyr);
                sqMainConnection.Open();
                da = new SqlDataAdapter(cmd);
                da.Fill(ds);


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
            return ds;
        }

        public string insertSalaryDeclarationLog(string FunctionName, string JsonDetails, string EMPCode)
        {
            string sMessage = string.Empty;
            try
            {
                sqMainConnection.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[dbo].[ER.InsertSalaryDeclarationLog]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqMainConnection;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@FunctionName", FunctionName);
                cmd.Parameters.AddWithValue("@JsonDetails", JsonDetails);
                cmd.Parameters.AddWithValue("@CreatedBy", EMPCode);
                cmd.ExecuteNonQuery();
                sqMainConnection.Close();
            }
            catch (Exception ex)
            {
                sMessage = "fail";
                throw ex;
            }
            finally
            {
                if (blnMainConnectionIsCreatedLocal)
                {
                    sqMainConnection.Close();
                }

            }
            return sMessage;
        }

    }
}
