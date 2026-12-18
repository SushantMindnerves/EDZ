using System;
using System.Collections.Generic;

namespace Entity
{
    public class RHMaster
    {
        public Int32 RHCode { get; set; }
        public string RHDesc { get; set; }
        public Boolean IsCarLease { get; set; }
        public Boolean IsFixed { get; set; }
        public string MainComponent { get; set; }
    }
    public class RHComponentList
    {
        public List<RHMaster> lstRHComponent { get; set; }
        public List<MainComponentMaster> lstMainComponent { get; set; }
    }  
}
