using ClosedXML.Excel;
using ERP.Application.Interfaces.Services;
using ERP.Domain.Entities.HR;

namespace ERP.Infrastructure.Services;

public class ExcelService : IExcelService
{
    public async Task<List<Attendance>> ParseAttendanceExcelAsync(Stream stream, string fileName, int month, int year)
    {
        var attendances = new List<Attendance>();

        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        ms.Position = 0;

        using var workbook = new XLWorkbook(ms);
        var worksheet = workbook.Worksheets.First();
        var rows = worksheet.RowsUsed().Skip(1); // Skip header row

        foreach (var row in rows)
        {
            try
            {
                var employeeCodeCell = row.Cell(1).GetString().Trim();
                var dateCell = row.Cell(2).GetString().Trim();
                var checkInCell = row.Cell(3).GetString().Trim();
                var checkOutCell = row.Cell(4).GetString().Trim();

                if (string.IsNullOrEmpty(employeeCodeCell)) continue;

                var attendance = new Attendance
                {
                    AttendanceDate = DateTime.Parse(dateCell),
                    SourceFile = fileName
                };

                if (!string.IsNullOrEmpty(checkInCell) && TimeSpan.TryParse(checkInCell, out var checkIn))
                    attendance.CheckIn = checkIn;

                if (!string.IsNullOrEmpty(checkOutCell) && TimeSpan.TryParse(checkOutCell, out var checkOut))
                    attendance.CheckOut = checkOut;

                if (attendance.CheckIn.HasValue && attendance.CheckOut.HasValue)
                {
                    var hours = (attendance.CheckOut.Value - attendance.CheckIn.Value).TotalHours;
                    attendance.WorkingHours = (decimal)Math.Max(0, hours);
                }
                else
                {
                    attendance.IsAbsent = true;
                }

                attendance.IsWeekend = attendance.AttendanceDate.DayOfWeek == DayOfWeek.Friday ||
                                       attendance.AttendanceDate.DayOfWeek == DayOfWeek.Saturday;

                attendances.Add(attendance);
            }
            catch { continue; }
        }

        return attendances;
    }

    public async Task<byte[]> ExportToExcelAsync<T>(List<T> data, string sheetName)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add(sheetName);

        if (!data.Any()) return Array.Empty<byte>();

        var properties = typeof(T).GetProperties();

        // Headers
        for (int i = 0; i < properties.Length; i++)
        {
            var cell = worksheet.Cell(1, i + 1);
            cell.Value = properties[i].Name;
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
            cell.Style.Font.FontColor = XLColor.White;
        }

        // Data rows
        for (int row = 0; row < data.Count; row++)
        {
            for (int col = 0; col < properties.Length; col++)
            {
                var value = properties[col].GetValue(data[row]);
                var cell = worksheet.Cell(row + 2, col + 1);
                if (value != null)
                    cell.Value = value.ToString();

                if (row % 2 == 0)
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#EBF3FB");
            }
        }

        worksheet.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        return await Task.FromResult(ms.ToArray());
    }
}
