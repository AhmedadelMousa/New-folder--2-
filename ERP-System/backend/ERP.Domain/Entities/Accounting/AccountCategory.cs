using ERP.Domain.Common;
using ERP.Domain.Enums;

namespace ERP.Domain.Entities.Accounting;

public class AccountCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? NameAr { get; set; }
    public AccountType AccountType { get; set; }
    public string? Description { get; set; }

    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}
