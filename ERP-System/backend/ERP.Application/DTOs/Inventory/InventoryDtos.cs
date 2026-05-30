using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Inventory;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
}

public record CreateCategoryDto(string Name, string? Description);

public class SupplierDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
}

public record CreateSupplierDto(
    string Name,
    string? ContactPerson,
    string? Email,
    string? Phone,
    string? Address,
    string? TaxNumber
);

public record UpdateSupplierDto(
    string Name,
    string? ContactPerson,
    string? Email,
    string? Phone,
    string? Address,
    bool IsActive
);

public class WarehouseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Location { get; set; }
    public string? ManagerName { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
}

public record CreateWarehouseDto(string Name, string? Location, string? ManagerName);

public class ProductDto
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string? Barcode { get; set; }
    public string? Unit { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal CurrentStock { get; set; }
    public decimal MinStockLevel { get; set; }
    public decimal MaxStockLevel { get; set; }
    public bool IsActive { get; set; }
    public bool IsLowStock { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public int? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
}

public record CreateProductDto(
    string Code,
    string Name,
    string? Description,
    string? Barcode,
    string? Unit,
    decimal CostPrice,
    decimal SalePrice,
    decimal MinStockLevel,
    decimal MaxStockLevel,
    int CategoryId,
    int? SupplierId,
    int? WarehouseId
);

public record UpdateProductDto(
    string Name,
    string? Description,
    string? Barcode,
    string? Unit,
    decimal CostPrice,
    decimal SalePrice,
    decimal MinStockLevel,
    decimal MaxStockLevel,
    bool IsActive,
    int CategoryId,
    int? SupplierId,
    int? WarehouseId
);

public class StockTransactionDto
{
    public int Id { get; set; }
    public string TransactionNumber { get; set; } = "";
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public int? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public string Type { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public decimal StockBefore { get; set; }
    public decimal StockAfter { get; set; }
    public string? PerformedBy { get; set; }
}

public record CreateStockTransactionDto(
    int ProductId,
    int? WarehouseId,
    TransactionType Type,
    decimal Quantity,
    decimal UnitPrice,
    DateTime TransactionDate,
    string? Reference,
    string? Notes
);

public class StockSummaryDto
{
    public int TotalProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public List<ProductDto> LowStockItems { get; set; } = new();
}

public class InventoryReportDto
{
    public string Period { get; set; } = "";
    public int TotalIn { get; set; }
    public int TotalOut { get; set; }
    public decimal TotalInValue { get; set; }
    public decimal TotalOutValue { get; set; }
    public List<StockTransactionDto> Transactions { get; set; } = new();
}
