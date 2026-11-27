using ClinicSpace.Core.Enums;

namespace ClinicSpace.Core.Entities;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public RoleId RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public ICollection<ClinicalSpaceRequest> Requests { get; set; } = new List<ClinicalSpaceRequest>();
}