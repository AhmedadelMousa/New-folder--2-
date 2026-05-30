using ERP.Domain.Common;

namespace ERP.Domain.Entities.Installments;

public class Payment : BaseEntity
{
    public int InstallmentId { get; set; }
    public Installment Installment { get; set; } = null!;

    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? PaymentMethod { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? Notes { get; set; }
    public string? ReceivedBy { get; set; }
}
