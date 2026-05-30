using ERP.Domain.Common;
using ERP.Domain.Enums;

namespace ERP.Domain.Entities.Inventory;

public class StockTransaction : BaseEntity
{
    public string TransactionNumber { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int? WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }

    public TransactionType Type { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public string? PerformedBy { get; set; }

    public decimal StockBefore { get; set; }
    public decimal StockAfter { get; set; }
}
