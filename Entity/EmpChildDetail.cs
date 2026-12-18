using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class EmpChildDetail
    {
        public Int64 ID { get; set; }
        public string EMPCode { get; set; }
        public string ChildName { get; set; }
        public string ChildGender { get; set; }
        public string ChildDOB { get; set; }
        public DateTime CreatedDate { get; set; }
        public string FYR { get; set; }
        public Boolean IsSubmit { get; set; }
    }
}
