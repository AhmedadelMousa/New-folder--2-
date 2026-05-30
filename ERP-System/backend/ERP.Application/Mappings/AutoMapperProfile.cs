using AutoMapper;
using ERP.Application.DTOs.Auth;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Accounting;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Installments;
using ERP.Domain.Entities.Auth;
using ERP.Domain.Entities.HR;
using ERP.Domain.Entities.Accounting;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Entities.Installments;

namespace ERP.Application.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Auth
        CreateMap<User, UserDto>()
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));

        // HR
        CreateMap<Department, DepartmentDto>()
            .ForMember(d => d.EmployeeCount, o => o.MapFrom(s => s.Employees.Count(e => e.IsActive && !e.IsDeleted)));
        CreateMap<CreateDepartmentDto, Department>();
        CreateMap<UpdateDepartmentDto, Department>();

        CreateMap<Employee, EmployeeDto>()
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department.Name))
            .ForMember(d => d.EmploymentType, o => o.MapFrom(s => s.EmploymentType.ToString()))
            .ForMember(d => d.HasOvertime, o => o.MapFrom(s => s.OvertimeRule != null && s.OvertimeRule.HasOvertime))
            .ForMember(d => d.OvertimeThresholdHours, o => o.MapFrom(s => s.OvertimeRule != null ? s.OvertimeRule.OvertimeThresholdHours : 8))
            .ForMember(d => d.OvertimeMultiplier, o => o.MapFrom(s => s.OvertimeRule != null ? s.OvertimeRule.OvertimeMultiplier : 1.5m));
        CreateMap<CreateEmployeeDto, Employee>();
        CreateMap<UpdateEmployeeDto, Employee>();

        CreateMap<Attendance, AttendanceDto>()
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s => s.Employee.FullName))
            .ForMember(d => d.EmployeeCode, o => o.MapFrom(s => s.Employee.EmployeeCode))
            .ForMember(d => d.CheckIn, o => o.MapFrom(s => s.CheckIn.HasValue ? s.CheckIn.Value.ToString(@"hh\:mm") : null))
            .ForMember(d => d.CheckOut, o => o.MapFrom(s => s.CheckOut.HasValue ? s.CheckOut.Value.ToString(@"hh\:mm") : null));

        CreateMap<OvertimeRule, OvertimeRuleDto>()
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s => s.Employee.FullName))
            .ForMember(d => d.OvertimeType, o => o.MapFrom(s => s.OvertimeType.ToString()));
        CreateMap<CreateUpdateOvertimeRuleDto, OvertimeRule>();

        CreateMap<Salary, SalaryDto>()
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s => s.Employee.FullName))
            .ForMember(d => d.EmployeeCode, o => o.MapFrom(s => s.Employee.EmployeeCode))
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Employee.Department.Name));

        // Accounting
        CreateMap<AccountCategory, AccountCategoryDto>()
            .ForMember(d => d.AccountType, o => o.MapFrom(s => s.AccountType.ToString()))
            .ForMember(d => d.AccountCount, o => o.MapFrom(s => s.Accounts.Count));
        CreateMap<CreateAccountCategoryDto, AccountCategory>();

        CreateMap<Account, AccountDto>()
            .ForMember(d => d.AccountType, o => o.MapFrom(s => s.AccountType.ToString()))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.ParentAccountName, o => o.MapFrom(s => s.ParentAccount != null ? s.ParentAccount.Name : null))
            .ForMember(d => d.CurrentBalance, o => o.Ignore())
            .ForMember(d => d.ChildAccounts, o => o.MapFrom(s => s.ChildAccounts));

        CreateMap<Account, AccountSummaryDto>()
            .ForMember(d => d.AccountType, o => o.MapFrom(s => s.AccountType.ToString()))
            .ForMember(d => d.CurrentBalance, o => o.Ignore());

        CreateMap<CreateAccountDto, Account>();
        CreateMap<UpdateAccountDto, Account>();

        CreateMap<JournalEntryLine, JournalEntryLineDto>()
            .ForMember(d => d.AccountCode, o => o.MapFrom(s => s.Account.Code))
            .ForMember(d => d.AccountName, o => o.MapFrom(s => s.Account.Name));
        CreateMap<CreateJournalEntryLineDto, JournalEntryLine>();

        CreateMap<JournalEntry, JournalEntryDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.FiscalMonthName, o => o.MapFrom(s => s.FiscalMonth != null ? s.FiscalMonth.Name : null));
        CreateMap<CreateJournalEntryDto, JournalEntry>();

        CreateMap<FiscalMonth, FiscalMonthDto>()
            .ForMember(d => d.JournalEntryCount, o => o.MapFrom(s => s.JournalEntries.Count))
            .ForMember(d => d.TotalDebit, o => o.MapFrom(s => s.JournalEntries.Sum(j => j.TotalDebit)))
            .ForMember(d => d.TotalCredit, o => o.MapFrom(s => s.JournalEntries.Sum(j => j.TotalCredit)));
        CreateMap<CreateFiscalMonthDto, FiscalMonth>();

        // Inventory
        CreateMap<Category, CategoryDto>()
            .ForMember(d => d.ProductCount, o => o.MapFrom(s => s.Products.Count(p => p.IsActive && !p.IsDeleted)));
        CreateMap<CreateCategoryDto, Category>();

        CreateMap<Supplier, SupplierDto>()
            .ForMember(d => d.ProductCount, o => o.MapFrom(s => s.Products.Count));
        CreateMap<CreateSupplierDto, Supplier>();
        CreateMap<UpdateSupplierDto, Supplier>();

        CreateMap<Warehouse, WarehouseDto>()
            .ForMember(d => d.ProductCount, o => o.MapFrom(s => s.Products.Count));
        CreateMap<CreateWarehouseDto, Warehouse>();

        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.SupplierName, o => o.MapFrom(s => s.Supplier != null ? s.Supplier.Name : null))
            .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name : null));
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();

        CreateMap<StockTransaction, StockTransactionDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
            .ForMember(d => d.ProductCode, o => o.MapFrom(s => s.Product.Code))
            .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name : null))
            .ForMember(d => d.Type, o => o.MapFrom(s => s.Type.ToString()));
        CreateMap<CreateStockTransactionDto, StockTransaction>();

        // Installments
        CreateMap<Client, ClientDto>()
            .ForMember(d => d.ApartmentCount, o => o.MapFrom(s => s.Apartments.Count))
            .ForMember(d => d.TotalOwed, o => o.Ignore())
            .ForMember(d => d.TotalPaid, o => o.Ignore());
        CreateMap<CreateClientDto, Client>();
        CreateMap<UpdateClientDto, Client>();

        CreateMap<Apartment, ApartmentDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.ClientName, o => o.MapFrom(s => s.Client != null ? s.Client.FullName : null))
            .ForMember(d => d.TotalPaid, o => o.Ignore())
            .ForMember(d => d.TotalRemaining, o => o.Ignore());
        CreateMap<CreateApartmentDto, Apartment>();
        CreateMap<UpdateApartmentDto, Apartment>();

        CreateMap<InstallmentPlan, InstallmentPlanDto>()
            .ForMember(d => d.ApartmentUnit, o => o.MapFrom(s => s.Apartment.UnitNumber))
            .ForMember(d => d.ClientName, o => o.MapFrom(s => s.Apartment.Client != null ? s.Apartment.Client.FullName : null));
        CreateMap<CreateInstallmentPlanDto, InstallmentPlan>();

        CreateMap<Installment, InstallmentDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        CreateMap<Payment, PaymentDto>()
            .ForMember(d => d.InstallmentNumber, o => o.MapFrom(s => s.Installment.InstallmentNumber))
            .ForMember(d => d.ApartmentUnit, o => o.MapFrom(s => s.Installment.InstallmentPlan.Apartment.UnitNumber))
            .ForMember(d => d.ClientName, o => o.MapFrom(s => s.Installment.InstallmentPlan.Apartment.Client != null ? s.Installment.InstallmentPlan.Apartment.Client.FullName : null));
        CreateMap<CreatePaymentDto, Payment>();
    }
}
