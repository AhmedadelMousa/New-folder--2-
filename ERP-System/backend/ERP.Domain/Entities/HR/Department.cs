using ERP.Domain.Common;

namespace ERP.Domain.Entities.HR;

public class Department : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ManagerName { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
