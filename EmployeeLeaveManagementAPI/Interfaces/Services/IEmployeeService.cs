using EmployeeLeaveManagementAPI.DTOs;

namespace EmployeeLeaveManagementAPI.Interfaces.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();

        Task<EmployeeDto?> GetEmployeeByIdAsync(int id);

        Task<EmployeeDto> AddEmployeeAsync(EmployeeDto employeeDto);

        Task<EmployeeDto?> UpdateEmployeeAsync(EmployeeDto employeeDto);

        Task<bool> DeleteEmployeeAsync(int id);
    }
}