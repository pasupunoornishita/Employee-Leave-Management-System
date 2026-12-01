using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> LoginAsync(
            string username,
            string password);
    }
}