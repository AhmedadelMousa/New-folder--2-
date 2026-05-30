using ERP.Domain.Common;
using ERP.Domain.Enums;

namespace ERP.Domain.Entities.Installments;

public class Apartment : BaseEntity
{
    public string UnitNumber { get; set; } = string.Empty;
    public string? Building { get; set; }
    public string? Floor { get; set; }
    public string? Location { get; set; }
    public decimal Area { get; set; }
    public decimal TotalPrice { get; set; }
    public ApartmentStatus Status { get; set; } = ApartmentStatus.Available;
    public string? Description { get; set; }
    public string? Notes { get; set; }

    public int? ClientId { get; set; }
    public Client? Client { get; set; }

    public ICollection<InstallmentPlan> InstallmentPlans { get; set; } = new List<InstallmentPlan>();
}
