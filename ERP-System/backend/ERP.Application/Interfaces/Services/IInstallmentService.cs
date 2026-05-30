using ERP.Application.DTOs.Installments;
using ERP.Application.DTOs.Common;

namespace ERP.Application.Interfaces.Services;

public interface IInstallmentService
{
    Task<PagedResult<ClientDto>> GetClientsAsync(PagedRequest request);
    Task<ClientDto?> GetClientByIdAsync(int id);
    Task<ClientDto> CreateClientAsync(CreateClientDto dto);
    Task<ClientDto> UpdateClientAsync(int id, UpdateClientDto dto);
    Task DeleteClientAsync(int id);

    Task<PagedResult<ApartmentDto>> GetApartmentsAsync(PagedRequest request);
    Task<ApartmentDto?> GetApartmentByIdAsync(int id);
    Task<ApartmentDto> CreateApartmentAsync(CreateApartmentDto dto);
    Task<ApartmentDto> UpdateApartmentAsync(int id, UpdateApartmentDto dto);
    Task AssignApartmentToClientAsync(int apartmentId, int clientId);

    Task<InstallmentPlanDto?> GetInstallmentPlanAsync(int id);
    Task<InstallmentPlanDto?> GetApartmentInstallmentPlanAsync(int apartmentId);
    Task<InstallmentPlanDto> CreateInstallmentPlanAsync(CreateInstallmentPlanDto dto);

    Task<List<InstallmentDto>> GetInstallmentsAsync(int planId);
    Task<List<UpcomingInstallmentDto>> GetUpcomingInstallmentsAsync(int days = 30);
    Task<List<UpcomingInstallmentDto>> GetOverdueInstallmentsAsync();

    Task<PaymentDto> RecordPaymentAsync(CreatePaymentDto dto);
    Task<List<PaymentDto>> GetPaymentsAsync(int? installmentId = null, int? clientId = null);

    Task<InstallmentSummaryDto?> GetClientSummaryAsync(int clientId, int apartmentId);
    Task<byte[]> ExportInstallmentReportAsync(int? clientId, string format);
    Task SendDueDateRemindersAsync();
}
