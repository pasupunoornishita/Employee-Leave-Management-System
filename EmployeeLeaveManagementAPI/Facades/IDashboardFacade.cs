using EmployeeLeaveManagementAPI.DTOs;

namespace EmployeeLeaveManagementAPI.Facades
{
    public interface IDashboardFacade
    {
        Task<DashboardDto> GetDashboardAsync();
    }
}