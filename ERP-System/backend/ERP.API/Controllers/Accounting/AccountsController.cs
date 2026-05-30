using ERP.Application.DTOs.Accounting;
using ERP.Application.DTOs.Common;
using ERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers.Accounting;

[ApiController]
[Route("api/accounting/[controller]")]
[Authorize(Roles = "Admin,Accountant")]
public class AccountsController : ControllerBase
{
    private readonly IAccountingService _svc;
    public AccountsController(IAccountingService svc) => _svc = svc;

    [HttpGet("tree")]
    public async Task<IActionResult> GetTree()
    {
        var result = await _svc.GetAccountTreeAsync();
        return Ok(new { success = true, data = result });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest request)
    {
        var result = await _svc.GetAccountsAsync(request);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _svc.GetAccountByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(new { success = true, data = result });
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        var result = await _svc.SearchAccountsAsync(term);
        return Ok(new { success = true, data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountDto dto)
    {
        var result = await _svc.CreateAccountAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, new { success = true, data = result });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAccountDto dto)
    {
        var result = await _svc.UpdateAccountAsync(id, dto);
        return Ok(new { success = true, data = result });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _svc.DeleteAccountAsync(id);
        return Ok(new { success = true, message = "Account deleted." });
    }

    // Categories
    [HttpGet("/api/accounting/categories")]
    public async Task<IActionResult> GetCategories()
    {
        var result = await _svc.GetCategoriesAsync();
        return Ok(new { success = true, data = result });
    }

    [HttpPost("/api/accounting/categories")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateAccountCategoryDto dto)
    {
        var result = await _svc.CreateCategoryAsync(dto);
        return Ok(new { success = true, data = result });
    }

    // Reports
    [HttpGet("/api/accounting/reports/trial-balance")]
    public async Task<IActionResult> TrialBalance([FromQuery] int? month, [FromQuery] int? year)
    {
        var result = await _svc.GetTrialBalanceAsync(month, year);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("/api/accounting/reports/income-statement")]
    public async Task<IActionResult> IncomeStatement([FromQuery] int month, [FromQuery] int year)
    {
        var result = await _svc.GetIncomeStatementAsync(month, year);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id}/statement")]
    public async Task<IActionResult> AccountStatement(int id, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var result = await _svc.GetAccountStatementAsync(id, from, to);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("/api/accounting/reports/trial-balance/export")]
    public async Task<IActionResult> ExportTrialBalance([FromQuery] int month, [FromQuery] int year)
    {
        var bytes = await _svc.ExportTrialBalanceAsync(month, year, "excel");
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"TrialBalance_{month}_{year}.xlsx");
    }
}
