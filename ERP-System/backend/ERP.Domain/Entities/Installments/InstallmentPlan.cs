using ERP.Domain.Common;

namespace ERP.Domain.Entities.Installments;

public class InstallmentPlan : BaseEntity
{
    public int ApartmentId { get; set; }
    public Apartment Apartment { get; set; } = null!;

    public decimal TotalAmount { get; set; }
    public decimal DownPayment { get; set; }
    public decimal RemainingAmount { get; set; }
    public int NumberOfInstallments { get; set; }
    public decimal InstallmentAmount { get; set; }
    public DateTime StartDate { get; set; }
    public int IntervalDays { get; set; } = 30;
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public ICollection<Installment> Installments { get; set; } = new List<Installment>();
}
