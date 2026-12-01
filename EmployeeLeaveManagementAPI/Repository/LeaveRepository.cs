using EmployeeLeaveManagementAPI.Data;
using EmployeeLeaveManagementAPI.Models;
using EmployeeLeaveManagementAPI.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveManagementAPI.Repository
{
    public class LeaveRepository : ILeaveRepository
    {
        private readonly AppDbContext _context;

        public LeaveRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Leave>> GetAllAsync()
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .ToListAsync();
        }

        public async Task<Leave?> GetByIdAsync(int id)
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .FirstOrDefaultAsync(l => l.LeaveId == id);
        }

        public async Task<Leave> AddAsync(Leave leave)
        {
            await _context.Leaves.AddAsync(leave);

            await _context.SaveChangesAsync();

            return leave;
        }

        public async Task<Leave?> UpdateAsync(Leave leave)
        {
            var existingLeave = await _context.Leaves.FindAsync(leave.LeaveId);

            if (existingLeave == null)
                return null;

            existingLeave.LeaveType = leave.LeaveType;
            existingLeave.FromDate = leave.FromDate;
            existingLeave.ToDate = leave.ToDate;
            existingLeave.Reason = leave.Reason;
            existingLeave.Status = leave.Status;

            await _context.SaveChangesAsync();

            return existingLeave;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var leave = await _context.Leaves.FindAsync(id);

            if (leave == null)
                return false;

            _context.Leaves.Remove(leave);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}