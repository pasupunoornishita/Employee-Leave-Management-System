using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Strategies
{
    public class TeamLeadApprovalStrategy
        : ILeaveApprovalStrategy
    {
        public string ApproveLeave(Leave leave)
        {
            leave.Status = "Approved by Team Lead";
            return leave.Status;
        }
    }
}