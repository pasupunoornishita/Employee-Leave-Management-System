using AutoMapper;
using EmployeeLeaveManagementAPI.DTOs;
using EmployeeLeaveManagementAPI.Factories;
using EmployeeLeaveManagementAPI.Interfaces.Repositories;
using EmployeeLeaveManagementAPI.Interfaces.Services;
using EmployeeLeaveManagementAPI.Models;
using EmployeeLeaveManagementAPI.Strategies;

namespace EmployeeLeaveManagementAPI.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRepository _leaveRepository;
        private readonly IMapper _mapper;

        public LeaveService(ILeaveRepository leaveRepository, IMapper mapper)
        {
            _leaveRepository = leaveRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LeaveDto>> GetAllLeavesAsync()
        {
            var leaves = await _leaveRepository.GetAllAsync();

            return _mapper.Map<IEnumerable<LeaveDto>>(leaves);
        }

        public async Task<LeaveDto?> GetLeaveByIdAsync(int id)
        {
            var leave = await _leaveRepository.GetByIdAsync(id);

            if (leave == null)
                return null;

            return _mapper.Map<LeaveDto>(leave);
        }

        public async Task<LeaveDto> AddLeaveAsync(LeaveDto dto)
        {
            var leave = LeaveFactory.CreateLeave(dto.LeaveType);

            leave.LeaveType = dto.LeaveType;
            leave.FromDate = dto.FromDate;
            leave.ToDate = dto.ToDate;
            leave.Reason = dto.Reason;
            leave.Status = dto.Status;
            leave.EmployeeId = dto.EmployeeId;

            var result = await _leaveRepository.AddAsync(leave);

            return _mapper.Map<LeaveDto>(result);
        }

        public async Task<LeaveDto?> UpdateLeaveAsync(LeaveDto dto)
        {
            var leave = _mapper.Map<Leave>(dto);

            var updated = await _leaveRepository.UpdateAsync(leave);

            if (updated == null)
                return null;

            return _mapper.Map<LeaveDto>(updated);

        }

        public async Task<bool> DeleteLeaveAsync(int id)
        {
            return await _leaveRepository.DeleteAsync(id);
        }

        public async Task<string?> ApproveLeaveAsync(int leaveId)
        {
            var leave =
                await _leaveRepository.GetByIdAsync(leaveId);

            if (leave == null)
                return null;

            var strategy =
                LeaveApprovalStrategyFactory
                    .GetStrategy(leave.LeaveType);

            var status = strategy.ApproveLeave(leave);

            await _leaveRepository.UpdateAsync(leave);

            return status;
        }

        public async Task<string?> RejectLeaveAsync(int leaveId)
        {
            var leave =
                await _leaveRepository.GetByIdAsync(leaveId);

            if (leave == null)
                return null;

            leave.Status = "Rejected";

            await _leaveRepository.UpdateAsync(leave);

            return leave.Status;
        }
    }
}