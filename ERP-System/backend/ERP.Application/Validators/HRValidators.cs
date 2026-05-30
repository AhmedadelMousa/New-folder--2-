using FluentValidation;
using ERP.Application.DTOs.HR;

namespace ERP.Application.Validators;

public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeDto>
{
    public CreateEmployeeValidator()
    {
        RuleFor(x => x.EmployeeCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrEmpty(x.Email));
        RuleFor(x => x.BaseSalary).GreaterThan(0);
        RuleFor(x => x.StandardDailyHours).InclusiveBetween(1, 24);
        RuleFor(x => x.DepartmentId).GreaterThan(0);
        RuleFor(x => x.OvertimeThresholdHours).InclusiveBetween(1, 24).When(x => x.HasOvertime);
        RuleFor(x => x.OvertimeMultiplier).InclusiveBetween(1, 5).When(x => x.HasOvertime);
    }
}

public class CreateDepartmentValidator : AbstractValidator<CreateDepartmentDto>
{
    public CreateDepartmentValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}
