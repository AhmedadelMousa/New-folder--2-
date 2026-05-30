using ERP.Domain.Enums;

namespace ERP.Application.DTOs.HR;

public class DepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string? ManagerName { get; set; }
    public int EmployeeCount { get; set; }
}

public record CreateDepartmentDto(string Name, string? Description, string? ManagerName);

public record UpdateDepartmentDto(string Name, string? Description, string? ManagerName);

public class EmployeeDto
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = "";
    public string FullName { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? NationalId { get; set; }
    public DateTime HireDate { get; set; }
    public decimal BaseSalary { get; set; }
    public string EmploymentType { get; set; } = "";
    public bool IsActive { get; set; }
    public decimal StandardDailyHours { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
    public bool HasOvertime { get; set; }
    public decimal OvertimeThresholdHours { get; set; }
    public decimal OvertimeMultiplier { get; set; }
}

public record CreateEmployeeDto(
    string EmployeeCode,
    string FullName,
    string? Email,
    string? Phone,
    string? NationalId,
    DateTime HireDate,
    decimal BaseSalary,
    EmploymentType EmploymentType,
    decimal StandardDailyHours,
    int DepartmentId,
    bool HasOvertime,
    decimal OvertimeThresholdHours,
    decimal OvertimeMultiplier
);

public record UpdateEmployeeDto(
    string FullName,
    string? Email,
    string? Phone,
    string? NationalId,
    decimal BaseSalary,
    EmploymentType EmploymentType,
    decimal StandardDailyHours,
    int DepartmentId,
    bool IsActive
);

public class AttendanceDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public string EmployeeCode { get; set; } = "";
    public DateTime AttendanceDate { get; set; }
    public string? CheckIn { get; set; }
    public string? CheckOut { get; set; }
    public decimal WorkingHours { get; set; }
    public decimal OvertimeHours { get; set; }
    public bool IsAbsent { get; set; }
    public bool IsHoliday { get; set; }
    public bool IsWeekend { get; set; }
    public string? Notes { get; set; }
}

public record UploadAttendanceDto(int Month, int Year, string SourceFile);

public class OvertimeRuleDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public bool HasOvertime { get; set; }
    public decimal OvertimeThresholdHours { get; set; }
    public decimal OvertimeMultiplier { get; set; }
    public string OvertimeType { get; set; } = "";
    public decimal MaxOvertimeHoursPerDay { get; set; }
    public decimal MaxOvertimeHoursPerMonth { get; set; }
}

public record CreateUpdateOvertimeRuleDto(
    int EmployeeId,
    bool HasOvertime,
    decimal OvertimeThresholdHours,
    decimal OvertimeMultiplier,
    OvertimeType OvertimeType,
    decimal MaxOvertimeHoursPerDay,
    decimal MaxOvertimeHoursPerMonth,
    string? Notes
);

public class SalaryDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public string EmployeeCode { get; set; } = "";
    public string DepartmentName { get; set; } = "";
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
}

public record CalculateSalaryDto(int Month, int Year);

public record SalaryAdjustmentDto(int EmployeeId, decimal Deductions, decimal Bonuses, string? Notes);

public class MonthlyAttendanceSummaryDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public string EmployeeCode { get; set; } = "";
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal TotalDays { get; set; }
    public decimal PresentDays { get; set; }
    public decimal AbsentDays { get; set; }
    public decimal TotalWorkingHours { get; set; }
    public decimal TotalOvertimeHours { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal OvertimeAmount { get; set; }
    public decimal NetSalary { get; set; }
}
