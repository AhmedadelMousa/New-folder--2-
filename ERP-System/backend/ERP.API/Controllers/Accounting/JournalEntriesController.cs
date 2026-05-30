using ERP.Application.DTOs.Accounting;
using ERP.Application.DTOs.Common;
using ERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers.Accounting;

[ApiController]
[Route("api/accounting/[controller]")]
[Authorize(Roles = "Admin,Accountant")]
public class JournalEntriesController : ControllerBase
{
    private readonly IAccountingService _svc;
    public JournalEntriesController(IAccountingService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest request, [FromQuery] int? month, [FromQuery] int? year)
    {
        var result = await _svc.GetJournalEntriesAsync(request, month, year);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _svc.GetJournalEntryByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(new { success = true, data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJournalEntryDto dto)
    {
        var result = await _svc.CreateJournalEntryAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, new { success = true, data = result });
    }

    [HttpPost("{id}/post")]
    public async Task<IActionResult> Post(int id)
    {
        var result = await _svc.PostJournalEntryAsync(id);
        return Ok(new { success = true, data = result });
    }

    [HttpPost("{id}/reverse")]
    public async Task<IActionResult> Reverse(int id)
    {
        await _svc.ReverseJournalEntryAsync(id);
        return Ok(new { success = true, message = "Journal entry reversed." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _svc.DeleteJournalEntryAsync(id);
        return Ok(new { success = true, message = "Journal entry deleted." });
    }

    // Fiscal Months
    [HttpGet("/api/accounting/fiscal-months")]
    public async Task<IActionResult> GetFiscalMonths()
    {
        var result = await _svc.GetFiscalMonthsAsync();
        return Ok(new { success = true, data = result });
    }

    [HttpPost("/api/accounting/fiscal-months")]
    public async Task<IActionResult> CreateFiscalMonth([FromBody] CreateFiscalMonthDto dto)
    {
        var result = await _svc.CreateFiscalMonthAsync(dto);
        return Ok(new { success = true, data = result });
    }

    [HttpPost("/api/accounting/fiscal-months/{id}/close")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CloseFiscalMonth(int id)
    {
        await _svc.CloseFiscalMonthAsync(id);
        return Ok(new { success = true, message = "Fiscal month closed." });
    }
}
