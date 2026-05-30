using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers.Inventory;

[ApiController]
[Route("api/inventory/[controller]")]
[Authorize(Roles = "Admin,WarehouseManager")]
public class ProductsController : ControllerBase
{
    private readonly IInventoryService _svc;
    public ProductsController(IInventoryService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest request, [FromQuery] int? categoryId, [FromQuery] int? warehouseId)
    {
        var result = await _svc.GetProductsAsync(request, categoryId, warehouseId);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _svc.GetProductByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(new { success = true, data = result });
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        var result = await _svc.SearchProductsAsync(term);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var result = await _svc.GetLowStockProductsAsync();
        return Ok(new { success = true, data = result });
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _svc.GetStockSummaryAsync();
        return Ok(new { success = true, data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var result = await _svc.CreateProductAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, new { success = true, data = result });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var result = await _svc.UpdateProductAsync(id, dto);
        return Ok(new { success = true, data = result });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _svc.DeleteProductAsync(id);
        return Ok(new { success = true, message = "Product deleted." });
    }

    // Transactions
    [HttpGet("/api/inventory/transactions")]
    public async Task<IActionResult> GetTransactions([FromQuery] PagedRequest request, [FromQuery] int? productId)
    {
        var result = await _svc.GetTransactionsAsync(request, productId);
        return Ok(new { success = true, data = result });
    }

    [HttpPost("/api/inventory/transactions")]
    public async Task<IActionResult> CreateTransaction([FromBody] CreateStockTransactionDto dto)
    {
        var result = await _svc.CreateTransactionAsync(dto);
        return Ok(new { success = true, data = result });
    }

    // Categories, Suppliers, Warehouses
    [HttpGet("/api/inventory/categories")]
    public async Task<IActionResult> GetCategories()
        => Ok(new { success = true, data = await _svc.GetCategoriesAsync() });

    [HttpPost("/api/inventory/categories")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
        => Ok(new { success = true, data = await _svc.CreateCategoryAsync(dto) });

    [HttpGet("/api/inventory/suppliers")]
    public async Task<IActionResult> GetSuppliers()
        => Ok(new { success = true, data = await _svc.GetSuppliersAsync() });

    [HttpPost("/api/inventory/suppliers")]
    public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierDto dto)
        => Ok(new { success = true, data = await _svc.CreateSupplierAsync(dto) });

    [HttpGet("/api/inventory/warehouses")]
    public async Task<IActionResult> GetWarehouses()
        => Ok(new { success = true, data = await _svc.GetWarehousesAsync() });

    [HttpPost("/api/inventory/warehouses")]
    public async Task<IActionResult> CreateWarehouse([FromBody] CreateWarehouseDto dto)
        => Ok(new { success = true, data = await _svc.CreateWarehouseAsync(dto) });

    [HttpGet("/api/inventory/export")]
    public async Task<IActionResult> Export([FromQuery] string format = "excel")
    {
        var bytes = await _svc.ExportInventoryReportAsync(format);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Inventory.xlsx");
    }
}
