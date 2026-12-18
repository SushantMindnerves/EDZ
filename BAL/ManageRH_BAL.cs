using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using DAL;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Globalization;
using Newtonsoft.Json;

namespace BAL
{
    public class ManageRH_BAL
    {
        public EMPRHDetailList GetRHComponentForGrade(EmployeeMaster objEmployeeMaster)
        {
            EMPRHDetailList objEMPRHDetailList = null;
            try
            {
                ManageRH_DAL objManageRH_DAL = new ManageRH_DAL();
                DataSet result = objManageRH_DAL.GetRHComponentForGrade(objEmployeeMaster);
                objEMPRHDetailList = new EMPRHDetailList();
                objEMPRHDetailList.lstEMPRHDetail = new List<EMPRHDetail>();
                objEMPRHDetailList.lstMainComponent = new List<MainComponentMaster>();
                objEMPRHDetailList.objEMPMiscAmountDetail = new EMPMiscAmountDetail();
                objEMPRHDetailList.lstEMPChildDetail = new List<EmpChildDetail>();
                if (result != null && result.Tables[0].Rows.Count > 0)
                {
                   
                    foreach (DataRow row in result.Tables[0].Rows)
                    {
                        //EMPRHDetail objEMPRHDetail = new EMPRHDetail()
                        //{
                        //    EMPCode= (row["EMPCode"]==DBNull.Value?string.Empty:Convert.ToString(row["EMPCode"])),
                        //    Amount=(row["Amount"]==DBNull.Value?0:Convert.ToDouble(row["Amount"])),
                        //    OptedAmount = (row["OptedAmount"]==DBNull.Value?0:Convert.ToDouble(row["OptedAmount"])),
                        //    RemainingAmount = (row["RemainingAmount"]==DBNull.Value?0:Convert.ToDouble(row["RemainingAmount"])),
                        //    RHCode = (row["RHCode"]==DBNull.Value?0:Convert.ToInt32(row["RHCode"])),
                        //    RHDesc = (row["RHDesc"]==DBNull.Value?string.Empty:Convert.ToString(row["RHDesc"])),
                        //    IsCarLease = (row["IsCarLease"]==DBNull.Value?false:Convert.ToBoolean(row["IsCarLease"])),
                        //    IsFixed = (row["IsFixed"]==DBNull.Value?false:Convert.ToBoolean(row["IsFixed"])),
                        //    MainComponent= (row["MainComponent"]==DBNull.Value?string.Empty:Convert.ToString(row["MainComponent"])),
                        //    IsSubmit= (row["IsSubmit"] == DBNull.Value ? false : Convert.ToBoolean(row["IsSubmit"])),
                        //    CreatedDate= (row["CreatedDate"] == DBNull.Value ? DateTime.MinValue.ToString() : Convert.ToString(row["CreatedDate"])),
                        //    SubmitDate= (row["SubmitDate"] == DBNull.Value ? (DateTime?)null  : Convert.ToDateTime(row["SubmitDate"])),
                        //};
                         
                        // Modify By Manish Date 20-03-2019

                        if(!objEmployeeMaster.Emplocation.Trim().Equals("Offices", StringComparison.OrdinalIgnoreCase) && Convert.ToInt32(row["RHCode"]) == 3) {
                            continue;
                        }
                     
                        EMPRHDetail objEMPRHDetail = new EMPRHDetail();

                        objEMPRHDetail.EMPCode = (row["EMPCode"] == DBNull.Value ? string.Empty : Convert.ToString(row["EMPCode"]));
                        if ((Convert.ToInt32(row["RHCode"]) == 10 || Convert.ToInt32(row["RHCode"]) == 11) && (row["OptedAmount"] == null || row["OptedAmount"].ToString() == ""))
                        {
                            objEMPRHDetail.OptedAmount = "0";
                        }
                        else
                        {
                            //objEMPRHDetail.OptedAmount = (row["OptedAmount"] == DBNull.Value ? 0 : Convert.ToDouble(row["OptedAmount"]));
                            objEMPRHDetail.OptedAmount = (row["OptedAmount"] == null || row["OptedAmount"].ToString() == "" ? (string)"" : row["OptedAmount"].ToString());
                        }
                        if (Convert.ToInt32(row["RHCode"]) == 7)
                        {
                            objEMPRHDetail.Amount = Math.Round(Convert.ToDouble(objEmployeeMaster.BasicSalary) == 0 ? 0 : Convert.ToDouble(objEmployeeMaster.BasicSalary) / 12);
                            objEMPRHDetail.RemainingAmount = Math.Round(row["OptedAmount"] == null || row["OptedAmount"].ToString() == "" ? objEMPRHDetail.Amount : objEMPRHDetail.Amount - Convert.ToDouble(row["OptedAmount"]));
                            //objEMPRHDetail.IsSubmit = objEMPRHDetail.Amount - Convert.ToDouble(objEMPRHDetail.OptedAmount == "" ? "0" : objEMPRHDetail.OptedAmount) > 0 ? Convert.ToBoolean(0) : Convert.ToBoolean(row["IsSubmit"]);
                        }
                        else if (Convert.ToInt32(row["RHCode"]) == 12)
                        {
                            objEMPRHDetail.Amount = Math.Round(Convert.ToDouble(objEmployeeMaster.BasicSalary) == 0 ? 0 : Convert.ToDouble(objEmployeeMaster.BasicSalary) * 10 / 100);
                            objEMPRHDetail.RemainingAmount = Math.Round(row["OptedAmount"] == null || row["OptedAmount"].ToString() == "" ? objEMPRHDetail.Amount : objEMPRHDetail.Amount - Convert.ToDouble(row["OptedAmount"]));
                            //objEMPRHDetail.IsSubmit = objEMPRHDetail.Amount - Convert.ToDouble(objEMPRHDetail.OptedAmount == "" ? "0" : objEMPRHDetail.OptedAmount) > 0 ? Convert.ToBoolean(0) : Convert.ToBoolean(row["IsSubmit"]);
                        }
                        else
                        {
                            objEMPRHDetail.Amount = (row["Amount"] == DBNull.Value ? 0 : Convert.ToDouble(row["Amount"]));
                            objEMPRHDetail.RemainingAmount = (row["RemainingAmount"] == DBNull.Value ? 0 : Convert.ToDouble(row["RemainingAmount"]));
                            //objEMPRHDetail.IsSubmit = (row["IsSubmit"] == DBNull.Value ? false : Convert.ToBoolean(row["IsSubmit"]));
                        }


                        objEMPRHDetail.IsSubmit = (row["IsSubmit"] == DBNull.Value ? false : Convert.ToBoolean(row["IsSubmit"]));
                        objEMPRHDetail.RHCode = (row["RHCode"] == DBNull.Value ? 0 : Convert.ToInt32(row["RHCode"]));
                        objEMPRHDetail.RHDesc = (row["RHDesc"] == DBNull.Value ? string.Empty : Convert.ToString(row["RHDesc"]));
                        objEMPRHDetail.IsCarLease = (row["IsCarLease"] == DBNull.Value ? false : Convert.ToBoolean(row["IsCarLease"]));
                        objEMPRHDetail.IsFixed = (row["IsFixed"] == DBNull.Value ? false : Convert.ToBoolean(row["IsFixed"]));
                        objEMPRHDetail.MainComponent = (row["MainComponent"] == DBNull.Value ? string.Empty : Convert.ToString(row["MainComponent"]));
                        
                        objEMPRHDetail.CreatedDate = (row["CreatedDate"] == DBNull.Value ? DateTime.MinValue.ToString() : Convert.ToString(row["CreatedDate"]));
                        objEMPRHDetail.SubmitDate = (row["SubmitDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["SubmitDate"]));
                        objEMPRHDetail.Previous_OptedAmount = (row["PREV_OptedAmount"] == DBNull.Value ? 0 : Convert.ToDouble(row["PREV_OptedAmount"]));
                        if((Convert.ToInt32(row["RHCode"]) == 10 || Convert.ToInt32(row["RHCode"]) == 11 || Convert.ToInt32(row["RHCode"]) == 12 || Convert.ToInt32(row["RHCode"]) == 15) && Convert.ToInt32(row["ITDPlan"]) == 2)
                        {
                            objEMPRHDetail.IsITDPlanB = false;
                        }
                        else if(Convert.ToInt32(row["ITDPlan"]) == 2)
                        {
                            objEMPRHDetail.IsITDPlanB = true;
                        }
                        else
                        {
                            objEMPRHDetail.IsITDPlanB = false;
                        }
                        


                        objEMPRHDetailList.lstEMPRHDetail.Add(objEMPRHDetail);
                    }
                }
                if (result != null && result.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow row in result.Tables[1].Rows)
                    {
                        MainComponentMaster objMainComponentMaster = new MainComponentMaster()
                        {
                            MainComponentId = Convert.ToInt64(row["MainComponentId"]),
                            Description = Convert.ToString(row["Description"]),
                            
                        };
                        objEMPRHDetailList.lstMainComponent.Add(objMainComponentMaster);
                    }
                }
                if (result != null && result.Tables[2].Rows.Count > 0)
                {
                    EMPMiscAmountDetail objEMPMiscAmountDetail = new EMPMiscAmountDetail()
                    {
                        //EMPCode = Convert.ToString(result.Tables[2].Rows[0]["EMPCode"]),
                        //TotalMiscAmount= Convert.ToDouble(result.Tables[2].Rows[0]["TotalMiscAmount"]),
                        //ToatlMiscOptedAmount = Convert.ToDouble(result.Tables[2].Rows[0]["ToatlMiscOptedAmount"]),
                        //RemainingMiscAmount = Convert.ToDouble(result.Tables[2].Rows[0]["RemainingMiscAmount"]),
                        CarLeaseAmount = Convert.ToString(result.Tables[2].Rows[0]["CarLeaseAmount"]),
                    };
                    objEMPRHDetailList.objEMPMiscAmountDetail = objEMPMiscAmountDetail;
                }
                if (result != null && result.Tables[4].Rows.Count > 0)
                {
                    foreach (DataRow row in result.Tables[4].Rows)
                    {
                        EmpChildDetail objEmpChildDetail = new EmpChildDetail()
                        {
                            EMPCode = Convert.ToString(row["EMPCode"]),
                            ChildName = Convert.ToString(row["ChildName"]),
                            ChildGender = Convert.ToString(row["ChildGender"]),
                            ChildDOB = Convert.ToString(row["ChildDOB"]),
                            ID = (row["ID"] == null || Convert.ToString(row["ID"]) == "") ? 0 : Convert.ToInt64(row["ID"]),

                        };
                        objEMPRHDetailList.lstEMPChildDetail.Add(objEmpChildDetail);
                    }
                }
                //Added for Salary Declaration Log by Prashant vinode on 01 Oct 2024
                string jsonDetails = "";
                jsonDetails = JsonConvert.SerializeObject(objEMPRHDetailList);
                objManageRH_DAL.insertSalaryDeclarationLog("GetDataAfterFilteredData", jsonDetails, objEmployeeMaster.EMPCode);
                //End
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return objEMPRHDetailList;
        }
        public int InsertRHDetail(EMPRHDetailList objEMPRHDetailList, string EMPCode)
        {
            int response = 0;        
            try
            {
                ManageRH_DAL objManageRH_DAL = new ManageRH_DAL();
                DataSet result = objManageRH_DAL.InsertRHDeail(objEMPRHDetailList, EMPCode);               
                if (result != null && result.Tables[0].Rows.Count > 0)
                {
                    response = 1;                   
                }
                else
                {
                    response = 0;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return response;
        }

        public DataSet SubmitRHDetail(EMPRHDetailList objEMPRHDetailList, string EMPCode)
        {
            //int response = 0;
            DataSet result = null;
            try
            {
                ManageRH_DAL objManageRH_DAL = new ManageRH_DAL();
                result = new DataSet();
                result = objManageRH_DAL.SubmitRHDeail(objEMPRHDetailList, EMPCode);
                //if (result != null && result.Tables[0].Rows.Count > 0)
                //{
                //    response = 1;
                //    Thread T1 = new Thread(delegate ()
                //    {
                //        SendMail(result);                        
                //    });
                //    T1.IsBackground = true;
                //    T1.Start();
                //}
                //else
                //{
                //    response = 0;
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
        protected void SendMail(DataSet result)
        {
            string fyrYearEnd = (DateTime.Now.Month >= 4 ? DateTime.Now.AddYears(1).ToString("yy") : DateTime.Now.ToString("yy"));
            string fyrYearStart= Convert.ToString(Convert.ToInt16(fyrYearEnd) - 1);
            string FYRFromMonth = DateTime.Now.ToString("MMM", CultureInfo.InvariantCulture) + "-" + fyrYearStart;
            string FYRToMonth = "Mar-" + fyrYearEnd;

            string Body = "<html><body> Dear " + result.Tables[0].Rows[0]["EmpName"].ToString() + ",<br><br>Below are your Re-imbursement Details which you have declared:<br /><br />";
            Body += "<table style='background-color:#FCD5C2;'>";
            Body += "<tr><td align='center'>Reimbursement</td><td>Tax Exempt Amount</td></tr>";
            foreach (DataRow row in result.Tables[0].Rows)
            {
                Body += "<tr><td align='left'>" + row["RHDesc"].ToString() + "</td><td align='center'>" + row["OptedAmount"].ToString() + "</td></tr>";
            }
            Body += "</table></body></html>";
            //Body += "<br><br><b>I hereby affirm, acknowledge and accept that I shall not hold company responsible for any kind of alternative reimbursement whether in cash or kind and take the complete ownership/ responsible for my authorization.</b>";
            //Body += "<br><br>Regards,<br> HR SSC<br><br>This is a system generated mail. Please do not reply.";
            Mail objMail = new Mail()
            {
                Subject = "Re-imbursement Details",
                To = result.Tables[0].Rows[0]["EmailID"].ToString(),
                Body = Body
            };

            Utility.SendEmail(objMail);
        }


        public int InsertRHDetailNew(string EMPCode, string EmpRHDetailJson, string EmpChildDetailJson, string EMPCarLeaseJson,string OPType)
        {
            int response = 0;
            try
            {
                ManageRH_DAL objManageRH_DAL = new ManageRH_DAL();
                string sMessage = objManageRH_DAL.InsertRHDeailNew(EMPCode, EmpRHDetailJson, EmpChildDetailJson, EMPCarLeaseJson,OPType);
                if (sMessage != null && sMessage == "success")
                {
                    response = 1;
                }
                else
                {
                    response = 0;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return response;
        }


        public string SubmitRHDetailNew(string EMPCode, string EmpRHDetailJson, string EmpChildDetailJson, string EMPCarLeaseJson, string OPType)
        {
            string sMessage = string.Empty;
            
            try
            {
                ManageRH_DAL objManageRH_DAL = new ManageRH_DAL();

                sMessage = objManageRH_DAL.SubmitRHDeailNew(EMPCode, EmpRHDetailJson, EmpChildDetailJson, EMPCarLeaseJson, OPType);
                //Added for Salary Declaration Log by Prashant vinode on 01 Oct 2024                         
                objManageRH_DAL.insertSalaryDeclarationLog("InsertData", EmpRHDetailJson + "-" + EmpChildDetailJson + "-" + EMPCarLeaseJson, EMPCode);
                //End

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return sMessage;
        }


        public DataSet GetEmployeeData(string EMPCode)
        {
            DataSet result = null;
            try
            {
                ManageRH_DAL objManageRH_DAL = new ManageRH_DAL();
                result = objManageRH_DAL.GetEmployeeData(EMPCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
        // ADDED By Manish Date 11-07-2019
        public EMPRHDetailList GetRHComponentForGradeReport(string EmpCode)
        {
            EMPRHDetailList objEMPRHDetailList = null;
            try
            {
                ManageRH_DAL objManageRH_DAL = new ManageRH_DAL();
                DataSet result = objManageRH_DAL.GetRHComponentForGradeReport(EmpCode);
                objEMPRHDetailList = new EMPRHDetailList();
                objEMPRHDetailList.lstEMPRHDetail = new List<EMPRHDetail>();
                if (result != null && result.Tables[0].Rows.Count > 0)
                {

                    foreach (DataRow row in result.Tables[0].Rows)
                    {
                        EMPRHDetail objEMPRHDetail = new EMPRHDetail()
                        {
                            EMPCode = (row["EMPCode"] == DBNull.Value ? string.Empty : Convert.ToString(row["EMPCode"])),
                            Amount = (row["Amount"] == DBNull.Value ? 0 : Convert.ToDouble(row["Amount"])),
                            OptedAmount = (row["OptedAmount"] == DBNull.Value ? 0 : Convert.ToDouble(row["OptedAmount"])).ToString(),
                            RemainingAmount = (row["RemainingAmount"] == DBNull.Value ? 0 : Convert.ToDouble(row["RemainingAmount"])),
                           // RHCode = (row["RHCode"] == DBNull.Value ? 0 : Convert.ToInt32(row["RHCode"])),
                            RHDesc = (row["RHDesc"] == DBNull.Value ? string.Empty : Convert.ToString(row["RHDesc"])),
                            IsFixed = (row["ITDPlan"] == DBNull.Value ? false : Convert.ToBoolean(row["ITDPlan"])),
                            // IsCarLease = (row["IsCarLease"] == DBNull.Value ? false : Convert.ToBoolean(row["IsCarLease"])),
                            //  IsFixed = (row["IsFixed"] == DBNull.Value ? false : Convert.ToBoolean(row["IsFixed"])),
                            // MainComponent = (row["MainComponent"] == DBNull.Value ? string.Empty : Convert.ToString(row["MainComponent"])),
                            //  IsSubmit = (row["IsSubmit"] == DBNull.Value ? false : Convert.ToBoolean(row["IsSubmit"])),
                            // CreatedDate = (row["CreatedDate"] == DBNull.Value ? DateTime.MinValue.ToString() : Convert.ToString(row["CreatedDate"])),
                            //  SubmitDate = (row["SubmitDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["SubmitDate"])),
                            selectedITDPlanInString = Convert.ToInt32(row["ITDPlan"]) == 2 ? " Plan B" : Convert.ToInt32(row["ITDPlan"]) == 1 ? "Plan A" : "No Plan Selected",

                    };

                        objEMPRHDetailList.lstEMPRHDetail.Add(objEMPRHDetail);
                    }
                }
               
               
            

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return objEMPRHDetailList;
        }
    }
    
}
