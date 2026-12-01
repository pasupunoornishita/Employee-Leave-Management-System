using EmployeeLeaveManagementAPI.DTOs;
using EmployeeLeaveManagementAPI.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LeaveDto>>> GetAllLeaves()
        {
            return Ok(await _leaveService.GetAllLeavesAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeaveDto>> GetLeave(int id)
        {
            var leave = await _leaveService.GetLeaveByIdAsync(id);

            if (leave == null)
                return NotFound();

            return Ok(leave);
        }

        [HttpPost]
        public async Task<ActionResult<LeaveDto>> AddLeave(LeaveDto leaveDto)
        {
            var leave = await _leaveService.AddLeaveAsync(leaveDto);

            return CreatedAtAction(
                nameof(GetLeave),
                new { id = leave.LeaveId },
                leave);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLeave(int id, LeaveDto leaveDto)
        {
            if (id != leaveDto.LeaveId)
                return BadRequest();

            var updated =
                await _leaveService.UpdateLeaveAsync(leaveDto);

            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeave(int id)
        {
            var deleted =
                await _leaveService.DeleteLeaveAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPut("approve/{id}")]
        public async Task<IActionResult> ApproveLeave(int id)
        {
            var result = await _leaveService.ApproveLeaveAsync(id);

            if (result == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Leave not found"
                });
            }

            return Ok(new
            {
                success = true,
                message = result
            });
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPut("reject/{id}")]
        public async Task<IActionResult> RejectLeave(int id)
        {
            var result =
                await _leaveService.RejectLeaveAsync(id);

            if (result == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Leave not found"
                });
            }

            return Ok(new
            {
                success = true,
                message = result
            });
        }
    }
}