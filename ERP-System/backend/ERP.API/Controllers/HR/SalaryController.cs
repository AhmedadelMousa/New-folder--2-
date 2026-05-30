using ERP.Application.DTOs.HR;
using ERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers.HR;

[ApiController]
[Route("api/hr/[controller]")]
[Authorize(Roles = "Admin,HR")]
public class SalaryController : ControllerBase
{
    private readonly IHRService _hr;
    public SalaryController(IHRService hr) => _hr = hr;

    [HttpGet]
    public async Task<IActionResult> GetSalaries([FromQuery] int month, [FromQuery] int year)
    {
        var result = await _hr.GetSalariesByMonthAsync(month, year);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetEmployeeSalary(int employeeId, [FromQuery] int month, [FromQuery] int year)
    {
        var result = await _hr.GetEmployeeSalaryAsync(employeeId, month, year);
        if (result == null) return NotFound(new { success = false, message = "Salary record not found." });
        return Ok(new { success = true, data = result });
    }

    [HttpPost("calculate")]
    public async Task<IActionResult> Calculate([FromBody] CalculateSalaryDto dto)
    {
        var result = await _hr.CalculateMonthlySalariesAsync(dto);
        return Ok(new { success = true, data = result, message = $"Calculated {result.Count} salary records." });
    }

    [HttpPost("adjust")]
    public async Task<IActionResult> Adjust([FromBody] SalaryAdjustmentDto dto, [FromQuery] int month, [FromQuery] int year)
    {
        var result = await _hr.AdjustSalaryAsync(dto, month, year);
        return Ok(new { success = true, data = result });
    }

    [HttpPost("{id}/mark-paid")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> MarkPaid(int id)
    {
        await _hr.MarkSalaryAsPaidAsync(id);
        return Ok(new { success = true, message = "Salary marked as paid." });
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExportSalary([FromQuery] int month, [FromQuery] int year, [FromQuery] string format = "excel")
    {
        var bytes = await _hr.ExportSalaryReportAsync(month, year, format);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Salary_Report_{month}_{year}.xlsx");
    }
}
