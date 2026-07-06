using Identity.Constants;
using Identity.Controllers.Contracts;
using Identity.Model;
using Identity.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Identity.Constants;

namespace Identity.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthController(UserManager<ApplicationUser> userManager, 
        RoleManager<ApplicationRole> roleManager, 
        SignInManager<ApplicationUser> signInManager, 
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(Contracts.RegisterRequest registerRequest)
    {
        var existingUser = await _userManager.FindByEmailAsync(registerRequest.Email);

        if (existingUser is not null)
        {
            return BadRequest(new
            {
                Message = "User already exists"
            });
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FullName = registerRequest.FullName,
            UserName = registerRequest.Email,
            Email = registerRequest.Email,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(
            user,
            registerRequest.Password);

        if (!createResult.Succeeded)
        {
            return BadRequest(createResult.Errors);
        }

        var defaultRole = Roles.Customer;

        var roleExists = await _roleManager.RoleExistsAsync(defaultRole);

        if (!roleExists)
        {
            return StatusCode(500, new
            {
                Message = "Default role is not configured. Please check seed data."
            });
        }

        var addRoleResult = await _userManager.AddToRoleAsync(user, defaultRole);

        if (!addRoleResult.Succeeded)
        {
            return BadRequest(addRoleResult.Errors);
        }

        var token = await _jwtTokenGenerator.GenerateTokenAsync(user);

        return Ok(new AuthResponse(
            user.Id,
            user.FullName,
            user.Email!,
            token));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest loginRequest)
    {
        var user=await _userManager.FindByEmailAsync(loginRequest.Email);

        if(user is null)
        {
            return Unauthorized(new
            {
                Message = "Invalid email or password"
            });
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            loginRequest.Password,
            lockoutOnFailure: false
            );


        if (!result.Succeeded)
        {
            return Unauthorized(new
            {
                Message = "Invalid email or password"
            });
        }

        var token = await _jwtTokenGenerator.GenerateTokenAsync(user);

        return Ok(new AuthResponse(
            user.Id,
            user.FullName,
            user.Email,
            token
            ));

    }
   
}
