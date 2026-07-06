using Identity.Model;

namespace Identity.Service
{
    public interface IJwtTokenGenerator
    {
        Task<string> GenerateTokenAsync(ApplicationUser user);

    }
}
