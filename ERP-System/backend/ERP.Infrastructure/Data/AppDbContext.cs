using Microsoft.EntityFrameworkCore;
using ERP.Domain.Entities.Auth;
using ERP.Domain.Entities.HR;
using ERP.Domain.Entities.Accounting;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Entities.Installments;
using ERP.Domain.Common;

namespace ERP.Infrastructure.Data;

public class AppDbContext : DbContext
{
    private readonly IExcelStore? _store;

    public AppDbContext(DbContextOptions<AppDbContext> options, IExcelStore? store = null) : base(options)
        => _store = store;

    // Auth
    public DbSet<User> Users => Set<User>();

    // HR
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<OvertimeRule> OvertimeRules => Set<OvertimeRule>();
    public DbSet<Salary> Salaries => Set<Salary>();

    // Accounting
    public DbSet<AccountCategory> AccountCategories => Set<AccountCategory>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<JournalEntryLine> JournalEntryLines => Set<JournalEntryLine>();
    public DbSet<FiscalMonth> FiscalMonths => Set<FiscalMonth>();

    // Inventory
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();

    // Installments
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Apartment> Apartments => Set<Apartment>();
    public DbSet<InstallmentPlan> InstallmentPlans => Set<InstallmentPlan>();
    public DbSet<Installment> Installments => Set<Installment>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Global soft delete filter
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(AppDbContext)
                    .GetMethod(nameof(SetSoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
                    .MakeGenericMethod(entityType.ClrType);
                method.Invoke(null, new object[] { builder });
            }
        }

        // HR
        builder.Entity<Employee>()
            .HasOne(e => e.OvertimeRule)
            .WithOne(o => o.Employee)
            .HasForeignKey<OvertimeRule>(o => o.EmployeeId);

        builder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Salary>()
            .HasIndex(s => new { s.EmployeeId, s.Month, s.Year }).IsUnique();

        builder.Entity<Attendance>()
            .HasIndex(a => new { a.EmployeeId, a.AttendanceDate }).IsUnique();

        // Accounting
        builder.Entity<Account>()
            .HasOne(a => a.ParentAccount)
            .WithMany(a => a.ChildAccounts)
            .HasForeignKey(a => a.ParentAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<JournalEntryLine>()
            .HasOne(l => l.JournalEntry)
            .WithMany(j => j.Lines)
            .HasForeignKey(l => l.JournalEntryId)
            .OnDelete(DeleteBehavior.Cascade);

        // Decimal precision
        builder.Entity<Employee>().Property(e => e.BaseSalary).HasPrecision(18, 2);
        builder.Entity<Salary>().Property(s => s.BaseSalary).HasPrecision(18, 2);
        builder.Entity<Salary>().Property(s => s.NetSalary).HasPrecision(18, 2);
        builder.Entity<Salary>().Property(s => s.OvertimeAmount).HasPrecision(18, 2);
        builder.Entity<JournalEntryLine>().Property(l => l.Debit).HasPrecision(18, 2);
        builder.Entity<JournalEntryLine>().Property(l => l.Credit).HasPrecision(18, 2);
        builder.Entity<Product>().Property(p => p.CostPrice).HasPrecision(18, 2);
        builder.Entity<Product>().Property(p => p.SalePrice).HasPrecision(18, 2);
        builder.Entity<Product>().Property(p => p.CurrentStock).HasPrecision(18, 3);
        builder.Entity<Apartment>().Property(a => a.TotalPrice).HasPrecision(18, 2);
        builder.Entity<Apartment>().Property(a => a.Area).HasPrecision(10, 2);
        builder.Entity<InstallmentPlan>().Property(p => p.TotalAmount).HasPrecision(18, 2);
        builder.Entity<InstallmentPlan>().Property(p => p.DownPayment).HasPrecision(18, 2);
        builder.Entity<Installment>().Property(i => i.Amount).HasPrecision(18, 2);
        builder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 2);
    }

    private static void SetSoftDeleteFilter<T>(ModelBuilder builder) where T : BaseEntity
    {
        builder.Entity<T>().HasQueryFilter(e => !e.IsDeleted);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = DateTime.UtcNow;
        }
        var result = await base.SaveChangesAsync(cancellationToken);

        // Persist the whole dataset back to the Excel workbook after any change.
        if (_store is { IsLoading: false } && result > 0)
            _store.SaveFrom(this);

        return result;
    }
}
