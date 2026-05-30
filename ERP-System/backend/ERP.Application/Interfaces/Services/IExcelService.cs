using ERP.Domain.Entities.HR;

namespace ERP.Application.Interfaces.Services;

public interface IExcelService
{
    Task<List<Attendance>> ParseAttendanceExcelAsync(Stream stream, string fileName, int month, int year);
    Task<byte[]> ExportToExcelAsync<T>(List<T> data, string sheetName);
}
