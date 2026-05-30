using ERP.Domain.Common;
using ERP.Domain.Enums;

namespace ERP.Domain.Entities.HR;

public class OvertimeRule : BaseEntity
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public bool HasOvertime { get; set; } = false;
    public decimal OvertimeThresholdHours { get; set; } = 8;
    public decimal OvertimeMultiplier { get; set; } = 1.5m;
    public OvertimeType OvertimeType { get; set; } = OvertimeType.AfterHours;
    public decimal MaxOvertimeHoursPerDay { get; set; } = 4;
    public decimal MaxOvertimeHoursPerMonth { get; set; } = 60;
    public string? Notes { get; set; }
}
