namespace Identity.Model;

public class Permission
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;

    public string Description { get; set; } = default!;

    public ICollection<RolePermission> RolePermissions { get; set; } = [];
}
