using ERP.Domain.Common;
using ERP.Domain.Enums;

namespace ERP.Domain.Entities.Accounting;

public class Account : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? NameAr { get; set; }
    public AccountType AccountType { get; set; }
    public bool IsActive { get; set; } = true;
    public bool AllowPosting { get; set; } = true;
    public string? Description { get; set; }

    public int CategoryId { get; set; }
    public AccountCategory Category { get; set; } = null!;

    public int? ParentAccountId { get; set; }
    public Account? ParentAccount { get; set; }
    public ICollection<Account> ChildAccounts { get; set; } = new List<Account>();

    public ICollection<JournalEntryLine> JournalEntryLines { get; set; } = new List<JournalEntryLine>();

    public decimal CurrentBalance => JournalEntryLines
        .Where(l => l.JournalEntry.Status == JournalEntryStatus.Posted)
        .Sum(l => l.Debit - l.Credit);
}
