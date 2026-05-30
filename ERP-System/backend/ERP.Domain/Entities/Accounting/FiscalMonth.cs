using ERP.Domain.Common;

namespace ERP.Domain.Entities.Accounting;

public class FiscalMonth : BaseEntity
{
    public int Month { get; set; }
    public int Year { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsClosed { get; set; } = false;
    public DateTime? ClosedAt { get; set; }
    public string? ClosedBy { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public ICollection<JournalEntry> JournalEntries { get; set; } = new List<JournalEntry>();
}
