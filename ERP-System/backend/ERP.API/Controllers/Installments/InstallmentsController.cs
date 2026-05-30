using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.Installments;
using ERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers.Installments;

[ApiController]
[Route("api/installments")]
[Authorize(Roles = "Admin,Accountant")]
public class InstallmentsController : ControllerBase
{
    private readonly IInstallmentService _svc;
    public InstallmentsController(IInstallmentService svc) => _svc = svc;

    // Clients
    [HttpGet("clients")]
    public async Task<IActionResult> GetClients([FromQuery] PagedRequest request)
        => Ok(new { success = true, data = await _svc.GetClientsAsync(request) });

    [HttpGet("clients/{id}")]
    public async Task<IActionResult> GetClient(int id)
    {
        var result = await _svc.GetClientByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(new { success = true, data = result });
    }

    [HttpPost("clients")]
    public async Task<IActionResult> CreateClient([FromBody] CreateClientDto dto)
        => Ok(new { success = true, data = await _svc.CreateClientAsync(dto) });

    [HttpPut("clients/{id}")]
    public async Task<IActionResult> UpdateClient(int id, [FromBody] UpdateClientDto dto)
        => Ok(new { success = true, data = await _svc.UpdateClientAsync(id, dto) });

    [HttpDelete("clients/{id}")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        await _svc.DeleteClientAsync(id);
        return Ok(new { success = true, message = "Client deleted." });
    }

    // Apartments
    [HttpGet("apartments")]
    public async Task<IActionResult> GetApartments([FromQuery] PagedRequest request)
        => Ok(new { success = true, data = await _svc.GetApartmentsAsync(request) });

    [HttpGet("apartments/{id}")]
    public async Task<IActionResult> GetApartment(int id)
    {
        var result = await _svc.GetApartmentByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(new { success = true, data = result });
    }

    [HttpPost("apartments")]
    public async Task<IActionResult> CreateApartment([FromBody] CreateApartmentDto dto)
        => Ok(new { success = true, data = await _svc.CreateApartmentAsync(dto) });

    [HttpPut("apartments/{id}")]
    public async Task<IActionResult> UpdateApartment(int id, [FromBody] UpdateApartmentDto dto)
        => Ok(new { success = true, data = await _svc.UpdateApartmentAsync(id, dto) });

    [HttpPost("apartments/{apartmentId}/assign/{clientId}")]
    public async Task<IActionResult> AssignApartment(int apartmentId, int clientId)
    {
        await _svc.AssignApartmentToClientAsync(apartmentId, clientId);
        return Ok(new { success = true, message = "Apartment assigned to client." });
    }

    // Installment Plans
    [HttpGet("plans/{id}")]
    public async Task<IActionResult> GetPlan(int id)
        => Ok(new { success = true, data = await _svc.GetInstallmentPlanAsync(id) });

    [HttpGet("apartments/{apartmentId}/plan")]
    public async Task<IActionResult> GetApartmentPlan(int apartmentId)
        => Ok(new { success = true, data = await _svc.GetApartmentInstallmentPlanAsync(apartmentId) });

    [HttpPost("plans")]
    public async Task<IActionResult> CreatePlan([FromBody] CreateInstallmentPlanDto dto)
        => Ok(new { success = true, data = await _svc.CreateInstallmentPlanAsync(dto) });

    [HttpGet("plans/{planId}/installments")]
    public async Task<IActionResult> GetInstallments(int planId)
        => Ok(new { success = true, data = await _svc.GetInstallmentsAsync(planId) });

    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcoming([FromQuery] int days = 30)
        => Ok(new { success = true, data = await _svc.GetUpcomingInstallmentsAsync(days) });

    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue()
        => Ok(new { success = true, data = await _svc.GetOverdueInstallmentsAsync() });

    // Payments
    [HttpPost("payments")]
    public async Task<IActionResult> RecordPayment([FromBody] CreatePaymentDto dto)
        => Ok(new { success = true, data = await _svc.RecordPaymentAsync(dto) });

    [HttpGet("payments")]
    public async Task<IActionResult> GetPayments([FromQuery] int? installmentId, [FromQuery] int? clientId)
        => Ok(new { success = true, data = await _svc.GetPaymentsAsync(installmentId, clientId) });

    [HttpGet("clients/{clientId}/apartments/{apartmentId}/summary")]
    public async Task<IActionResult> GetSummary(int clientId, int apartmentId)
        => Ok(new { success = true, data = await _svc.GetClientSummaryAsync(clientId, apartmentId) });

    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] int? clientId, [FromQuery] string format = "excel")
    {
        var bytes = await _svc.ExportInstallmentReportAsync(clientId, format);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Installments.xlsx");
    }
}
