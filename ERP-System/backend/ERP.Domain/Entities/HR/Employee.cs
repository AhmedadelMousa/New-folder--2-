using ERP.Domain.Common;
using ERP.Domain.Enums;

namespace ERP.Domain.Entities.HR;

public class Employee : BaseEntity
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? NationalId { get; set; }
    public DateTime HireDate { get; set; }
    public decimal BaseSalary { get; set; }
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    public bool IsActive { get; set; } = true;
    public decimal StandardDailyHours { get; set; } = 8;

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public OvertimeRule? OvertimeRule { get; set; }
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<Salary> Salaries { get; set; } = new List<Salary>();
}
