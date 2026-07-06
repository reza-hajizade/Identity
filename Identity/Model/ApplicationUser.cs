using Microsoft.AspNetCore.Identity;

namespace Identity.Model
{
    public class ApplicationUser:IdentityUser<Guid>
    {
        public string FullName { get; set; } = default;

    }
}
