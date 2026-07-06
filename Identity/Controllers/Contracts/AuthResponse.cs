namespace Identity.Controllers.Contracts;


public sealed record AuthResponse(
    Guid UserId,
    string FullName,
    string Email,
    string AccessToken);
