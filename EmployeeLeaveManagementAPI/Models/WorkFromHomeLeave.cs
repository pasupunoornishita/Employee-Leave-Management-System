using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeLeaveManagementAPI.Models
{
    public class WorkFromHomeLeave : Leave
    {
        [NotMapped]
        public string Policy => "Manager Approval Required";
    }
}