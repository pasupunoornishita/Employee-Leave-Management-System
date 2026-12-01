using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Factories
{
    public static class LeaveFactory
    {
        public static Leave CreateLeave(string leaveType)
        {
            return leaveType.ToLower() switch
            {
                "casual" => new CasualLeave(),

                "sick" => new SickLeave(),

                "workfromhome" => new WorkFromHomeLeave(),

                _ => new Leave()
            };
        }
    }
}
