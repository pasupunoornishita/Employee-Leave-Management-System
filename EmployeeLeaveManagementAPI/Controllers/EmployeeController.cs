using EmployeeLeaveManagementAPI.DTOs;
using EmployeeLeaveManagementAPI.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();

            return Ok(new
            {
                success = true,
                message = "Employees retrieved successfully",
                data = employees
            });
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Employee not found"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Employee retrieved successfully",
                data = employee
            });
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> AddEmployee(EmployeeDto employeeDto)
        {
            var employee = await _employeeService.AddEmployeeAsync(employeeDto);

            return CreatedAtAction(
                nameof(GetEmployee),
                new { id = employee.EmployeeId },
                new
                {
                    success = true,
                    message = "Employee created successfully",
                    data = employee
                });
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, EmployeeDto employeeDto)
        {
            if (id != employeeDto.EmployeeId)
                return BadRequest();

            var updatedEmployee =
                await _employeeService.UpdateEmployeeAsync(employeeDto);

            if (updatedEmployee == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Employee not found"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Employee updated successfully",
                data = updatedEmployee
            });
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deleted =
                await _employeeService.DeleteEmployeeAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Employee not found"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Employee deleted successfully"
            });
        }
    }
}