namespace Entity
{
    public class SSDTicketDetails
    {
        public int VerMapId { get; set; }
        public string RequesterId { get; set; }
        public string RequesterName { get; set; }
        public string RequesterEmail { get; set; }
        public string RequestedDate { get; set; }
        public string Description { get; set; }
        public string AssigneeId { get; set; }
        public string AssigneeRemarks { get; set; }
        
        //public string IsEscalated1 { get; set; }
        //public string Escalation1Time { get; set; }
        //public string IsEsclated2 { get; set; }
        //public string Escalation2Time { get; set; }

        public int Status { get; set; }
        public int Priority { get; set; }
        public string ClosedDate { get; set; }
        public string AffectedEndUserId { get; set; }
        public string AffectedEndUserName { get; set; }
        public string IsSelf { get; set; }
        public string RequestID { get; set; }
        
        public string ModifiedBy { get; set; }
        public string RequsterEmpCode { get; set; }
        public string Location { get; set; }
        public string Company { get; set; }
        public string EmployeeExtension { get; set; }
        public string RequesterDeptName { get; set; }
        public string RequestType { get; set; }
    }
}
