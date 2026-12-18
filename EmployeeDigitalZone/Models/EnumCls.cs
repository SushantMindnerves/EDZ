namespace EmployeeDigitalZone.Models
{
    public class EnumCls
    {
        public enum ActivityActions
        {
            //= 0,
            Requester_Submit_Request = 1,
            Assignee_Change_Status_to_Query_To_User = 2,
            Requester_ReSubmitted_Request = 3,
            Assignee_Change_Status_to_InProgress = 4,
            Requester_Closed_Request = 5,
            Assignee_Closed_Request = 6
        }


        public struct ActivityActionsString
        {
            public const string Requester_Submit_Request = "Request Submitted Successfully";
            public const string Assignee_Change_Status_to_Query_To_User = "Assignee Marked Status as Query To User";
            public const string Requester_ReSubmitted_Request = "Requester Re-Submitted Request";
            public const string Assignee_Change_Status_to_InProgress = "Assignee Marked Status as In-Progress";
            public const string Requester_Closed_Request = "Request Has been Closed by Requester";
            public const string Assignee_Closed_Request = "Request Has been Closed by Assignee";
            public const string Assignee_Transfer_Request = "Request Has been Transferred By Assignee";
        }

        public enum RequestStatus
        {
            //= 0,
            Open = 1,
            Closed = 2,
            InProgress = 4,
            Query_To_User = 5,
            Transfer_Call = 6
        }

        public struct UserRoles
        {
            public const string one = "Assignee";
            public const string two = "Requester";
        }

        public enum LoginMode
        {
            Admin = 0,
            Assignee = 1,
            Requester = 1,
        }

        public enum LoginRole
        {
            Admin = 0,
            Assignee = 1,
            Requester = 1,
        }

        public enum TimesheetStatus
        {
            Save = 1,
            Submitted = 2,
            Approved = 3,
            SentBack = 4,
            ReSubmitted = 5
        }
    }
}