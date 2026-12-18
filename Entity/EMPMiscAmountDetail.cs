using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
   public class EMPMiscAmountDetail
    {
        public string EMPCode { get; set; }
        public double? TotalMiscAmount { get; set; }
        public double? ToatlMiscOptedAmount { get; set; }
        public double? RemainingMiscAmount { get; set; }
        public string CarLeaseAmount { get; set; }
        public string FYR { get; set; }
    }
}
