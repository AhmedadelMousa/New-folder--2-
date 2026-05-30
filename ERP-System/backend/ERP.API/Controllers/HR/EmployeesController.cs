using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers.HR;

[ApiController]
[Route("api/hr/[controller]")]
[Authorize(Roles = "Admin,HR")]
public class EmployeesController : ControllerBase
{
    private readonly IHRService _hr;
    public EmployeesController(IHRService hr) => _hr = hr;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest request)
    {
        var result = await _hr.GetEmployeesAsync(request);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var emp = await _hr.GetEmployeeByIdAsync(id);
        if (emp == null) return NotFound(new { success = false, message = "Employee not found." });
        return Ok(new { success = true, data = emp });
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        var result = await _hr.SearchEmployeesAsync(term);
        return Ok(new { success = true, data = result });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        var result = await _hr.CreateEmployeeAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, new { success = true, data = result });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto)
    {
        var result = await _hr.UpdateEmployeeAsync(id, dto);
        return Ok(new { success = true, data = result });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _hr.DeleteEmployeeAsync(id);
        return Ok(new { success = true, message = "Employee deleted." });
    }

    // Departments
    [HttpGet("/api/hr/departments")]
    public async Task<IActionResult> GetDepartments()
    {
        var result = await _hr.GetDepartmentsAsync();
        return Ok(new { success = true, data = result });
    }

    [HttpPost("/api/hr/departments")]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentDto dto)
    {
        var result = await _hr.CreateDepartmentAsync(dto);
        return Ok(new { success = true, data = result });
    }

    // Overtime Rules
    [HttpGet("/api/hr/overtime-rules")]
    public async Task<IActionResult> GetOvertimeRules()
    {
        var result = await _hr.GetOvertimeRulesAsync();
        return Ok(new { success = true, data = result });
    }

    [HttpPost("/api/hr/overtime-rules")]
    public async Task<IActionResult> CreateUpdateOvertimeRule([FromBody] CreateUpdateOvertimeRuleDto dto)
    {
        var result = await _hr.CreateUpdateOvertimeRuleAsync(dto);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("/api/hr/overtime-rules/employee/{employeeId}")]
    public async Task<IActionResult> GetOvertimeRuleByEmployee(int employeeId)
    {
        var result = await _hr.GetOvertimeRuleByEmployeeAsync(employeeId);
        return Ok(new { success = true, data = result });
    }
}
