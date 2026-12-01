namespace EmployeeLeaveManagementAPI.Strategies
{
    public class LeaveApprovalStrategyFactory
    {
        public static ILeaveApprovalStrategy
            GetStrategy(string leaveType)
        {
            return leaveType.ToLower() switch
            {
                "casual" => new ManagerApprovalStrategy(),

                "sick" => new HRApprovalStrategy(),

                "workfromhome" => new TeamLeadApprovalStrategy(),

                _ => new ManagerApprovalStrategy()
            };
        }
    }
}