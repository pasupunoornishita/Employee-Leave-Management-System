using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagementAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "Admin";
        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }
    }
}
