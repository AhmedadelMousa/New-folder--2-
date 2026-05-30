using AutoMapper;
using ERP.Application.DTOs.Accounting;
using ERP.Application.DTOs.Common;
using ERP.Application.Interfaces.Services;
using ERP.Domain.Entities.Accounting;
using ERP.Domain.Enums;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Services;

public class AccountingService : IAccountingService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IExcelService _excel;

    public AccountingService(AppDbContext db, IMapper mapper, IExcelService excel)
    {
        _db = db;
        _mapper = mapper;
        _excel = excel;
    }

    public async Task<List<AccountCategoryDto>> GetCategoriesAsync()
    {
        var cats = await _db.AccountCategories
            .Include(c => c.Accounts)
            .Where(c => !c.IsDeleted)
            .ToListAsync();
        return _mapper.Map<List<AccountCategoryDto>>(cats);
    }

    public async Task<AccountCategoryDto> CreateCategoryAsync(CreateAccountCategoryDto dto)
    {
        var cat = _mapper.Map<AccountCategory>(dto);
        _db.AccountCategories.Add(cat);
        await _db.SaveChangesAsync();
        return _mapper.Map<AccountCategoryDto>(cat);
    }

    public async Task<List<AccountDto>> GetAccountTreeAsync()
    {
        // Load every account so EF relationship-fixup wires ChildAccounts at all
        // depths, then build the tree from the roots (handles arbitrarily deep trees).
        await _db.Accounts
            .Include(a => a.Category)
            .Include(a => a.JournalEntryLines).ThenInclude(l => l.JournalEntry)
            .LoadAsync();

        var roots = await _db.Accounts
            .Where(a => !a.IsDeleted && a.ParentAccountId == null)
            .ToListAsync();

        return roots.Select(MapAccountWithBalance).ToList();
    }

    private AccountDto MapAccountWithBalance(Account account)
    {
        var balance = account.JournalEntryLines
            .Where(l => l.JournalEntry.Status == JournalEntryStatus.Posted && !l.IsDeleted)
            .Sum(l => l.Debit - l.Credit);

        return new AccountDto
        {
            Id = account.Id, Code = account.Code, Name = account.Name, NameAr = account.NameAr,
            AccountType = account.AccountType.ToString(), IsActive = account.IsActive,
            AllowPosting = account.AllowPosting, Description = account.Description,
            CategoryId = account.CategoryId, CategoryName = account.Category?.Name ?? "",
            ParentAccountId = account.ParentAccountId, ParentAccountName = account.ParentAccount?.Name,
            CurrentBalance = balance,
            ChildAccounts = account.ChildAccounts.Select(MapAccountWithBalance).ToList()
        };
    }

    public async Task<PagedResult<AccountSummaryDto>> GetAccountsAsync(PagedRequest request)
    {
        var query = _db.Accounts
            .Include(a => a.Category)
            .Include(a => a.JournalEntryLines).ThenInclude(l => l.JournalEntry)
            .Where(a => !a.IsDeleted);

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(a => a.Name.ToLower().Contains(term) || a.Code.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var dtos = items.Select(a =>
        {
            var balance = a.JournalEntryLines
                .Where(l => l.JournalEntry.Status == JournalEntryStatus.Posted && !l.IsDeleted)
                .Sum(l => l.Debit - l.Credit);
            return new AccountSummaryDto { Id = a.Id, Code = a.Code, Name = a.Name, AccountType = a.AccountType.ToString(), CurrentBalance = balance, IsActive = a.IsActive };
        }).ToList();

        return new PagedResult<AccountSummaryDto>(dtos, total, request.PageNumber, request.PageSize,
            (int)Math.Ceiling(total / (double)request.PageSize));
    }

    public async Task<AccountDto?> GetAccountByIdAsync(int id)
    {
        var account = await _db.Accounts
            .Include(a => a.Category)
            .Include(a => a.ParentAccount)
            .Include(a => a.ChildAccounts)
            .Include(a => a.JournalEntryLines).ThenInclude(l => l.JournalEntry)
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
        return account == null ? null : MapAccountWithBalance(account);
    }

    public async Task<AccountDto> CreateAccountAsync(CreateAccountDto dto)
    {
        if (await _db.Accounts.AnyAsync(a => a.Code == dto.Code && !a.IsDeleted))
            throw new ArgumentException($"Account code {dto.Code} already exists.");

        var account = _mapper.Map<Account>(dto);
        _db.Accounts.Add(account);
        await _db.SaveChangesAsync();
        return (await GetAccountByIdAsync(account.Id))!;
    }

    public async Task<AccountDto> UpdateAccountAsync(int id, UpdateAccountDto dto)
    {
        var account = await _db.Accounts.FindAsync(id)
            ?? throw new KeyNotFoundException("Account not found.");
        _mapper.Map(dto, account);
        account.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (await GetAccountByIdAsync(id))!;
    }

    public async Task DeleteAccountAsync(int id)
    {
        var account = await _db.Accounts.FindAsync(id)
            ?? throw new KeyNotFoundException("Account not found.");
        if (await _db.JournalEntryLines.AnyAsync(l => l.AccountId == id && !l.IsDeleted))
            throw new InvalidOperationException("Cannot delete account with journal entries.");
        account.IsDeleted = true;
        await _db.SaveChangesAsync();
    }

    public async Task<List<AccountSummaryDto>> SearchAccountsAsync(string term)
    {
        var t = term.ToLower();
        var accounts = await _db.Accounts
            .Include(a => a.JournalEntryLines).ThenInclude(l => l.JournalEntry)
            .Where(a => !a.IsDeleted && a.IsActive &&
                (a.Name.ToLower().Contains(t) || a.Code.Contains(t)))
            .Take(20)
            .ToListAsync();

        return accounts.Select(a =>
        {
            var balance = a.JournalEntryLines
                .Where(l => l.JournalEntry.Status == JournalEntryStatus.Posted && !l.IsDeleted)
                .Sum(l => l.Debit - l.Credit);
            return new AccountSummaryDto { Id = a.Id, Code = a.Code, Name = a.Name, AccountType = a.AccountType.ToString(), CurrentBalance = balance, IsActive = a.IsActive };
        }).ToList();
    }

    public async Task<PagedResult<JournalEntryDto>> GetJournalEntriesAsync(PagedRequest request, int? month = null, int? year = null)
    {
        var query = _db.JournalEntries
            .Include(j => j.Lines).ThenInclude(l => l.Account)
            .Include(j => j.FiscalMonth)
            .Where(j => !j.IsDeleted);

        if (month.HasValue) query = query.Where(j => j.EntryDate.Month == month.Value);
        if (year.HasValue) query = query.Where(j => j.EntryDate.Year == year.Value);
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(j => j.Description.ToLower().Contains(term) || j.EntryNumber.Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(j => j.EntryDate)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new PagedResult<JournalEntryDto>(_mapper.Map<List<JournalEntryDto>>(items),
            total, request.PageNumber, request.PageSize,
            (int)Math.Ceiling(total / (double)request.PageSize));
    }

    public async Task<JournalEntryDto?> GetJournalEntryByIdAsync(int id)
    {
        var entry = await _db.JournalEntries
            .Include(j => j.Lines).ThenInclude(l => l.Account)
            .Include(j => j.FiscalMonth)
            .FirstOrDefaultAsync(j => j.Id == id && !j.IsDeleted);
        return entry == null ? null : _mapper.Map<JournalEntryDto>(entry);
    }

    public async Task<JournalEntryDto> CreateJournalEntryAsync(CreateJournalEntryDto dto)
    {
        var totalDebit = dto.Lines.Sum(l => l.Debit);
        var totalCredit = dto.Lines.Sum(l => l.Credit);
        if (Math.Abs(totalDebit - totalCredit) > 0.01m)
            throw new ArgumentException("Journal entry must be balanced (Total Debit must equal Total Credit).");

        var entryNumber = $"JE-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}";
        var entry = new JournalEntry
        {
            EntryNumber = entryNumber,
            EntryDate = dto.EntryDate,
            Description = dto.Description,
            Reference = dto.Reference,
            Notes = dto.Notes,
            FiscalMonthId = dto.FiscalMonthId,
            Status = JournalEntryStatus.Draft,
            TotalDebit = totalDebit,
            TotalCredit = totalCredit,
            Lines = dto.Lines.Select(l => new JournalEntryLine
            {
                AccountId = l.AccountId,
                Debit = l.Debit,
                Credit = l.Credit,
                Description = l.Description,
                CostCenter = l.CostCenter
            }).ToList()
        };

        _db.JournalEntries.Add(entry);
        await _db.SaveChangesAsync();
        return (await GetJournalEntryByIdAsync(entry.Id))!;
    }

    public async Task<JournalEntryDto> PostJournalEntryAsync(int id)
    {
        var entry = await _db.JournalEntries.FindAsync(id)
            ?? throw new KeyNotFoundException("Journal entry not found.");
        if (entry.Status != JournalEntryStatus.Draft)
            throw new InvalidOperationException("Only draft entries can be posted.");
        entry.Status = JournalEntryStatus.Posted;
        entry.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (await GetJournalEntryByIdAsync(id))!;
    }

    public async Task ReverseJournalEntryAsync(int id)
    {
        var entry = await _db.JournalEntries
            .Include(j => j.Lines)
            .FirstOrDefaultAsync(j => j.Id == id)
            ?? throw new KeyNotFoundException("Journal entry not found.");

        if (entry.Status != JournalEntryStatus.Posted)
            throw new InvalidOperationException("Only posted entries can be reversed.");

        var reversal = new JournalEntry
        {
            EntryNumber = $"REV-{entry.EntryNumber}",
            EntryDate = DateTime.UtcNow,
            Description = $"Reversal of {entry.EntryNumber}: {entry.Description}",
            Reference = entry.EntryNumber,
            Status = JournalEntryStatus.Posted,
            TotalDebit = entry.TotalCredit,
            TotalCredit = entry.TotalDebit,
            Lines = entry.Lines.Select(l => new JournalEntryLine
            {
                AccountId = l.AccountId,
                Debit = l.Credit,
                Credit = l.Debit,
                Description = $"Reversal: {l.Description}"
            }).ToList()
        };

        entry.Status = JournalEntryStatus.Reversed;
        _db.JournalEntries.Add(reversal);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteJournalEntryAsync(int id)
    {
        var entry = await _db.JournalEntries.FindAsync(id)
            ?? throw new KeyNotFoundException("Journal entry not found.");
        if (entry.Status == JournalEntryStatus.Posted)
            throw new InvalidOperationException("Cannot delete posted journal entries. Use reversal instead.");
        entry.IsDeleted = true;
        await _db.SaveChangesAsync();
    }

    public async Task<List<FiscalMonthDto>> GetFiscalMonthsAsync()
    {
        var months = await _db.FiscalMonths
            .Include(m => m.JournalEntries)
            .Where(m => !m.IsDeleted)
            .OrderByDescending(m => m.Year).ThenByDescending(m => m.Month)
            .ToListAsync();
        return _mapper.Map<List<FiscalMonthDto>>(months);
    }

    public async Task<FiscalMonthDto> CreateFiscalMonthAsync(CreateFiscalMonthDto dto)
    {
        if (await _db.FiscalMonths.AnyAsync(m => m.Month == dto.Month && m.Year == dto.Year))
            throw new ArgumentException("Fiscal month already exists.");
        var month = _mapper.Map<FiscalMonth>(dto);
        _db.FiscalMonths.Add(month);
        await _db.SaveChangesAsync();
        return _mapper.Map<FiscalMonthDto>(month);
    }

    public async Task CloseFiscalMonthAsync(int id)
    {
        var month = await _db.FiscalMonths.FindAsync(id)
            ?? throw new KeyNotFoundException("Fiscal month not found.");
        month.IsClosed = true;
        month.ClosedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<List<TrialBalanceDto>> GetTrialBalanceAsync(int? month = null, int? year = null)
    {
        var accounts = await _db.Accounts
            .Include(a => a.Category)
            .Include(a => a.JournalEntryLines).ThenInclude(l => l.JournalEntry)
            .Where(a => !a.IsDeleted && a.AllowPosting)
            .ToListAsync();

        return accounts.Select(a =>
        {
            var lines = a.JournalEntryLines.Where(l =>
                l.JournalEntry.Status == JournalEntryStatus.Posted &&
                !l.IsDeleted &&
                (!month.HasValue || l.JournalEntry.EntryDate.Month == month.Value) &&
                (!year.HasValue || l.JournalEntry.EntryDate.Year == year.Value));

            var debit = lines.Sum(l => l.Debit);
            var credit = lines.Sum(l => l.Credit);

            return new TrialBalanceDto
            {
                AccountCode = a.Code, AccountName = a.Name, AccountType = a.AccountType.ToString(),
                OpeningDebit = debit > credit ? debit - credit : 0,
                OpeningCredit = credit > debit ? credit - debit : 0,
                PeriodDebit = debit, PeriodCredit = credit,
                ClosingDebit = debit > credit ? debit - credit : 0,
                ClosingCredit = credit > debit ? credit - debit : 0
            };
        }).Where(tb => tb.PeriodDebit > 0 || tb.PeriodCredit > 0).ToList();
    }

    public async Task<AccountStatementDto> GetAccountStatementAsync(int accountId, DateTime? from = null, DateTime? to = null)
    {
        var account = await _db.Accounts
            .Include(a => a.JournalEntryLines).ThenInclude(l => l.JournalEntry)
            .FirstOrDefaultAsync(a => a.Id == accountId && !a.IsDeleted)
            ?? throw new KeyNotFoundException("Account not found.");

        var lines = account.JournalEntryLines
            .Where(l => l.JournalEntry.Status == JournalEntryStatus.Posted && !l.IsDeleted)
            .OrderBy(l => l.JournalEntry.EntryDate)
            .ToList();

        if (from.HasValue) lines = lines.Where(l => l.JournalEntry.EntryDate >= from.Value).ToList();
        if (to.HasValue) lines = lines.Where(l => l.JournalEntry.EntryDate <= to.Value).ToList();

        decimal runningBalance = 0;
        var transactions = lines.Select(l =>
        {
            runningBalance += l.Debit - l.Credit;
            return new AccountTransactionDto
            {
                Date = l.JournalEntry.EntryDate, EntryNumber = l.JournalEntry.EntryNumber,
                Description = l.Description ?? l.JournalEntry.Description,
                Debit = l.Debit, Credit = l.Credit, Balance = runningBalance
            };
        }).ToList();

        return new AccountStatementDto { AccountCode = account.Code, AccountName = account.Name, OpeningBalance = 0, Transactions = transactions, ClosingBalance = runningBalance };
    }

    public async Task<IncomeStatementDto> GetIncomeStatementAsync(int month, int year)
    {
        var accounts = await _db.Accounts
            .Include(a => a.JournalEntryLines).ThenInclude(l => l.JournalEntry)
            .Where(a => !a.IsDeleted && (a.AccountType == AccountType.Revenue || a.AccountType == AccountType.Expense))
            .ToListAsync();

        decimal totalRevenue = 0, totalExpenses = 0;
        var revenueAccounts = new List<AccountSummaryDto>();
        var expenseAccounts = new List<AccountSummaryDto>();

        foreach (var account in accounts)
        {
            var balance = account.JournalEntryLines
                .Where(l => l.JournalEntry.Status == JournalEntryStatus.Posted && !l.IsDeleted &&
                            l.JournalEntry.EntryDate.Month == month && l.JournalEntry.EntryDate.Year == year)
                .Sum(l => l.Debit - l.Credit);

            var summary = new AccountSummaryDto { Id = account.Id, Code = account.Code, Name = account.Name, AccountType = account.AccountType.ToString(), CurrentBalance = Math.Abs(balance), IsActive = account.IsActive };

            if (account.AccountType == AccountType.Revenue) { totalRevenue += Math.Abs(balance); revenueAccounts.Add(summary); }
            else { totalExpenses += Math.Abs(balance); expenseAccounts.Add(summary); }
        }

        return new IncomeStatementDto { TotalRevenue = totalRevenue, TotalExpenses = totalExpenses, NetIncome = totalRevenue - totalExpenses, RevenueAccounts = revenueAccounts, ExpenseAccounts = expenseAccounts };
    }

    public async Task<byte[]> ExportTrialBalanceAsync(int month, int year, string format)
    {
        var tb = await GetTrialBalanceAsync(month, year);
        return await _excel.ExportToExcelAsync(tb, $"Trial Balance {month}/{year}");
    }

    public async Task<byte[]> ExportJournalEntriesAsync(int month, int year, string format)
    {
        var entries = await GetJournalEntriesAsync(new PagedRequest(1, 1000), month, year);
        return await _excel.ExportToExcelAsync(entries.Items, $"Journal Entries {month}/{year}");
    }
}
