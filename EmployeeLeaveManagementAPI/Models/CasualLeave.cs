using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeLeaveManagementAPI.Models
{
    public class CasualLeave : Leave
    {
        [NotMapped]
        public string Policy => "Maximum 12 Casual Leaves Per Year";
    }
}
