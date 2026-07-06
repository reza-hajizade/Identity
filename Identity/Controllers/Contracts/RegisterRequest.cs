namespace Identity.Controllers.Contracts;

public sealed record RegisterRequest(
    string FullName,
    string Email,
    string Password
   );
