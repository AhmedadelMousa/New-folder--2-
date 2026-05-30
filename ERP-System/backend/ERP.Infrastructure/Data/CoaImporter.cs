using ClosedXML.Excel;
using ERP.Domain.Entities.Accounting;
using ERP.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Data;

/// <summary>
/// One-time importer: reads the real Arabic chart-of-accounts workbook and replaces
/// the demo accounting data with real Accounts, Categories and an opening-balances entry.
/// Hierarchy is derived from the column the code sits in (col A = levels 1-2 by code
/// length, B = 3, C = 4, D = 5, ...). Opening debit/credit are columns H/I.
/// </summary>
public static class CoaImporter
{
    private record Root(string Code, string En, string Ar, AccountType Type);

    private static readonly Dictionary<char, Root> Roots = new()
    {
        ['1'] = new("1", "Assets", "الأصول", AccountType.Asset),
        ['2'] = new("2", "Liabilities", "الالتزامات", AccountType.Liability),
        ['3'] = new("3", "Equity", "حقوق الملكية", AccountType.Equity),
        ['4'] = new("4", "Revenue", "الإيرادات", AccountType.Revenue),
        ['5'] = new("5", "Expenses", "المصروفات", AccountType.Expense),
    };

    public static void Import(AppDbContext db, string coaPath, string sheetName = "COA (3)")
    {
        if (!File.Exists(coaPath))
            throw new FileNotFoundException($"Chart of accounts not found: {coaPath}");

        // 1) Clear demo accounting data
        db.JournalEntryLines.RemoveRange(db.JournalEntryLines.IgnoreQueryFilters());
        db.JournalEntries.RemoveRange(db.JournalEntries.IgnoreQueryFilters());
        db.Accounts.RemoveRange(db.Accounts.IgnoreQueryFilters());
        db.AccountCategories.RemoveRange(db.AccountCategories.IgnoreQueryFilters());
        db.SaveChanges();

        // 2) Categories (one per root)
        var categories = new Dictionary<char, AccountCategory>();
        int catId = 1;
        foreach (var (key, root) in Roots)
        {
            var cat = new AccountCategory
            {
                Id = catId++,
                Name = root.En,
                NameAr = root.Ar,
                AccountType = root.Type,
                CreatedAt = DateTime.UtcNow,
            };
            categories[key] = cat;
            db.AccountCategories.Add(cat);
        }

        // 3) Parse the sheet
        using var wb = new XLWorkbook(coaPath);
        if (!wb.TryGetWorksheet(sheetName, out var ws))
            ws = wb.Worksheets.First();

        int lastRow = ws.LastRowUsed()?.RowNumber() ?? 0;
        var accounts = new List<Account>();
        var openings = new Dictionary<int, (decimal debit, decimal credit)>();
        var lastAtLevel = new Dictionary<int, Account>();
        char currentRoot = '1';
        int id = 1;

        for (int r = 3; r <= lastRow; r++)
        {
            // find code in columns A..F
            string code = "";
            int col = 0;
            for (int c = 1; c <= 6; c++)
            {
                var cell = ws.Cell(r, c);
                if (!cell.IsEmpty() && !string.IsNullOrWhiteSpace(cell.GetString()))
                {
                    code = cell.GetString().Trim();
                    col = c;
                    break;
                }
            }
            if (col == 0 || string.IsNullOrWhiteSpace(code)) continue;
            // codes must be numeric-ish
            if (!code.Any(char.IsDigit)) continue;

            int level = col == 1 ? code.Length : col + 1;
            if (level < 1) level = 1;

            var name = ws.Cell(r, 7).GetString().Trim();
            if (string.IsNullOrWhiteSpace(name)) name = code;

            decimal debit = ReadDecimal(ws.Cell(r, 8));
            decimal credit = ReadDecimal(ws.Cell(r, 9));

            if (level == 1 && code.Length >= 1 && Roots.ContainsKey(code[0]))
                currentRoot = code[0];
            else if (Roots.ContainsKey(code[0]))
                currentRoot = code[0];

            var root = Roots[currentRoot];

            // parent = deepest open account with level < current
            Account? parent = null;
            for (int l = level - 1; l >= 1; l--)
                if (lastAtLevel.TryGetValue(l, out var p)) { parent = p; break; }

            var acct = new Account
            {
                Id = id++,
                Code = code,
                Name = name,
                NameAr = name,
                AccountType = root.Type,
                CategoryId = categories[currentRoot].Id,
                ParentAccountId = parent?.Id,
                IsActive = true,
                AllowPosting = true, // refined below
                CreatedAt = DateTime.UtcNow,
            };
            accounts.Add(acct);
            openings[acct.Id] = (debit, credit);

            lastAtLevel[level] = acct;
            // close deeper levels
            foreach (var deeper in lastAtLevel.Keys.Where(k => k > level).ToList())
                lastAtLevel.Remove(deeper);
        }

        // 4) parents (have children) are not postable
        var parentIds = accounts.Where(a => a.ParentAccountId.HasValue)
                                .Select(a => a.ParentAccountId!.Value).ToHashSet();
        foreach (var a in accounts)
            a.AllowPosting = !parentIds.Contains(a.Id);

        db.Accounts.AddRange(accounts);
        db.SaveChanges();

        // 5) Opening balances entry (leaf accounts only, to avoid double counting)
        BuildOpeningEntry(db, accounts, openings, categories['3']);
    }

    private static void BuildOpeningEntry(AppDbContext db, List<Account> accounts,
        Dictionary<int, (decimal debit, decimal credit)> openings, AccountCategory equityCat)
    {
        var leaves = accounts.Where(a => a.AllowPosting && openings.TryGetValue(a.Id, out var o)
                                         && (o.debit != 0 || o.credit != 0)).ToList();
        if (leaves.Count == 0) return;

        var entry = new JournalEntry
        {
            Id = 1,
            EntryNumber = "OPEN-2026-05",
            EntryDate = new DateTime(2026, 5, 1),
            Description = "Opening Balances / الأرصدة الافتتاحية",
            Status = JournalEntryStatus.Posted,
            CreatedAt = DateTime.UtcNow,
        };
        db.JournalEntries.Add(entry);

        int lineId = 1;
        decimal totalDebit = 0, totalCredit = 0;
        foreach (var leaf in leaves)
        {
            var (d, c) = openings[leaf.Id];
            db.JournalEntryLines.Add(new JournalEntryLine
            {
                Id = lineId++,
                JournalEntryId = entry.Id,
                AccountId = leaf.Id,
                Debit = d,
                Credit = c,
                Description = "Opening balance",
                CreatedAt = DateTime.UtcNow,
            });
            totalDebit += d;
            totalCredit += c;
        }

        // balance the entry with a suspense equity account if needed
        var diff = Math.Round(totalDebit - totalCredit, 2);
        if (Math.Abs(diff) >= 0.01m)
        {
            var suspense = new Account
            {
                Id = accounts.Max(a => a.Id) + 1,
                Code = "OPEN-DIFF",
                Name = "Opening Balance Difference / فرق أرصدة افتتاحية",
                NameAr = "فرق أرصدة افتتاحية",
                AccountType = AccountType.Equity,
                CategoryId = equityCat.Id,
                IsActive = true,
                AllowPosting = true,
                CreatedAt = DateTime.UtcNow,
            };
            db.Accounts.Add(suspense);
            db.JournalEntryLines.Add(new JournalEntryLine
            {
                Id = lineId++,
                JournalEntryId = entry.Id,
                AccountId = suspense.Id,
                Debit = diff < 0 ? -diff : 0,
                Credit = diff > 0 ? diff : 0,
                Description = "Opening balance adjustment",
                CreatedAt = DateTime.UtcNow,
            });
            if (diff < 0) totalDebit += -diff; else totalCredit += diff;
        }

        entry.TotalDebit = totalDebit;
        entry.TotalCredit = totalCredit;
        db.SaveChanges();
    }

    private static decimal ReadDecimal(IXLCell cell)
    {
        if (cell.IsEmpty() || string.IsNullOrWhiteSpace(cell.GetString())) return 0;
        try { return (decimal)cell.GetDouble(); }
        catch { return 0; }
    }
}
