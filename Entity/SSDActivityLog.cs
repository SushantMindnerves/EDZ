using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class SSDActivityLog
    {
        public string Action { get; set; }
        public string ActionTakenBy { get; set; }
        public string Status { get; set; }
        public int RequestId { get; set; }
    }
}
