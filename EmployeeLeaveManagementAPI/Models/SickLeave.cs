using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeLeaveManagementAPI.Models
{
    public class SickLeave : Leave
    {
        [NotMapped]
        public string Policy => "Medical Certificate Required After 3 Days";
    }
}