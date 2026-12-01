using EmployeeLeaveManagementAPI.Models;
using Microsoft.AspNetCore.Identity;

namespace EmployeeLeaveManagementAPI.Helpers
{
    public static class PasswordHelper
    {
        public static string GenerateHash(string password)
        {
            var hasher = new PasswordHasher<User>();

            return hasher.HashPassword(
                new User(),
                password);
        }
    }
}