using Microsoft.AspNetCore.Identity;

namespace Identity.Model;


    public class ApplicationRole : IdentityRole<Guid>
    {
        public ICollection<RolePermission> RolePermissions { get; set; } = [];
    }

