using ERP.Domain.Enums;

namespace ERP.Application.DTOs.Installments;

public class ClientDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string? NationalId { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public int ApartmentCount { get; set; }
    public decimal TotalOwed { get; set; }
    public decimal TotalPaid { get; set; }
}

public record CreateClientDto(
    string FullName,
    string? NationalId,
    string? Phone,
    string? Email,
    string? Address
);

public record UpdateClientDto(
    string FullName,
    string? NationalId,
    string? Phone,
    string? Email,
    string? Address,
    bool IsActive
);

public class ApartmentDto
{
    public int Id { get; set; }
    public string UnitNumber { get; set; } = "";
    public string? Building { get; set; }
    public string? Floor { get; set; }
    public string? Location { get; set; }
    public decimal Area { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "";
    public string? Description { get; set; }
    public int? ClientId { get; set; }
    public string? ClientName { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal TotalRemaining { get; set; }
}

public record CreateApartmentDto(
    string UnitNumber,
    string? Building,
    string? Floor,
    string? Location,
    decimal Area,
    decimal TotalPrice,
    string? Description
);

public record UpdateApartmentDto(
    string UnitNumber,
    string? Building,
    string? Floor,
    string? Location,
    decimal Area,
    decimal TotalPrice,
    ApartmentStatus Status,
    string? Description,
    int? ClientId
);

public class InstallmentPlanDto
{
    public int Id { get; set; }
    public int ApartmentId { get; set; }
    public string ApartmentUnit { get; set; } = "";
    public string? ClientName { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DownPayment { get; set; }
    public decimal RemainingAmount { get; set; }
    public int NumberOfInstallments { get; set; }
    public decimal InstallmentAmount { get; set; }
    public DateTime StartDate { get; set; }
    public int IntervalDays { get; set; }
    public bool IsActive { get; set; }
    public List<InstallmentDto> Installments { get; set; } = new();
}

public record CreateInstallmentPlanDto(
    int ApartmentId,
    decimal TotalAmount,
    decimal DownPayment,
    int NumberOfInstallments,
    DateTime StartDate,
    int IntervalDays
);

public class InstallmentDto
{
    public int Id { get; set; }
    public int InstallmentPlanId { get; set; }
    public int InstallmentNumber { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "";
    public bool NotificationSent { get; set; }
}

public class PaymentDto
{
    public int Id { get; set; }
    public int InstallmentId { get; set; }
    public int InstallmentNumber { get; set; }
    public string ApartmentUnit { get; set; } = "";
    public string ClientName { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? PaymentMethod { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? Notes { get; set; }
    public string? ReceivedBy { get; set; }
}

public record CreatePaymentDto(
    int InstallmentId,
    decimal Amount,
    DateTime PaymentDate,
    string? PaymentMethod,
    string? ReceiptNumber,
    string? Notes
);

public class InstallmentSummaryDto
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } = "";
    public int ApartmentId { get; set; }
    public string ApartmentUnit { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public int TotalInstallments { get; set; }
    public int PaidInstallments { get; set; }
    public int OverdueInstallments { get; set; }
    public DateTime? NextPaymentDate { get; set; }
    public decimal NextPaymentAmount { get; set; }
}

public class UpcomingInstallmentDto
{
    public int InstallmentId { get; set; }
    public string ClientName { get; set; } = "";
    public string ApartmentUnit { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public DateTime DueDate { get; set; }
    public int DaysUntilDue { get; set; }
}
