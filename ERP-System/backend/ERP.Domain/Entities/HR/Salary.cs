using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class Salary : BaseEntity
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int Month { get; set; }
    public int Year { get; set; }

    public decimal BaseSalary { get; set; }
    public decimal TotalWorkingDays { get; set; }
    public decimal ActualWorkingDays { get; set; }
    public decimal TotalWorkingHours { get; set; }
    public decimal OvertimeHours { get; set; }
    public decimal OvertimeAmount { get; set; }
    public decimal Deductions { get; set; }
    public decimal Bonuses { get; set; }
    public decimal NetSalary { get; set; }

    public bool IsCalculated { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? Notes { get; set; }
}
