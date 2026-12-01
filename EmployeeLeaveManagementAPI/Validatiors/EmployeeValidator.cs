using EmployeeLeaveManagementAPI.DTOs;
using FluentValidation;

namespace EmployeeLeaveManagementAPI.Validators
{
    public class EmployeeValidator
        : AbstractValidator<EmployeeDto>
    {
        public EmployeeValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty();

            RuleFor(x => x.Email)
                .EmailAddress();

            RuleFor(x => x.Department)
                .NotEmpty();

            RuleFor(x => x.Salary)
                .GreaterThan(0);
        }
    }
}