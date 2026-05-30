using AutoMapper;
using ClosedXML.Excel;
using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.Interfaces.Services;
using ERP.Domain.Entities.HR;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Services;

public class HRService : IHRService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IExcelService _excel;

    public HRService(AppDbContext db, IMapper mapper, IExcelService excel)
    {
        _db = db;
        _mapper = mapper;
        _excel = excel;
    }

    // ─── Departments ───────────────────────────────────────────────────────────

    public async Task<List<DepartmentDto>> GetDepartmentsAsync()
    {
        var depts = await _db.Departments
            .Include(d => d.Employees.Where(e => e.IsActive && !e.IsDeleted))
            .Where(d => !d.IsDeleted)
            .ToListAsync();
        return _mapper.Map<List<DepartmentDto>>(depts);
    }

    public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
    {
        var dept = await _db.Departments
            .Include(d => d.Employees.Where(e => !e.IsDeleted))
            .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);
        return dept == null ? null : _mapper.Map<DepartmentDto>(dept);
    }

    public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto)
    {
        var dept = _mapper.Map<Department>(dto);
        _db.Departments.Add(dept);
        await _db.SaveChangesAsync();
        return _mapper.Map<DepartmentDto>(dept);
    }

    public async Task<DepartmentDto> UpdateDepartmentAsync(int id, UpdateDepartmentDto dto)
    {
        var dept = await _db.Departments.FindAsync(id)
            ?? throw new KeyNotFoundException("Department not found.");
        _mapper.Map(dto, dept);
        dept.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return _mapper.Map<DepartmentDto>(dept);
    }

    public async Task DeleteDepartmentAsync(int id)
    {
        var dept = await _db.Departments.FindAsync(id)
            ?? throw new KeyNotFoundException("Department not found.");
        dept.IsDeleted = true;
        await _db.SaveChangesAsync();
    }

    // ─── Employees ─────────────────────────────────────────────────────────────

    public async Task<PagedResult<EmployeeDto>> GetEmployeesAsync(PagedRequest request)
    {
        var query = _db.Employees
            .Include(e => e.Department)
            .Include(e => e.OvertimeRule)
            .Where(e => !e.IsDeleted);

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(e =>
                e.FullName.ToLower().Contains(term) ||
                e.EmployeeCode.ToLower().Contains(term) ||
                e.Email!.ToLower().Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new PagedResult<EmployeeDto>(
            _mapper.Map<List<EmployeeDto>>(items),
            total,
            request.PageNumber,
            request.PageSize,
            (int)Math.Ceiling(total / (double)request.PageSize)
        );
    }

    public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
    {
        var emp = await _db.Employees
            .Include(e => e.Department)
            .Include(e => e.OvertimeRule)
            .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
        return emp == null ? null : _mapper.Map<EmployeeDto>(emp);
    }

    public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto dto)
    {
        if (await _db.Employees.AnyAsync(e => e.EmployeeCode == dto.EmployeeCode && !e.IsDeleted))
            throw new ArgumentException($"Employee code {dto.EmployeeCode} already exists.");

        var emp = _mapper.Map<Employee>(dto);
        _db.Employees.Add(emp);
        await _db.SaveChangesAsync();

        var rule = new OvertimeRule
        {
            EmployeeId = emp.Id,
            HasOvertime = dto.HasOvertime,
            OvertimeThresholdHours = dto.OvertimeThresholdHours,
            OvertimeMultiplier = dto.OvertimeMultiplier,
            OvertimeType = dto.HasOvertime ? Domain.Enums.OvertimeType.AfterHours : Domain.Enums.OvertimeType.None
        };
        _db.OvertimeRules.Add(rule);
        await _db.SaveChangesAsync();

        return (await GetEmployeeByIdAsync(emp.Id))!;
    }

    public async Task<EmployeeDto> UpdateEmployeeAsync(int id, UpdateEmployeeDto dto)
    {
        var emp = await _db.Employees.FindAsync(id)
            ?? throw new KeyNotFoundException("Employee not found.");
        _mapper.Map(dto, emp);
        emp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (await GetEmployeeByIdAsync(id))!;
    }

    public async Task DeleteEmployeeAsync(int id)
    {
        var emp = await _db.Employees.FindAsync(id)
            ?? throw new KeyNotFoundException("Employee not found.");
        emp.IsDeleted = true;
        await _db.SaveChangesAsync();
    }

    public async Task<List<EmployeeDto>> SearchEmployeesAsync(string searchTerm)
    {
        var term = searchTerm.ToLower();
        var employees = await _db.Employees
            .Include(e => e.Department)
            .Include(e => e.OvertimeRule)
            .Where(e => !e.IsDeleted && e.IsActive &&
                (e.FullName.ToLower().Contains(term) || e.EmployeeCode.ToLower().Contains(term)))
            .Take(20)
            .ToListAsync();
        return _mapper.Map<List<EmployeeDto>>(employees);
    }

    // ─── Attendance ────────────────────────────────────────────────────────────

    public async Task<List<AttendanceDto>> GetAttendanceByMonthAsync(int month, int year, int? employeeId = null)
    {
        var query = _db.Attendances
            .Include(a => a.Employee)
            .Where(a => !a.IsDeleted &&
                        a.AttendanceDate.Month == month &&
                        a.AttendanceDate.Year == year);

        if (employeeId.HasValue)
            query = query.Where(a => a.EmployeeId == employeeId.Value);

        var list = await query.OrderBy(a => a.EmployeeId).ThenBy(a => a.AttendanceDate).ToListAsync();
        return _mapper.Map<List<AttendanceDto>>(list);
    }

    public async Task<AttendanceDto?> GetAttendanceByIdAsync(int id)
    {
        var att = await _db.Attendances.Include(a => a.Employee)
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
        return att == null ? null : _mapper.Map<AttendanceDto>(att);
    }

    public async Task<int> UploadAttendanceExcelAsync(Stream stream, string fileName, int month, int year)
    {
        var employees = await _db.Employees.Where(e => !e.IsDeleted).ToListAsync();
        var empDict = employees.ToDictionary(e => e.EmployeeCode, e => e);

        int count = 0;
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        ms.Position = 0;
        using var wb = new XLWorkbook(ms);
        var ws = wb.Worksheets.First();
        var rows = ws.RowsUsed().Skip(1).ToList();

        foreach (var row in rows)
        {
            try
            {
                var empCode = row.Cell(1).GetString().Trim();
                var dateStr = row.Cell(2).GetString().Trim();
                var checkInStr = row.Cell(3).GetString().Trim();
                var checkOutStr = row.Cell(4).GetString().Trim();

                if (!empDict.TryGetValue(empCode, out var employee)) continue;
                if (!DateTime.TryParse(dateStr, out var date)) continue;

                var existing = await _db.Attendances.FirstOrDefaultAsync(
                    a => a.EmployeeId == employee.Id && a.AttendanceDate.Date == date.Date);

                if (existing != null) _db.Attendances.Remove(existing);

                var att = new Attendance
                {
                    EmployeeId = employee.Id,
                    AttendanceDate = date,
                    SourceFile = fileName,
                    IsWeekend = date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday
                };

                if (TimeSpan.TryParse(checkInStr, out var ci)) att.CheckIn = ci;
                if (TimeSpan.TryParse(checkOutStr, out var co)) att.CheckOut = co;

                if (att.CheckIn.HasValue && att.CheckOut.HasValue)
                {
                    var raw = (att.CheckOut.Value - att.CheckIn.Value).TotalHours;
                    att.WorkingHours = (decimal)Math.Max(0, raw);

                    var rule = await _db.OvertimeRules.FirstOrDefaultAsync(r => r.EmployeeId == employee.Id);
                    if (rule != null && rule.HasOvertime && att.WorkingHours > rule.OvertimeThresholdHours)
                    {
                        att.OvertimeHours = Math.Min(
                            att.WorkingHours - rule.OvertimeThresholdHours,
                            rule.MaxOvertimeHoursPerDay);
                    }
                }
                else
                {
                    att.IsAbsent = true;
                }

                _db.Attendances.Add(att);
                count++;
            }
            catch { continue; }
        }

        await _db.SaveChangesAsync();
        return count;
    }

    public async Task<List<AttendanceDto>> GetEmployeeAttendanceAsync(int employeeId, int month, int year)
        => await GetAttendanceByMonthAsync(month, year, employeeId);

    // ─── Overtime Rules ────────────────────────────────────────────────────────

    public async Task<List<OvertimeRuleDto>> GetOvertimeRulesAsync()
    {
        var rules = await _db.OvertimeRules
            .Include(r => r.Employee)
            .Where(r => !r.IsDeleted)
            .ToListAsync();
        return _mapper.Map<List<OvertimeRuleDto>>(rules);
    }

    public async Task<OvertimeRuleDto?> GetOvertimeRuleByEmployeeAsync(int employeeId)
    {
        var rule = await _db.OvertimeRules
            .Include(r => r.Employee)
            .FirstOrDefaultAsync(r => r.EmployeeId == employeeId && !r.IsDeleted);
        return rule == null ? null : _mapper.Map<OvertimeRuleDto>(rule);
    }

    public async Task<OvertimeRuleDto> CreateUpdateOvertimeRuleAsync(CreateUpdateOvertimeRuleDto dto)
    {
        var existing = await _db.OvertimeRules.FirstOrDefaultAsync(r => r.EmployeeId == dto.EmployeeId && !r.IsDeleted);
        if (existing != null)
        {
            _mapper.Map(dto, existing);
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            existing = _mapper.Map<OvertimeRule>(dto);
            _db.OvertimeRules.Add(existing);
        }
        await _db.SaveChangesAsync();

        var loaded = await _db.OvertimeRules.Include(r => r.Employee).FirstAsync(r => r.Id == existing.Id);
        return _mapper.Map<OvertimeRuleDto>(loaded);
    }

    // ─── Salary ────────────────────────────────────────────────────────────────

    public async Task<List<SalaryDto>> GetSalariesByMonthAsync(int month, int year)
    {
        var salaries = await _db.Salaries
            .Include(s => s.Employee).ThenInclude(e => e.Department)
            .Where(s => !s.IsDeleted && s.Month == month && s.Year == year)
            .ToListAsync();
        return _mapper.Map<List<SalaryDto>>(salaries);
    }

    public async Task<SalaryDto?> GetEmployeeSalaryAsync(int employeeId, int month, int year)
    {
        var salary = await _db.Salaries
            .Include(s => s.Employee).ThenInclude(e => e.Department)
            .FirstOrDefaultAsync(s => s.EmployeeId == employeeId && s.Month == month && s.Year == year && !s.IsDeleted);
        return salary == null ? null : _mapper.Map<SalaryDto>(salary);
    }

    public async Task<List<SalaryDto>> CalculateMonthlySalariesAsync(CalculateSalaryDto dto)
    {
        var employees = await _db.Employees
            .Include(e => e.OvertimeRule)
            .Include(e => e.Department)
            .Where(e => e.IsActive && !e.IsDeleted)
            .ToListAsync();

        var attendances = await _db.Attendances
            .Where(a => !a.IsDeleted && a.AttendanceDate.Month == dto.Month && a.AttendanceDate.Year == dto.Year)
            .ToListAsync();

        var results = new List<Salary>();
        var daysInMonth = DateTime.DaysInMonth(dto.Year, dto.Month);
        var workingDaysInMonth = Enumerable.Range(1, daysInMonth)
            .Select(d => new DateTime(dto.Year, dto.Month, d))
            .Count(d => d.DayOfWeek != DayOfWeek.Friday && d.DayOfWeek != DayOfWeek.Saturday);

        foreach (var emp in employees)
        {
            var empAttendances = attendances.Where(a => a.EmployeeId == emp.Id).ToList();
            var presentDays = empAttendances.Count(a => !a.IsAbsent && !a.IsWeekend);
            var totalHours = empAttendances.Sum(a => a.WorkingHours);
            var overtimeHours = empAttendances.Sum(a => a.OvertimeHours);

            var dailyRate = emp.BaseSalary / workingDaysInMonth;
            var earnedBase = dailyRate * presentDays;
            decimal overtimeAmount = 0;

            if (emp.OvertimeRule != null && emp.OvertimeRule.HasOvertime)
            {
                var hourlyRate = emp.BaseSalary / (workingDaysInMonth * emp.StandardDailyHours);
                overtimeAmount = overtimeHours * hourlyRate * emp.OvertimeRule.OvertimeMultiplier;
            }

            var existing = await _db.Salaries.FirstOrDefaultAsync(s =>
                s.EmployeeId == emp.Id && s.Month == dto.Month && s.Year == dto.Year);

            if (existing != null)
            {
                existing.TotalWorkingDays = workingDaysInMonth;
                existing.ActualWorkingDays = presentDays;
                existing.TotalWorkingHours = totalHours;
                existing.OvertimeHours = overtimeHours;
                existing.OvertimeAmount = overtimeAmount;
                existing.NetSalary = earnedBase + overtimeAmount + existing.Bonuses - existing.Deductions;
                existing.IsCalculated = true;
                existing.UpdatedAt = DateTime.UtcNow;
                results.Add(existing);
            }
            else
            {
                var salary = new Salary
                {
                    EmployeeId = emp.Id,
                    Month = dto.Month,
                    Year = dto.Year,
                    BaseSalary = emp.BaseSalary,
                    TotalWorkingDays = workingDaysInMonth,
                    ActualWorkingDays = presentDays,
                    TotalWorkingHours = totalHours,
                    OvertimeHours = overtimeHours,
                    OvertimeAmount = overtimeAmount,
                    NetSalary = earnedBase + overtimeAmount,
                    IsCalculated = true
                };
                _db.Salaries.Add(salary);
                results.Add(salary);
            }
        }

        await _db.SaveChangesAsync();

        var loaded = await _db.Salaries
            .Include(s => s.Employee).ThenInclude(e => e.Department)
            .Where(s => s.Month == dto.Month && s.Year == dto.Year && !s.IsDeleted)
            .ToListAsync();
        return _mapper.Map<List<SalaryDto>>(loaded);
    }

    public async Task<SalaryDto> AdjustSalaryAsync(SalaryAdjustmentDto dto, int month, int year)
    {
        var salary = await _db.Salaries
            .Include(s => s.Employee).ThenInclude(e => e.Department)
            .FirstOrDefaultAsync(s => s.EmployeeId == dto.EmployeeId && s.Month == month && s.Year == year)
            ?? throw new KeyNotFoundException("Salary record not found.");

        salary.Deductions = dto.Deductions;
        salary.Bonuses = dto.Bonuses;
        salary.Notes = dto.Notes;
        salary.NetSalary = (salary.BaseSalary * salary.ActualWorkingDays / salary.TotalWorkingDays)
                           + salary.OvertimeAmount + dto.Bonuses - dto.Deductions;
        salary.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return _mapper.Map<SalaryDto>(salary);
    }

    public async Task MarkSalaryAsPaidAsync(int salaryId)
    {
        var salary = await _db.Salaries.FindAsync(salaryId)
            ?? throw new KeyNotFoundException("Salary not found.");
        salary.IsPaid = true;
        salary.PaidAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<List<MonthlyAttendanceSummaryDto>> GetMonthlyAttendanceSummaryAsync(int month, int year)
    {
        var employees = await _db.Employees
            .Include(e => e.Attendances.Where(a => a.AttendanceDate.Month == month && a.AttendanceDate.Year == year))
            .Include(e => e.Salaries.Where(s => s.Month == month && s.Year == year))
            .Where(e => e.IsActive && !e.IsDeleted)
            .ToListAsync();

        return employees.Select(emp =>
        {
            var atts = emp.Attendances.ToList();
            var salary = emp.Salaries.FirstOrDefault();
            var days = DateTime.DaysInMonth(year, month);
            return new MonthlyAttendanceSummaryDto
            {
                EmployeeId = emp.Id, EmployeeName = emp.FullName, EmployeeCode = emp.EmployeeCode,
                Month = month, Year = year, TotalDays = days,
                PresentDays = atts.Count(a => !a.IsAbsent),
                AbsentDays = atts.Count(a => a.IsAbsent),
                TotalWorkingHours = atts.Sum(a => a.WorkingHours),
                TotalOvertimeHours = atts.Sum(a => a.OvertimeHours),
                BaseSalary = emp.BaseSalary,
                OvertimeAmount = salary?.OvertimeAmount ?? 0,
                NetSalary = salary?.NetSalary ?? emp.BaseSalary
            };
        }).ToList();
    }

    public async Task<byte[]> ExportSalaryReportAsync(int month, int year, string format)
    {
        var salaries = await GetSalariesByMonthAsync(month, year);
        if (format.ToLower() == "excel")
            return await _excel.ExportToExcelAsync(salaries, $"Salary Report {month}/{year}");
        return Array.Empty<byte>();
    }

    public async Task<byte[]> ExportAttendanceReportAsync(int month, int year, string format)
    {
        var attendances = await GetAttendanceByMonthAsync(month, year);
        if (format.ToLower() == "excel")
            return await _excel.ExportToExcelAsync(attendances, $"Attendance {month}/{year}");
        return Array.Empty<byte>();
    }
}
