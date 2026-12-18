using System;

namespace Entity
{
    public class IdeaFor
    {
        public int Ideas4MoreDataId { get; set; }
        public string UserIdentity { get; set; }
        public string Purpose { get; set; }
        public string TypeOfIdeaSuggestion { get; set; }
        public string DedicatedTo { get; set; }
        public int BusinessUnitId { get; set; }
        public string IdeaCategory { get; set; }
        public int categorization { get; set; }
        public string Comment { get; set; }
        public string Message { get; set; }
        public string UserDomain { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string UserDepartment { get; set; }
        public DateTime ActionOnUTC { get; set; }
        public string SuggestionStatus { get; set; }
        public int RequestStatusId { get; set; }
        public string IdeaforStatus { get; set; }
        public string ApprovalStatus { get; set; }
    }
}
