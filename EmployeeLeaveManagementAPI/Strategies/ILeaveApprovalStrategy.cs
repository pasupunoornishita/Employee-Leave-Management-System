using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Strategies
{
    public interface ILeaveApprovalStrategy
    {
        string ApproveLeave(Leave leave);
    }
}