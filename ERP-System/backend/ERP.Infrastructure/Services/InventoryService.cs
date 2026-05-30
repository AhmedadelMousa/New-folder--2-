using AutoMapper;
using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.Inventory;
using ERP.Application.Interfaces.Services;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Enums;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IExcelService _excel;

    public InventoryService(AppDbContext db, IMapper mapper, IExcelService excel)
    {
        _db = db;
        _mapper = mapper;
        _excel = excel;
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        var cats = await _db.Categories
            .Include(c => c.Products.Where(p => p.IsActive && !p.IsDeleted))
            .Where(c => !c.IsDeleted)
            .ToListAsync();
        return _mapper.Map<List<CategoryDto>>(cats);
    }

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
    {
        var cat = _mapper.Map<Category>(dto);
        _db.Categories.Add(cat);
        await _db.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(cat);
    }

    public async Task<List<SupplierDto>> GetSuppliersAsync()
    {
        var suppliers = await _db.Suppliers
            .Include(s => s.Products)
            .Where(s => !s.IsDeleted)
            .ToListAsync();
        return _mapper.Map<List<SupplierDto>>(suppliers);
    }

    public async Task<SupplierDto?> GetSupplierByIdAsync(int id)
    {
        var s = await _db.Suppliers.Include(x => x.Products).FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        return s == null ? null : _mapper.Map<SupplierDto>(s);
    }

    public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto)
    {
        var s = _mapper.Map<Supplier>(dto);
        _db.Suppliers.Add(s);
        await _db.SaveChangesAsync();
        return _mapper.Map<SupplierDto>(s);
    }

    public async Task<SupplierDto> UpdateSupplierAsync(int id, UpdateSupplierDto dto)
    {
        var s = await _db.Suppliers.FindAsync(id) ?? throw new KeyNotFoundException("Supplier not found.");
        _mapper.Map(dto, s);
        s.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (await GetSupplierByIdAsync(id))!;
    }

    public async Task<List<WarehouseDto>> GetWarehousesAsync()
    {
        var warehouses = await _db.Warehouses
            .Include(w => w.Products)
            .Where(w => !w.IsDeleted)
            .ToListAsync();
        return _mapper.Map<List<WarehouseDto>>(warehouses);
    }

    public async Task<WarehouseDto> CreateWarehouseAsync(CreateWarehouseDto dto)
    {
        var w = _mapper.Map<Warehouse>(dto);
        _db.Warehouses.Add(w);
        await _db.SaveChangesAsync();
        return _mapper.Map<WarehouseDto>(w);
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(PagedRequest request, int? categoryId = null, int? warehouseId = null)
    {
        var query = _db.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Warehouse)
            .Where(p => !p.IsDeleted);

        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        if (warehouseId.HasValue) query = query.Where(p => p.WarehouseId == warehouseId.Value);
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var t = request.SearchTerm.ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(t) || p.Code.ToLower().Contains(t) || p.Barcode!.Contains(t));
        }

        var total = await query.CountAsync();
        var items = await query.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize).ToListAsync();
        return new PagedResult<ProductDto>(_mapper.Map<List<ProductDto>>(items), total, request.PageNumber, request.PageSize,
            (int)Math.Ceiling(total / (double)request.PageSize));
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var p = await _db.Products
            .Include(x => x.Category).Include(x => x.Supplier).Include(x => x.Warehouse)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        return p == null ? null : _mapper.Map<ProductDto>(p);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
    {
        if (await _db.Products.AnyAsync(p => p.Code == dto.Code && !p.IsDeleted))
            throw new ArgumentException($"Product code {dto.Code} already exists.");
        var p = _mapper.Map<Product>(dto);
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        return (await GetProductByIdAsync(p.Id))!;
    }

    public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto)
    {
        var p = await _db.Products.FindAsync(id) ?? throw new KeyNotFoundException("Product not found.");
        _mapper.Map(dto, p);
        p.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (await GetProductByIdAsync(id))!;
    }

    public async Task DeleteProductAsync(int id)
    {
        var p = await _db.Products.FindAsync(id) ?? throw new KeyNotFoundException("Product not found.");
        p.IsDeleted = true;
        await _db.SaveChangesAsync();
    }

    public async Task<List<ProductDto>> SearchProductsAsync(string term)
    {
        var t = term.ToLower();
        var products = await _db.Products
            .Include(p => p.Category).Include(p => p.Supplier).Include(p => p.Warehouse)
            .Where(p => !p.IsDeleted && p.IsActive && (p.Name.ToLower().Contains(t) || p.Code.ToLower().Contains(t)))
            .Take(20).ToListAsync();
        return _mapper.Map<List<ProductDto>>(products);
    }

    public async Task<List<ProductDto>> GetLowStockProductsAsync()
    {
        var products = await _db.Products
            .Include(p => p.Category).Include(p => p.Supplier).Include(p => p.Warehouse)
            .Where(p => !p.IsDeleted && p.IsActive && p.CurrentStock <= p.MinStockLevel)
            .ToListAsync();
        return _mapper.Map<List<ProductDto>>(products);
    }

    public async Task<PagedResult<StockTransactionDto>> GetTransactionsAsync(PagedRequest request, int? productId = null)
    {
        var query = _db.StockTransactions
            .Include(t => t.Product).Include(t => t.Warehouse)
            .Where(t => !t.IsDeleted);

        if (productId.HasValue) query = query.Where(t => t.ProductId == productId.Value);

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(t => t.TransactionDate)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize).ToListAsync();

        return new PagedResult<StockTransactionDto>(_mapper.Map<List<StockTransactionDto>>(items),
            total, request.PageNumber, request.PageSize,
            (int)Math.Ceiling(total / (double)request.PageSize));
    }

    public async Task<StockTransactionDto> CreateTransactionAsync(CreateStockTransactionDto dto)
    {
        var product = await _db.Products.FindAsync(dto.ProductId)
            ?? throw new KeyNotFoundException("Product not found.");

        var stockBefore = product.CurrentStock;
        if (dto.Type == TransactionType.Out && product.CurrentStock < dto.Quantity)
            throw new InvalidOperationException("Insufficient stock quantity.");

        product.CurrentStock = dto.Type == TransactionType.In
            ? product.CurrentStock + dto.Quantity
            : product.CurrentStock - dto.Quantity;

        var txn = new StockTransaction
        {
            TransactionNumber = $"STK-{DateTime.UtcNow:yyyyMMddHHmmss}",
            ProductId = dto.ProductId,
            WarehouseId = dto.WarehouseId,
            Type = dto.Type,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            TotalPrice = dto.Quantity * dto.UnitPrice,
            TransactionDate = dto.TransactionDate,
            Reference = dto.Reference,
            Notes = dto.Notes,
            StockBefore = stockBefore,
            StockAfter = product.CurrentStock
        };

        _db.StockTransactions.Add(txn);
        await _db.SaveChangesAsync();

        var loaded = await _db.StockTransactions
            .Include(t => t.Product).Include(t => t.Warehouse)
            .FirstAsync(t => t.Id == txn.Id);
        return _mapper.Map<StockTransactionDto>(loaded);
    }

    public async Task<StockSummaryDto> GetStockSummaryAsync()
    {
        var products = await _db.Products.Include(p => p.Category).Where(p => !p.IsDeleted && p.IsActive).ToListAsync();
        var lowStock = products.Where(p => p.IsLowStock).ToList();
        var outOfStock = products.Where(p => p.CurrentStock == 0).ToList();
        var totalValue = products.Sum(p => p.CurrentStock * p.CostPrice);

        return new StockSummaryDto
        {
            TotalProducts = products.Count, LowStockProducts = lowStock.Count,
            OutOfStockProducts = outOfStock.Count, TotalInventoryValue = totalValue,
            LowStockItems = _mapper.Map<List<ProductDto>>(lowStock)
        };
    }

    public async Task<byte[]> ExportInventoryReportAsync(string format)
    {
        var products = await GetProductsAsync(new PagedRequest(1, 1000));
        return await _excel.ExportToExcelAsync(products.Items, "Inventory Report");
    }
}
