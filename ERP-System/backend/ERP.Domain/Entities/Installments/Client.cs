using ERP.Domain.Common;

namespace ERP.Domain.Entities.Installments;

public class Client : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public ICollection<Apartment> Apartments { get; set; } = new List<Apartment>();
}
