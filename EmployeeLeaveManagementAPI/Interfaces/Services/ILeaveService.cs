using EmployeeLeaveManagementAPI.DTOs;

namespace EmployeeLeaveManagementAPI.Interfaces.Services
{
    public interface ILeaveService
    {
        Task<IEnumerable<LeaveDto>> GetAllLeavesAsync();

        Task<LeaveDto?> GetLeaveByIdAsync(int id);

        Task<LeaveDto> AddLeaveAsync(LeaveDto leaveDto);

        Task<LeaveDto?> UpdateLeaveAsync(LeaveDto leaveDto);

        Task<bool> DeleteLeaveAsync(int id);
        Task<string?> ApproveLeaveAsync(int leaveId);
        Task<string?> RejectLeaveAsync(int leaveId);
    }
}