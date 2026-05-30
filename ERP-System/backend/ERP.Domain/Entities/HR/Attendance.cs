using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class Attendance : BaseEntity
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public DateTime AttendanceDate { get; set; }
    public TimeSpan? CheckIn { get; set; }
    public TimeSpan? CheckOut { get; set; }
    public decimal WorkingHours { get; set; }
    public decimal OvertimeHours { get; set; }
    public bool IsAbsent { get; set; }
    public bool IsHoliday { get; set; }
    public bool IsWeekend { get; set; }
    public string? Notes { get; set; }
    public string? SourceFile { get; set; }
}
