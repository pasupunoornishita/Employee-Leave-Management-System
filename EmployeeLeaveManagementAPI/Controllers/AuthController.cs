using EmployeeLeaveManagementAPI.DTOs;
using EmployeeLeaveManagementAPI.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeaveManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        private readonly ITokenService _tokenService;

        public AuthController(
            IAuthService authService,
            ITokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto login)
        {
            var user = await _authService.LoginAsync(login);

            if (user == null)
            {
                return Unauthorized(new
                {
                    Message = "Invalid Username or Password"
                });
            }

            var token = _tokenService.GenerateToken(
                user.Username,
                user.Role);

            return Ok(new
            {
                Token = token,
                Username = user.Username,
                Role = user.Role,
                employeeId = user.EmployeeId
            });
        }
    }
}