using ERP.Application.DTOs.Accounting;
using ERP.Application.DTOs.Common;

namespace ERP.Application.Interfaces.Services;

public interface IAccountingService
{
    // Account Categories
    Task<List<AccountCategoryDto>> GetCategoriesAsync();
    Task<AccountCategoryDto> CreateCategoryAsync(CreateAccountCategoryDto dto);

    // Accounts (Chart of Accounts)
    Task<List<AccountDto>> GetAccountTreeAsync();
    Task<PagedResult<AccountSummaryDto>> GetAccountsAsync(PagedRequest request);
    Task<AccountDto?> GetAccountByIdAsync(int id);
    Task<AccountDto> CreateAccountAsync(CreateAccountDto dto);
    Task<AccountDto> UpdateAccountAsync(int id, UpdateAccountDto dto);
    Task DeleteAccountAsync(int id);
    Task<List<AccountSummaryDto>> SearchAccountsAsync(string term);

    // Journal Entries
    Task<PagedResult<JournalEntryDto>> GetJournalEntriesAsync(PagedRequest request, int? month = null, int? year = null);
    Task<JournalEntryDto?> GetJournalEntryByIdAsync(int id);
    Task<JournalEntryDto> CreateJournalEntryAsync(CreateJournalEntryDto dto);
    Task<JournalEntryDto> PostJournalEntryAsync(int id);
    Task ReverseJournalEntryAsync(int id);
    Task DeleteJournalEntryAsync(int id);

    // Fiscal Months
    Task<List<FiscalMonthDto>> GetFiscalMonthsAsync();
    Task<FiscalMonthDto> CreateFiscalMonthAsync(CreateFiscalMonthDto dto);
    Task CloseFiscalMonthAsync(int id);

    // Reports
    Task<List<TrialBalanceDto>> GetTrialBalanceAsync(int? month = null, int? year = null);
    Task<AccountStatementDto> GetAccountStatementAsync(int accountId, DateTime? from = null, DateTime? to = null);
    Task<IncomeStatementDto> GetIncomeStatementAsync(int month, int year);
    Task<byte[]> ExportTrialBalanceAsync(int month, int year, string format);
    Task<byte[]> ExportJournalEntriesAsync(int month, int year, string format);
}
