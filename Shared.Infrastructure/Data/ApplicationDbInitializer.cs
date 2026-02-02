using Auth.Domain.Aggregates;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Order.Domain.Aggregates;
using Order.Domain.ValueObjects.Money;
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

        // Seed products for demo
        await SeedProductsAsync(dbContext);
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

    private static async Task SeedProductsAsync(ApplicationDbContext dbContext)
    {
        // Only seed if no products exist
        if (await dbContext.Set<Product>().AnyAsync())
            return;

        var products = new[]
        {
            Product.Create(
                "Windows 11 Pro",
                "Professional operating system with advanced features for business and power users",
                Money.Create(199.99m, "EUR")
            ),
            Product.Create(
                "Microsoft Office 365",
                "Complete productivity suite including Word, Excel, PowerPoint, and more",
                Money.Create(99.99m, "EUR")
            ),
            Product.Create(
                "Visual Studio Professional",
                "Full-featured IDE for professional developers with advanced debugging tools",
                Money.Create(499.99m, "EUR")
            ),
            Product.Create(
                "Adobe Photoshop",
                "Industry-leading image editing and graphic design software",
                Money.Create(299.99m, "EUR")
            ),
            Product.Create(
                "Norton Antivirus Plus",
                "Comprehensive security solution with real-time threat protection",
                Money.Create(49.99m, "EUR")
            ),
            Product.Create(
                "Cyberpunk 2077",
                "Open-world action-adventure game set in a dystopian future",
                Money.Create(59.99m, "EUR")
            ),
        };

        foreach (var product in products)
        {
            // Clear domain events to avoid publishing during seeding
            product.ClearDomainEvents();
            dbContext.Set<Product>().Add(product);
        }

        await dbContext.SaveChangesAsync();
    }
}
