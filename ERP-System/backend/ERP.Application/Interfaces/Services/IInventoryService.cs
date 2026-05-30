using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Common;

namespace ERP.Application.Interfaces.Services;

public interface IInventoryService
{
    Task<List<CategoryDto>> GetCategoriesAsync();
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto);

    Task<List<SupplierDto>> GetSuppliersAsync();
    Task<SupplierDto?> GetSupplierByIdAsync(int id);
    Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto);
    Task<SupplierDto> UpdateSupplierAsync(int id, UpdateSupplierDto dto);

    Task<List<WarehouseDto>> GetWarehousesAsync();
    Task<WarehouseDto> CreateWarehouseAsync(CreateWarehouseDto dto);

    Task<PagedResult<ProductDto>> GetProductsAsync(PagedRequest request, int? categoryId = null, int? warehouseId = null);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductDto dto);
    Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto);
    Task DeleteProductAsync(int id);
    Task<List<ProductDto>> SearchProductsAsync(string term);
    Task<List<ProductDto>> GetLowStockProductsAsync();

    Task<PagedResult<StockTransactionDto>> GetTransactionsAsync(PagedRequest request, int? productId = null);
    Task<StockTransactionDto> CreateTransactionAsync(CreateStockTransactionDto dto);
    Task<StockSummaryDto> GetStockSummaryAsync();
    Task<byte[]> ExportInventoryReportAsync(string format);
}
