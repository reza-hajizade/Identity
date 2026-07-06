using Identity.Constants;
using Identity.Model;
using Identity.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Identity.Data;
public sealed class IdentitySeedData
{
    private readonly IdentityAppDbContext _dbContext;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SeedDataOptions _options;
    public IdentitySeedData(
        IdentityAppDbContext dbContext,
        RoleManager<ApplicationRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IOptions<SeedDataOptions> options)
    {
        _dbContext = dbContext;
        _roleManager = roleManager;
        _userManager = userManager;
        _options = options.Value;
    }

    public async Task SeedAsync()
    {
        await _dbContext.Database.MigrateAsync();

        await SeedRolesAsync();
        await SeedPermissionsAsync();
        await SeedRolePermissionsAsync();
        await SeedAdminUserAsync();
    }

    private async Task SeedRolesAsync()
    {
        foreach (var roleName in Roles.All)
        {
            var exists = await _roleManager.RoleExistsAsync(roleName);

            if (exists)
            {
                continue;
            }

            var role = new ApplicationRole
            {
                Id = Guid.NewGuid(),
                Name = roleName,
                NormalizedName = roleName.ToUpperInvariant()
            };

            var result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(x => x.Description));
                throw new InvalidOperationException($"Failed to create role '{roleName}': {errors}");
            }
        }
    }

    private async Task SeedPermissionsAsync()
    {
        var permissions = new List<Permission>
        {
            new() { Name = Permissions.OrdersCreate, Description = "Can create orders" },
            new() { Name = Permissions.OrdersRead, Description = "Can read orders" },
            new() { Name = Permissions.OrdersCancel, Description = "Can cancel orders" },
            new() { Name = Permissions.InventoryRead, Description = "Can read inventory" },
            new() { Name = Permissions.InventoryUpdate, Description = "Can update inventory" },
            new() { Name = Permissions.InventoryReserve, Description = "Can reserve inventory" }
        };

        var existingPermissionNames = await _dbContext.Permissions
            .Select(x => x.Name)
            .ToListAsync();

        var newPermissions = permissions
            .Where(x => !existingPermissionNames.Contains(x.Name))
            .ToList();

        if (newPermissions.Count > 0)
        {
            await _dbContext.Permissions.AddRangeAsync(newPermissions);
            await _dbContext.SaveChangesAsync();
        }
    }

    private async Task SeedRolePermissionsAsync()
    {
        var rolePermissions = new Dictionary<string, string[]>
        {
            [Roles.Admin] =
            [
                Permissions.OrdersCreate,
                Permissions.OrdersRead,
                Permissions.OrdersCancel,
                Permissions.InventoryRead,
                Permissions.InventoryUpdate,
                Permissions.InventoryReserve
            ],

            [Roles.Customer] =
            [
                Permissions.OrdersCreate,
                Permissions.OrdersRead
            ],

            [Roles.InventoryManager] =
            [
                Permissions.InventoryRead,
                Permissions.InventoryUpdate,
                Permissions.InventoryReserve
            ]
        };

        foreach (var item in rolePermissions)
        {
            var roleName = item.Key;
            var permissionNames = item.Value;

            var role = await _roleManager.FindByNameAsync(roleName);

            if (role is null)
            {
                continue;
            }

            var permissions = await _dbContext.Permissions
                .Where(x => permissionNames.Contains(x.Name))
                .ToListAsync();

            foreach (var permission in permissions)
            {
                var exists = await _dbContext.RolePermissions
                    .AnyAsync(x =>
                        x.RoleId == role.Id &&
                        x.PermissionId == permission.Id);

                if (exists)
                {
                    continue;
                }

                _dbContext.RolePermissions.Add(new RolePermission
                {
                    RoleId = role.Id,
                    PermissionId = permission.Id
                });
            }
        }

        await _dbContext.SaveChangesAsync();
    }

    private async Task SeedAdminUserAsync()
    {
        var adminEmail = _options.Admin.Email;
        var adminPassword = _options.Admin.Password;
        var adminFullName = _options.Admin.FullName;

        if (string.IsNullOrWhiteSpace(adminEmail))
        {
            throw new InvalidOperationException("SeedData:Admin:Email is not configured.");
        }

        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            throw new InvalidOperationException("SeedData:Admin:Password is not configured.");
        }

        var adminUser = await _userManager.FindByEmailAsync(adminEmail);

        if (adminUser is not null)
        {
            var isInAdminRole = await _userManager.IsInRoleAsync(
                adminUser,
                Roles.Admin);

            if (!isInAdminRole)
            {
                var addRoleResult = await _userManager.AddToRoleAsync(
                    adminUser,
                    Roles.Admin);

                if (!addRoleResult.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        addRoleResult.Errors.Select(x => x.Description));

                    throw new InvalidOperationException(
                        $"Failed to assign Admin role to existing admin user: {errors}");
                }
            }

            return;
        }

        adminUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FullName = adminFullName,
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(
            adminUser,
            adminPassword);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                ", ",
                createResult.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"Failed to create admin user: {errors}");
        }

        var roleResult = await _userManager.AddToRoleAsync(
            adminUser,
            Roles.Admin);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                ", ",
                roleResult.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"Failed to assign Admin role to admin user: {errors}");
        }
    }
}

