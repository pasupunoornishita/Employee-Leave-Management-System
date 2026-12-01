using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Strategies
{
    public class ManagerApprovalStrategy : ILeaveApprovalStrategy
    {
        public string ApproveLeave(Leave leave)
        {
            leave.Status = "Approved by Manager";
            return leave.Status;
        }
    }
}