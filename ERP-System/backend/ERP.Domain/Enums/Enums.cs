namespace ERP.Domain.Enums;

public enum UserRole
{
    Admin = 1,
    HR = 2,
    Accountant = 3,
    WarehouseManager = 4
}

public enum TransactionType
{
    In = 1,
    Out = 2,
    Adjustment = 3
}

public enum AccountType
{
    Asset = 1,
    Liability = 2,
    Equity = 3,
    Revenue = 4,
    Expense = 5
}

public enum JournalEntryStatus
{
    Draft = 1,
    Posted = 2,
    Reversed = 3
}

public enum InstallmentStatus
{
    Pending = 1,
    Paid = 2,
    Overdue = 3,
    PartiallyPaid = 4
}

public enum ApartmentStatus
{
    Available = 1,
    Sold = 2,
    Reserved = 3
}

public enum OvertimeType
{
    None = 0,
    AfterHours = 1,
    Weekend = 2,
    Holiday = 3
}

public enum EmploymentType
{
    FullTime = 1,
    PartTime = 2,
    Contract = 3
}
