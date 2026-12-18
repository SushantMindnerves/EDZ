using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDigitalZone.Models
{
    public class TimesheetEntry
    {
        public long? Id { get; set; }
        public string Title { get; set; }
        public string ActivityType { get; set; }
        public string Descriptions { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
    }

    public class Timesheet
    {
        public long? TaskId { get; set; }
        public string DomainId { get; set; }
        public DateTime TaskDate { get; set; }
        public int StatusId { get; set; }
        public string ActionBy { get; set; }
        public List<TimesheetEntry> lsttimesheet { get; set; }
        public string Remark { get; set; }
        public string InititorRemark { get; set; }
        
    }
}
