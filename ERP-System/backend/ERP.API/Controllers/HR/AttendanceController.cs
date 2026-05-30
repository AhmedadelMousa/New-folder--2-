using ERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers.HR;

[ApiController]
[Route("api/hr/[controller]")]
[Authorize(Roles = "Admin,HR")]
public class AttendanceController : ControllerBase
{
    private readonly IHRService _hr;
    public AttendanceController(IHRService hr) => _hr = hr;

    [HttpGet]
    public async Task<IActionResult> GetAttendance([FromQuery] int month, [FromQuery] int year, [FromQuery] int? employeeId = null)
    {
        var result = await _hr.GetAttendanceByMonthAsync(month, year, employeeId);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetEmployeeAttendance(int employeeId, [FromQuery] int month, [FromQuery] int year)
    {
        var result = await _hr.GetEmployeeAttendanceAsync(employeeId, month, year);
        return Ok(new { success = true, data = result });
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadExcel([FromForm] IFormFile file, [FromForm] int month, [FromForm] int year)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { success = false, message = "No file uploaded." });

        var allowedExtensions = new[] { ".xlsx", ".xls" };
        var ext = Path.GetExtension(file.FileName).ToLower();
        if (!allowedExtensions.Contains(ext))
            return BadRequest(new { success = false, message = "Only Excel files are allowed." });

        var count = await _hr.UploadAttendanceExcelAsync(file.OpenReadStream(), file.FileName, month, year);
        return Ok(new { success = true, message = $"Processed {count} attendance records.", data = count });
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetMonthlySummary([FromQuery] int month, [FromQuery] int year)
    {
        var result = await _hr.GetMonthlyAttendanceSummaryAsync(month, year);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExportAttendance([FromQuery] int month, [FromQuery] int year, [FromQuery] string format = "excel")
    {
        var bytes = await _hr.ExportAttendanceReportAsync(month, year, format);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Attendance_{month}_{year}.xlsx");
    }
}
