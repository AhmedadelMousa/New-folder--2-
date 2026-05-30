using ERP.Domain.Common;

namespace ERP.Domain.Entities.Inventory;

public class Warehouse : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? ManagerName { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
}
