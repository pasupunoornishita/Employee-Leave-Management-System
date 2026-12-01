namespace EmployeeLeaveManagementAPI.DTOs
{
    public class DashboardDto
    {
        public int TotalEmployees { get; set; }

        public int TotalLeaves { get; set; }

        public int ApprovedLeaves { get; set; }

        public int PendingLeaves { get; set; }
    }
}