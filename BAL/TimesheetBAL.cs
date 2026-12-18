using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
    public class TimesheetBAL
    {
        TimesheetDAL objDal;
        public TimesheetBAL()
        {
            objDal = new TimesheetDAL();
        }

        public DataTable GetTimesheet(string DomainId, DateTime? TaskDate=null)
        {
            return objDal.GetTimesheet(DomainId, TaskDate);
        }
        public DataTable GetTask(string DomainId, DateTime? TaskDate = null)
        {
            return objDal.GetTask(DomainId, TaskDate);
        }

        public long SubmitTimesheet(Timesheet objTst)
        {
            long res=0;
            try
            {
                long TaskId = objDal.CreateTask(objTst.DomainId, objTst.TaskDate, objTst.StatusId, objTst.ActionBy, objTst.TaskId, objTst.Remark);
                if (TaskId != 0)
                {
                    foreach(TimesheetEntry tse in objTst.lsttimesheet)
                    {
                        tse.Id = objDal.CreateTimeSheet(TaskId,tse,objTst.ActionBy);
                    }
                    res = TaskId;
                }
            }
            catch (Exception ex)
            {
                res = 0;
            }
            return res;
        }

        public long SaveTaskTime(string DomainId, DateTime TaskDate, int StatusId)
        {
            return objDal.CreateTask(DomainId, TaskDate, StatusId, DomainId, 0);
        }

        public DataTable GetPendingTimesheet(string DomainId)
        {
            return objDal.GetPendingTimesheet(DomainId);
        }
        public DataTable GetMyTimesheetRecord(string DomainId)
        {
            return objDal.GetMyTimesheets(DomainId);
        }

        public int ApproverActionTimesheet(Timesheet objSheet)
        {
            return objDal.ApproveTimesheet(objSheet);
        }

        public DataTable GetMailTemplate(long TaskId)
        {
            return objDal.GetMailTemplate(TaskId);
        }

        public DataTable GetTimesheetReport(DateTime FromDate, DateTime ToDate)
        {
            return objDal.GetTimesheetReport(FromDate, ToDate);
        }

        public DataTable GetRportingEmployees(string DomainId)
        {
            return objDal.GetReportingEmployees(DomainId);
        }

        public DataTable GetMgrReport(string MgrDomainId, DateTime fromDate, DateTime toDate, string EmpDomain)
        {
            return objDal.GetMgrReport(MgrDomainId, fromDate, toDate, EmpDomain);
        }

        public DataTable ValidateTask(string DomainId)
        {
            return objDal.ValidateTask(DomainId);
        }

        public bool GetEpunchValidation(string DomainId)
        {
            bool IsAllowedWFH = false;
            DataTable dt = objDal.GetEpunchValidation(DomainId);
            if(dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                 IsAllowedWFH = Convert.ToBoolean(dr["IsAllowedWFH"]);
            }
            return IsAllowedWFH;
        }


    }
}
