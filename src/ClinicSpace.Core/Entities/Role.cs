using ClinicSpace.Core.Enums;

namespace ClinicSpace.Core.Entities;

public class Role
{
    public RoleId Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
}
