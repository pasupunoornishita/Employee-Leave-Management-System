using EmployeeLeaveManagementAPI.DTOs;
using EmployeeLeaveManagementAPI.Interfaces.Repositories;
using EmployeeLeaveManagementAPI.Interfaces.Services;
using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(
            IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> LoginAsync(LoginDto loginDto)
        {
            return await _userRepository.LoginAsync(
                loginDto.Username,
                loginDto.Password);
        }
    }
}