using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class EMPRHDetail
    {
        public string EMPCode { get; set; }
        public Int32 RHCode { get; set; }
        public double Amount { get; set; }
        public double Previous_OptedAmount { get; set; }
        public string OptedAmount { get; set; }
        public double RemainingAmount { get; set; }
        public Int32 Month { get; set; }
        public Int64 Year { get; set; }
        public string CreatedDate { get; set; }
        public string FYR { get; set; }
        public DateTime? SubmitDate { get; set; }
        public Boolean IsSubmit { get; set; }
        //non table fields        
        public string RHDesc { get; set; }
        public Boolean IsCarLease { get; set; }
        public Boolean IsFixed { get; set; }
        public string MainComponent { get; set; }
        public Boolean IsITDPlanB { get; set; }
        public string selectedITDPlanInString { get; set; }
    }
    public class EMPRHDetailList
    {
        public List<EMPRHDetail> lstEMPRHDetail { get; set; }
        public List<MainComponentMaster> lstMainComponent { get; set; }
        public EMPMiscAmountDetail objEMPMiscAmountDetail { get; set; }
        public List<EmpChildDetail> lstEMPChildDetail { get; set; }
        public EMPCarLeasedetail objEMPCarLeasedetail { get; set; }

    }
}
