using System.Collections;
using System.Globalization;
using System.Reflection;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Data;

public interface IExcelStore
{
    bool IsLoading { get; }
    bool Exists();
    void LoadInto(AppDbContext db);
    void SaveFrom(AppDbContext db);
}

/// <summary>
/// Uses a single Excel workbook as the application's storage. One worksheet per
/// entity type; columns are the entity's mapped scalar properties (from the EF model).
/// Data is read into the in-memory DbContext on startup and written back on every save.
/// </summary>
public class ExcelStore : IExcelStore
{
    private readonly string _path;
    private readonly object _lock = new();

    public bool IsLoading { get; private set; }

    public ExcelStore(string path) => _path = path;

    public bool Exists() => File.Exists(_path);

    private static readonly MethodInfo SetGeneric = typeof(DbContext).GetMethods()
        .Single(m => m.Name == nameof(DbContext.Set) && m.IsGenericMethodDefinition && m.GetParameters().Length == 0);

    private static readonly MethodInfo IgnoreFilters = typeof(EntityFrameworkQueryableExtensions).GetMethods()
        .Single(m => m.Name == nameof(EntityFrameworkQueryableExtensions.IgnoreQueryFilters)
                     && m.IsGenericMethodDefinition && m.GetParameters().Length == 1);

    private static IEnumerable<object> GetAll(DbContext db, Type clr)
    {
        var set = SetGeneric.MakeGenericMethod(clr).Invoke(db, null)!;
        var query = IgnoreFilters.MakeGenericMethod(clr).Invoke(null, new[] { set })!;
        foreach (var o in (IEnumerable)query) yield return o;
    }

    public void SaveFrom(AppDbContext db)
    {
        lock (_lock)
        {
            using var wb = new XLWorkbook();
            foreach (var et in db.Model.GetEntityTypes())
            {
                var clr = et.ClrType;
                var props = et.GetProperties()
                    .Where(p => p.PropertyInfo != null)
                    .ToList();

                var ws = wb.Worksheets.Add(clr.Name);
                for (int i = 0; i < props.Count; i++)
                    ws.Cell(1, i + 1).Value = props[i].Name;

                int row = 2;
                foreach (var entity in GetAll(db, clr))
                {
                    for (int i = 0; i < props.Count; i++)
                    {
                        var value = props[i].PropertyInfo!.GetValue(entity);
                        WriteCell(ws.Cell(row, i + 1), value);
                    }
                    row++;
                }
                ws.Row(1).Style.Font.Bold = true;
                ws.Columns().AdjustToContents();
            }

            var dir = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            wb.SaveAs(_path);
        }
    }

    public void LoadInto(AppDbContext db)
    {
        lock (_lock)
        {
            IsLoading = true;
            try
            {
                using var wb = new XLWorkbook(_path);
                foreach (var et in db.Model.GetEntityTypes())
                {
                    var clr = et.ClrType;
                    if (!wb.TryGetWorksheet(clr.Name, out var ws)) continue;

                    var props = et.GetProperties().Where(p => p.PropertyInfo != null).ToList();
                    int lastCol = ws.LastColumnUsed()?.ColumnNumber() ?? 0;
                    var colByHeader = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                    for (int c = 1; c <= lastCol; c++)
                    {
                        var h = ws.Cell(1, c).GetString().Trim();
                        if (!string.IsNullOrEmpty(h)) colByHeader[h] = c;
                    }

                    int lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;
                    for (int r = 2; r <= lastRow; r++)
                    {
                        if (ws.Row(r).IsEmpty()) continue;
                        var entity = Activator.CreateInstance(clr)!;
                        foreach (var p in props)
                        {
                            if (!colByHeader.TryGetValue(p.Name, out var c)) continue;
                            var value = ParseCell(ws.Cell(r, c), p.ClrType);
                            if (value != null || Nullable.GetUnderlyingType(p.ClrType) != null || !p.ClrType.IsValueType)
                                p.PropertyInfo!.SetValue(entity, value);
                        }
                        db.Add(entity);
                    }
                }
                db.SaveChanges(); // sync save -> not written back to Excel (only async save writes back)
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

    private static void WriteCell(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null: cell.Clear(XLClearOptions.Contents); break;
            case string s: cell.Value = s; break;
            case bool b: cell.Value = b; break;
            case DateTime dt: cell.Value = dt; break;
            case TimeSpan ts: cell.Value = ts; break;
            case decimal m: cell.Value = m; break;
            case double d: cell.Value = d; break;
            case float f: cell.Value = (double)f; break;
            case int i: cell.Value = i; break;
            case long l: cell.Value = l; break;
            case Guid g: cell.Value = g.ToString(); break;
            case Enum e: cell.Value = e.ToString(); break;
            default: cell.Value = value.ToString(); break;
        }
    }

    private static object? ParseCell(IXLCell cell, Type targetType)
    {
        var t = Nullable.GetUnderlyingType(targetType) ?? targetType;
        bool nullable = Nullable.GetUnderlyingType(targetType) != null || !targetType.IsValueType;

        if (cell.IsEmpty() || string.IsNullOrWhiteSpace(cell.GetString()))
            return nullable ? null : Activator.CreateInstance(t);

        try
        {
            if (t == typeof(string)) return cell.GetString();
            if (t == typeof(bool)) return cell.GetBoolean();
            if (t == typeof(DateTime)) return cell.GetDateTime();
            if (t == typeof(TimeSpan)) return cell.GetTimeSpan();
            if (t == typeof(int)) return (int)Math.Round(cell.GetDouble());
            if (t == typeof(long)) return (long)Math.Round(cell.GetDouble());
            if (t == typeof(decimal)) return (decimal)cell.GetDouble();
            if (t == typeof(double)) return cell.GetDouble();
            if (t == typeof(Guid)) return Guid.Parse(cell.GetString());
            if (t.IsEnum) return Enum.Parse(t, cell.GetString(), ignoreCase: true);
            return Convert.ChangeType(cell.GetString(), t, CultureInfo.InvariantCulture);
        }
        catch
        {
            return nullable ? null : Activator.CreateInstance(t);
        }
    }
}
