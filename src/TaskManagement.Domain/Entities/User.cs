using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? FullName { get; set; }

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
