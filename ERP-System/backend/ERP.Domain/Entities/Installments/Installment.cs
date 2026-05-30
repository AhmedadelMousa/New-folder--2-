using ERP.Domain.Common;
using ERP.Domain.Enums;

namespace ERP.Domain.Entities.Installments;

public class Installment : BaseEntity
{
    public int InstallmentPlanId { get; set; }
    public InstallmentPlan InstallmentPlan { get; set; } = null!;

    public int InstallmentNumber { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount => Amount - PaidAmount;
    public DateTime DueDate { get; set; }
    public InstallmentStatus Status { get; set; } = InstallmentStatus.Pending;
    public string? Notes { get; set; }
    public bool NotificationSent { get; set; } = false;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
