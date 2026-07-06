namespace Identity.Controllers.Contracts;

public sealed record LoginRequest(
  string Email,
  string Password);
