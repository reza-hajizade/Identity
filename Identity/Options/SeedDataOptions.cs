namespace Identity.Options
{

    public sealed class SeedDataOptions
    {
        public bool Enabled { get; set; }

        public SeedAdminOptions Admin { get; set; } = new();
    }

    public sealed class SeedAdminOptions
    {
        public string Email { get; set; } = default!;

        public string Password { get; set; } = default!;

        public string FullName { get; set; } = "Admin User";
    }
}
