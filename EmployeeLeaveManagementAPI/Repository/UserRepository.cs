using EmployeeLeaveManagementAPI.Data;
using EmployeeLeaveManagementAPI.Interfaces.Repositories;
using EmployeeLeaveManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementAPI.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> LoginAsync(
            string username,
            string password)
        {
            return await _context.Users.FirstOrDefaultAsync(x =>
                x.Username == username &&
                x.Password == password);
        }
    }
}