using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Interfaces.Repositories
{
    public interface ILeaveRepository
    {
        Task<IEnumerable<Leave>> GetAllAsync();

        Task<Leave?> GetByIdAsync(int id);

        Task<Leave> AddAsync(Leave leave);

        Task<Leave?> UpdateAsync(Leave leave);

        Task<bool> DeleteAsync(int id);
    }
}