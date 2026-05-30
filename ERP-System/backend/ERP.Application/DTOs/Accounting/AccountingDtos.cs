using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Accounting;

public class AccountCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? NameAr { get; set; }
    public string AccountType { get; set; } = "";
    public int AccountCount { get; set; }
}

public record CreateAccountCategoryDto(string Name, string? NameAr, AccountType AccountType, string? Description);

public class AccountDto
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? NameAr { get; set; }
    public string AccountType { get; set; } = "";
    public bool IsActive { get; set; }
    public bool AllowPosting { get; set; }
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public int? ParentAccountId { get; set; }
    public string? ParentAccountName { get; set; }
    public decimal CurrentBalance { get; set; }
    public List<AccountDto> ChildAccounts { get; set; } = new();
}

public class AccountSummaryDto
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string AccountType { get; set; } = "";
    public decimal CurrentBalance { get; set; }
    public bool IsActive { get; set; }
}

public record CreateAccountDto(
    string Code,
    string Name,
    string? NameAr,
    AccountType AccountType,
    bool AllowPosting,
    string? Description,
    int CategoryId,
    int? ParentAccountId
);

public record UpdateAccountDto(
    string Name,
    string? NameAr,
    string? Description,
    bool IsActive,
    bool AllowPosting
);

public class JournalEntryLineDto
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string AccountCode { get; set; } = "";
    public string AccountName { get; set; } = "";
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Description { get; set; }
    public string? CostCenter { get; set; }
}

public record CreateJournalEntryLineDto(
    int AccountId,
    decimal Debit,
    decimal Credit,
    string? Description,
    string? CostCenter
);

public class JournalEntryDto
{
    public int Id { get; set; }
    public string EntryNumber { get; set; } = "";
    public DateTime EntryDate { get; set; }
    public string Description { get; set; } = "";
    public string? Reference { get; set; }
    public string Status { get; set; } = "";
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public string? Notes { get; set; }
    public int? FiscalMonthId { get; set; }
    public string? FiscalMonthName { get; set; }
    public List<JournalEntryLineDto> Lines { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
}

public record CreateJournalEntryDto(
    DateTime EntryDate,
    string Description,
    string? Reference,
    string? Notes,
    int? FiscalMonthId,
    List<CreateJournalEntryLineDto> Lines
);

public class FiscalMonthDto
{
    public int Id { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public string Name { get; set; } = "";
    public bool IsClosed { get; set; }
    public DateTime? ClosedAt { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int JournalEntryCount { get; set; }
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
}

public record CreateFiscalMonthDto(int Month, int Year, string Name, DateTime StartDate, DateTime EndDate);

public class TrialBalanceDto
{
    public string AccountCode { get; set; } = "";
    public string AccountName { get; set; } = "";
    public string AccountType { get; set; } = "";
    public decimal OpeningDebit { get; set; }
    public decimal OpeningCredit { get; set; }
    public decimal PeriodDebit { get; set; }
    public decimal PeriodCredit { get; set; }
    public decimal ClosingDebit { get; set; }
    public decimal ClosingCredit { get; set; }
}

public class AccountStatementDto
{
    public string AccountCode { get; set; } = "";
    public string AccountName { get; set; } = "";
    public decimal OpeningBalance { get; set; }
    public List<AccountTransactionDto> Transactions { get; set; } = new();
    public decimal ClosingBalance { get; set; }
}

public class AccountTransactionDto
{
    public DateTime Date { get; set; }
    public string EntryNumber { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public decimal Balance { get; set; }
}

public class IncomeStatementDto
{
    public decimal TotalRevenue { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetIncome { get; set; }
    public List<AccountSummaryDto> RevenueAccounts { get; set; } = new();
    public List<AccountSummaryDto> ExpenseAccounts { get; set; } = new();
}
