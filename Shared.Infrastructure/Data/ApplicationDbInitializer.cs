using Auth.Domain.Aggregates;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Shared.Core.Domain.Constants;

namespace Shared.Infrastructure.Data;

public static class ApplicationDbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<
            RoleManager<IdentityRole<Guid>>
        >();

        // Ensure database is created
        await dbContext.Database.EnsureCreatedAsync();

        // Seed roles
        await SeedRolesAsync(roleManager);

        // Seed users
        await SeedUsersAsync(userManager);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var role in UserRoles.AllRoles)
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
    }

    private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager)
    {
        if (userManager.Users.Any())
            return;

        var users = new[]
        {
            new
            {
                User = new ApplicationUser
                {
                    UserName = "admin@licensehub.com",
                    Email = "admin@licensehub.com",
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true,
                    MembershipDate = DateTime.UtcNow,
                },
                Password = "Admin@123",
                Roles = new[] { UserRoles.Admin },
            },
            new
            {
                User = new ApplicationUser
                {
                    UserName = "customer@licensehub.com",
                    Email = "customer@licensehub.com",
                    FirstName = "Customer",
                    LastName = "User",
                    EmailConfirmed = true,
                    MembershipDate = DateTime.UtcNow,
                },
                Password = "Customer@123",
                Roles = new[] { UserRoles.Customer },
            },
            new
            {
                User = new ApplicationUser
                {
                    UserName = "multiuser@licensehub.com",
                    Email = "multiuser@licensehub.com",
                    FirstName = "Multi",
                    LastName = "User",
                    EmailConfirmed = true,
                    MembershipDate = DateTime.UtcNow,
                },
                Password = "Multi@123",
                Roles = new[] { UserRoles.Admin, UserRoles.Customer },
            },
        };

        foreach (var userData in users)
        {
            var result = await userManager.CreateAsync(userData.User, userData.Password);
            if (result.Succeeded)
                await userManager.AddToRolesAsync(userData.User, userData.Roles);
        }
    }
}
