using ERP.Domain.Entities.Auth;
using ERP.Domain.Entities.HR;
using ERP.Domain.Entities.Accounting;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Entities.Installments;
using ERP.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (!await context.Users.AnyAsync())
        {
            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@erp.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                FullName = "System Administrator",
                Role = UserRole.Admin,
                IsActive = true
            };
            var hrUser = new User
            {
                Username = "hr",
                Email = "hr@erp.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Hr@123456"),
                FullName = "HR Manager",
                Role = UserRole.HR,
                IsActive = true
            };
            var accountant = new User
            {
                Username = "accountant",
                Email = "accountant@erp.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Account@123"),
                FullName = "Chief Accountant",
                Role = UserRole.Accountant,
                IsActive = true
            };
            var warehouse = new User
            {
                Username = "warehouse",
                Email = "warehouse@erp.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Warehouse@123"),
                FullName = "Warehouse Manager",
                Role = UserRole.WarehouseManager,
                IsActive = true
            };
            await context.Users.AddRangeAsync(adminUser, hrUser, accountant, warehouse);
        }

        if (!await context.Departments.AnyAsync())
        {
            var departments = new List<Department>
            {
                new() { Name = "Administration", Description = "Admin Department", ManagerName = "Ahmed Ali" },
                new() { Name = "Engineering", Description = "Technical Department", ManagerName = "Mohamed Hassan" },
                new() { Name = "Accounting", Description = "Finance Department", ManagerName = "Sara Ahmed" },
                new() { Name = "Sales", Description = "Sales Department", ManagerName = "Omar Khaled" },
                new() { Name = "Warehouse", Description = "Warehouse Department", ManagerName = "Khaled Mahmoud" }
            };
            await context.Departments.AddRangeAsync(departments);
            await context.SaveChangesAsync();

            var employees = new List<Employee>
            {
                new() { EmployeeCode = "EMP001", FullName = "Ahmed Mohamed", Email = "ahmed@company.com", DepartmentId = 1, BaseSalary = 8000, HireDate = new DateTime(2020, 1, 1), StandardDailyHours = 8 },
                new() { EmployeeCode = "EMP002", FullName = "Sara Hassan", Email = "sara@company.com", DepartmentId = 3, BaseSalary = 7500, HireDate = new DateTime(2021, 3, 15), StandardDailyHours = 8 },
                new() { EmployeeCode = "EMP003", FullName = "Mohamed Ali", Email = "mali@company.com", DepartmentId = 2, BaseSalary = 9000, HireDate = new DateTime(2019, 6, 1), StandardDailyHours = 8 },
                new() { EmployeeCode = "EMP004", FullName = "Fatima Khaled", Email = "fatima@company.com", DepartmentId = 4, BaseSalary = 6500, HireDate = new DateTime(2022, 1, 10), StandardDailyHours = 8 },
                new() { EmployeeCode = "EMP005", FullName = "Omar Sayed", Email = "omar@company.com", DepartmentId = 5, BaseSalary = 5500, HireDate = new DateTime(2021, 9, 1), StandardDailyHours = 8 }
            };
            await context.Employees.AddRangeAsync(employees);
            await context.SaveChangesAsync();

            var overtimeRules = new List<OvertimeRule>
            {
                new() { EmployeeId = 1, HasOvertime = true, OvertimeThresholdHours = 8, OvertimeMultiplier = 1.5m, OvertimeType = OvertimeType.AfterHours, MaxOvertimeHoursPerDay = 4, MaxOvertimeHoursPerMonth = 60 },
                new() { EmployeeId = 2, HasOvertime = false, OvertimeThresholdHours = 8, OvertimeMultiplier = 1.5m, OvertimeType = OvertimeType.None, MaxOvertimeHoursPerDay = 0, MaxOvertimeHoursPerMonth = 0 },
                new() { EmployeeId = 3, HasOvertime = true, OvertimeThresholdHours = 8, OvertimeMultiplier = 2.0m, OvertimeType = OvertimeType.AfterHours, MaxOvertimeHoursPerDay = 3, MaxOvertimeHoursPerMonth = 40 }
            };
            await context.OvertimeRules.AddRangeAsync(overtimeRules);
        }

        if (!await context.AccountCategories.AnyAsync())
        {
            var categories = new List<AccountCategory>
            {
                new() { Name = "Current Assets", NameAr = "الأصول المتداولة", AccountType = AccountType.Asset },
                new() { Name = "Fixed Assets", NameAr = "الأصول الثابتة", AccountType = AccountType.Asset },
                new() { Name = "Current Liabilities", NameAr = "الخصوم المتداولة", AccountType = AccountType.Liability },
                new() { Name = "Long-term Liabilities", NameAr = "الخصوم طويلة الأجل", AccountType = AccountType.Liability },
                new() { Name = "Equity", NameAr = "حقوق الملكية", AccountType = AccountType.Equity },
                new() { Name = "Revenue", NameAr = "الإيرادات", AccountType = AccountType.Revenue },
                new() { Name = "Expenses", NameAr = "المصروفات", AccountType = AccountType.Expense }
            };
            await context.AccountCategories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            var accounts = new List<Account>
            {
                new() { Code = "1000", Name = "Cash", NameAr = "النقد", AccountType = AccountType.Asset, CategoryId = 1, AllowPosting = true },
                new() { Code = "1100", Name = "Bank", NameAr = "البنك", AccountType = AccountType.Asset, CategoryId = 1, AllowPosting = true },
                new() { Code = "1200", Name = "Accounts Receivable", NameAr = "المدينون", AccountType = AccountType.Asset, CategoryId = 1, AllowPosting = true },
                new() { Code = "1300", Name = "Inventory", NameAr = "المخزون", AccountType = AccountType.Asset, CategoryId = 1, AllowPosting = true },
                new() { Code = "2000", Name = "Fixed Assets", NameAr = "الأصول الثابتة", AccountType = AccountType.Asset, CategoryId = 2, AllowPosting = false },
                new() { Code = "2100", Name = "Equipment", NameAr = "المعدات", AccountType = AccountType.Asset, CategoryId = 2, AllowPosting = true, ParentAccountId = null },
                new() { Code = "3000", Name = "Accounts Payable", NameAr = "الدائنون", AccountType = AccountType.Liability, CategoryId = 3, AllowPosting = true },
                new() { Code = "3100", Name = "Salaries Payable", NameAr = "مستحقات الرواتب", AccountType = AccountType.Liability, CategoryId = 3, AllowPosting = true },
                new() { Code = "4000", Name = "Owner Equity", NameAr = "حقوق الملكية", AccountType = AccountType.Equity, CategoryId = 5, AllowPosting = true },
                new() { Code = "5000", Name = "Sales Revenue", NameAr = "إيرادات المبيعات", AccountType = AccountType.Revenue, CategoryId = 6, AllowPosting = true },
                new() { Code = "5100", Name = "Service Revenue", NameAr = "إيرادات الخدمات", AccountType = AccountType.Revenue, CategoryId = 6, AllowPosting = true },
                new() { Code = "6000", Name = "Salaries Expense", NameAr = "مصروف الرواتب", AccountType = AccountType.Expense, CategoryId = 7, AllowPosting = true },
                new() { Code = "6100", Name = "Rent Expense", NameAr = "مصروف الإيجار", AccountType = AccountType.Expense, CategoryId = 7, AllowPosting = true },
                new() { Code = "6200", Name = "Utilities Expense", NameAr = "مصروف المرافق", AccountType = AccountType.Expense, CategoryId = 7, AllowPosting = true }
            };
            await context.Accounts.AddRangeAsync(accounts);
        }

        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "Electronics", Description = "Electronic devices and accessories" },
                new() { Name = "Office Supplies", Description = "Stationery and office items" },
                new() { Name = "Raw Materials", Description = "Production raw materials" },
                new() { Name = "Finished Goods", Description = "Ready-to-sell products" }
            };
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            var suppliers = new List<Supplier>
            {
                new() { Name = "Tech Supplier Co.", ContactPerson = "Ahmed Samir", Phone = "01012345678", Email = "tech@supplier.com" },
                new() { Name = "Office World", ContactPerson = "Mona Hassan", Phone = "01098765432", Email = "office@world.com" }
            };
            await context.Suppliers.AddRangeAsync(suppliers);
            await context.SaveChangesAsync();

            var warehouse = new Warehouse { Name = "Main Warehouse", Location = "Cairo", ManagerName = "Khaled" };
            await context.Warehouses.AddAsync(warehouse);
            await context.SaveChangesAsync();

            var products = new List<Product>
            {
                new() { Code = "PRD001", Name = "Laptop Dell 15", CategoryId = 1, SupplierId = 1, WarehouseId = 1, CostPrice = 8000, SalePrice = 10000, CurrentStock = 25, MinStockLevel = 5 },
                new() { Code = "PRD002", Name = "Office Chair", CategoryId = 2, SupplierId = 2, WarehouseId = 1, CostPrice = 800, SalePrice = 1200, CurrentStock = 3, MinStockLevel = 5 },
                new() { Code = "PRD003", Name = "A4 Paper Ream", CategoryId = 2, SupplierId = 2, WarehouseId = 1, CostPrice = 40, SalePrice = 60, CurrentStock = 200, MinStockLevel = 50 },
                new() { Code = "PRD004", Name = "Printer HP", CategoryId = 1, SupplierId = 1, WarehouseId = 1, CostPrice = 2000, SalePrice = 2800, CurrentStock = 2, MinStockLevel = 3 }
            };
            await context.Products.AddRangeAsync(products);
        }

        if (!await context.Clients.AnyAsync())
        {
            var clients = new List<Client>
            {
                new() { FullName = "Ahmed Kamal", NationalId = "29801010123456", Phone = "01012345678", Email = "ahmed.k@mail.com", Address = "Cairo, Egypt" },
                new() { FullName = "Mona Saleh", NationalId = "29901020234567", Phone = "01087654321", Email = "mona.s@mail.com", Address = "Alexandria, Egypt" },
                new() { FullName = "Omar Farouk", NationalId = "30001030345678", Phone = "01156789012", Email = "omar.f@mail.com", Address = "Giza, Egypt" }
            };
            await context.Clients.AddRangeAsync(clients);
            await context.SaveChangesAsync();

            var apartments = new List<Apartment>
            {
                new() { UnitNumber = "A-101", Building = "Tower A", Floor = "1st", Location = "New Cairo", Area = 120, TotalPrice = 1500000, Status = ApartmentStatus.Sold, ClientId = 1 },
                new() { UnitNumber = "A-201", Building = "Tower A", Floor = "2nd", Location = "New Cairo", Area = 150, TotalPrice = 2000000, Status = ApartmentStatus.Sold, ClientId = 2 },
                new() { UnitNumber = "B-101", Building = "Tower B", Floor = "1st", Location = "6th October", Area = 100, TotalPrice = 1200000, Status = ApartmentStatus.Available }
            };
            await context.Apartments.AddRangeAsync(apartments);
            await context.SaveChangesAsync();

            var plan1 = new InstallmentPlan
            {
                ApartmentId = 1, TotalAmount = 1500000, DownPayment = 300000,
                RemainingAmount = 1200000, NumberOfInstallments = 24,
                InstallmentAmount = 50000, StartDate = new DateTime(2024, 1, 1), IntervalDays = 30
            };
            await context.InstallmentPlans.AddAsync(plan1);
            await context.SaveChangesAsync();

            var installments = Enumerable.Range(1, 24).Select(i => new Installment
            {
                InstallmentPlanId = plan1.Id,
                InstallmentNumber = i,
                Amount = 50000,
                PaidAmount = i <= 4 ? 50000 : 0,
                DueDate = plan1.StartDate.AddMonths(i - 1),
                Status = i <= 4 ? InstallmentStatus.Paid : (plan1.StartDate.AddMonths(i - 1) < DateTime.Today ? InstallmentStatus.Overdue : InstallmentStatus.Pending)
            }).ToList();
            await context.Installments.AddRangeAsync(installments);
        }

        await context.SaveChangesAsync();
    }
}
