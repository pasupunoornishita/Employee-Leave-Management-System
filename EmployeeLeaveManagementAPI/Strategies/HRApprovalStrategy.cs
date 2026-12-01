using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Strategies
{
    public class HRApprovalStrategy : ILeaveApprovalStrategy
    {
        public string ApproveLeave(Leave leave)
        {
            leave.Status = "Approved by HR";
            return leave.Status;
        }
    }
}
