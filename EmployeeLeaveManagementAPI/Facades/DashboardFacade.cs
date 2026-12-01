using EmployeeLeaveManagementAPI.DTOs;
using EmployeeLeaveManagementAPI.Interfaces.Repositories;

namespace EmployeeLeaveManagementAPI.Facades
{
    public class DashboardFacade : IDashboardFacade
    {
        private readonly IEmployeeRepository _employeeRepository;

        private readonly ILeaveRepository _leaveRepository;

        public DashboardFacade(
            IEmployeeRepository employeeRepository,
            ILeaveRepository leaveRepository)
        {
            _employeeRepository = employeeRepository;
            _leaveRepository = leaveRepository;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var employees =
                await _employeeRepository.GetAllAsync();

            var leaves =
                await _leaveRepository.GetAllAsync();

            return new DashboardDto
            {
                TotalEmployees = employees.Count(),

                TotalLeaves = leaves.Count(),

                ApprovedLeaves = leaves.Count(x =>
                    x.Status != null &&
                    x.Status.StartsWith("Approved", StringComparison.OrdinalIgnoreCase)),

                PendingLeaves = leaves.Count(x =>
                    x.Status != null &&
                    x.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
            };
        }
    }
}