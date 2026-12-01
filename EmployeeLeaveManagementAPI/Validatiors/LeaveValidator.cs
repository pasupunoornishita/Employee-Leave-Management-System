using EmployeeLeaveManagementAPI.DTOs;
using FluentValidation;

namespace EmployeeLeaveManagementAPI.Validators
{
    public class LeaveValidator
        : AbstractValidator<LeaveDto>
    {
        public LeaveValidator()
        {
            RuleFor(x => x.LeaveType)
                .NotEmpty();

            RuleFor(x => x.Reason)
                .NotEmpty();

            RuleFor(x => x.EmployeeId)
                .GreaterThan(0);
        }
    }
}