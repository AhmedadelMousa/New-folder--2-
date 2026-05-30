namespace ERP.Application.DTOs.Common;

public record ApiResponse<T>(bool Success, string? Message, T? Data, List<string>? Errors = null);

public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

public record PagedRequest(
    int PageNumber = 1,
    int PageSize = 20,
    string? SearchTerm = null,
    string? SortBy = null,
    bool SortDescending = false
);

public class DashboardStatsDto
{
    public int TotalEmployees { get; set; }
    public int TotalProducts { get; set; }
    public int LowStockAlerts { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetIncome { get; set; }
    public int PendingInstallments { get; set; }
    public int OverdueInstallments { get; set; }
    public decimal TotalInstallmentsThisMonth { get; set; }
    public List<ChartDataDto> MonthlyRevenue { get; set; } = new();
    public List<ChartDataDto> AttendanceSummary { get; set; } = new();
}

public class ChartDataDto
{
    public string Label { get; set; } = "";
    public decimal Value { get; set; }
    public string? Color { get; set; }
}

public class NotificationDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public string Type { get; set; } = "";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Link { get; set; }
}

public record ExportRequestDto(string Format, int? Month, int? Year, string? Filter);
