using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Common;

namespace ERP.Application.Interfaces.Services;

public interface IHRService
{
    // Departments
    Task<List<DepartmentDto>> GetDepartmentsAsync();
    Task<DepartmentDto?> GetDepartmentByIdAsync(int id);
    Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto);
    Task<DepartmentDto> UpdateDepartmentAsync(int id, UpdateDepartmentDto dto);
    Task DeleteDepartmentAsync(int id);

    // Employees
    Task<PagedResult<EmployeeDto>> GetEmployeesAsync(PagedRequest request);
    Task<EmployeeDto?> GetEmployeeByIdAsync(int id);
    Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto dto);
    Task<EmployeeDto> UpdateEmployeeAsync(int id, UpdateEmployeeDto dto);
    Task DeleteEmployeeAsync(int id);
    Task<List<EmployeeDto>> SearchEmployeesAsync(string searchTerm);

    // Attendance
    Task<List<AttendanceDto>> GetAttendanceByMonthAsync(int month, int year, int? employeeId = null);
    Task<AttendanceDto?> GetAttendanceByIdAsync(int id);
    Task<int> UploadAttendanceExcelAsync(Stream stream, string fileName, int month, int year);
    Task<List<AttendanceDto>> GetEmployeeAttendanceAsync(int employeeId, int month, int year);

    // Overtime Rules
    Task<List<OvertimeRuleDto>> GetOvertimeRulesAsync();
    Task<OvertimeRuleDto?> GetOvertimeRuleByEmployeeAsync(int employeeId);
    Task<OvertimeRuleDto> CreateUpdateOvertimeRuleAsync(CreateUpdateOvertimeRuleDto dto);

    // Salary
    Task<List<SalaryDto>> GetSalariesByMonthAsync(int month, int year);
    Task<SalaryDto?> GetEmployeeSalaryAsync(int employeeId, int month, int year);
    Task<List<SalaryDto>> CalculateMonthlySalariesAsync(CalculateSalaryDto dto);
    Task<SalaryDto> AdjustSalaryAsync(SalaryAdjustmentDto dto, int month, int year);
    Task MarkSalaryAsPaidAsync(int salaryId);
    Task<List<MonthlyAttendanceSummaryDto>> GetMonthlyAttendanceSummaryAsync(int month, int year);
    Task<byte[]> ExportSalaryReportAsync(int month, int year, string format);
    Task<byte[]> ExportAttendanceReportAsync(int month, int year, string format);
}
