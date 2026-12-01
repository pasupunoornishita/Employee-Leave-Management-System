using EmployeeLeaveManagementAPI.DTOs;
using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Interfaces.Services
{
    public interface IAuthService
    {
        Task<User?> LoginAsync(LoginDto loginDto);
    }
}