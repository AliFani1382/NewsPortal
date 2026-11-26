using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NewsPortal.Application.Interfaces;
using NewsPortal.Domain.Constants;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        ApplicationDBContext context,
        IPasswordHasher passwordHasher,
        IConfiguration configuration)
    {
        await SeedRolesAsync(context);
        await SeedCategoriesAsync(context);
        await SeedCitiesAsync(context);

        await context.SaveChangesAsync();

        await SeedFirstAdminAsync(
            context,
            passwordHasher,
            configuration);
    }

    private static async Task SeedRolesAsync(ApplicationDBContext context)
    {
        var roles = new[]
        {
            new Role
            {
                Name = RoleNames.User
            },
            new Role
            {
                Name = RoleNames.Admin
            }
        };

        foreach (var role in roles)
        {
            var exists = await context.Roles
                .AnyAsync(r => r.Name == role.Name);

            if (!exists)
            {
                await context.Roles.AddAsync(role);
            }
        }
    }

    /// <summary>
    /// Creates the first administrator from configuration
    /// (Seed:Admin:Username / Email / Password / FullName) — only when the
    /// values are present and no administrator exists yet.
    /// </summary>
    private static async Task SeedFirstAdminAsync(
        ApplicationDBContext context,
        IPasswordHasher passwordHasher,
        IConfiguration configuration)
    {
        var username = configuration["Seed:Admin:Username"]?.Trim();
        var email = configuration["Seed:Admin:Email"]?.Trim();
        var password = configuration["Seed:Admin:Password"];
        var fullName = configuration["Seed:Admin:FullName"]?.Trim();

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var adminRole = await context.Roles
            .FirstOrDefaultAsync(r => r.Name == RoleNames.Admin);

        if (adminRole is null)
        {
            return;
        }

        var adminExists = await context.Users
            .AnyAsync(u => u.RoleId == adminRole.Id);

        if (adminExists)
        {
            return;
        }

        if (password.Length < 8)
        {
            throw new InvalidOperationException(
                "Seed:Admin:Password must be at least 8 characters.");
        }

        var existingUser = await context.Users
            .FirstOrDefaultAsync(u =>
                u.Username == username ||
                u.Email == email);

        if (existingUser is not null)
        {
            // An existing account with these credentials becomes the admin.
            existingUser.ChangeRole(adminRole.Id);
            existingUser.VerifyEmail();
        }
        else
        {
            var admin = new User(
                username,
                email,
                passwordHasher.Hash(password),
                string.IsNullOrWhiteSpace(fullName) ? username : fullName,
                adminRole.Id);

            admin.VerifyEmail();

            await context.Users.AddAsync(admin);
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedCategoriesAsync(ApplicationDBContext context)
    {
        var categories = new[]
        {
            new Category
            {
                Name = "فناوری",
                Slug = "technology"
            },
            new Category
            {
                Name = "ورزش",
                Slug = "sport"
            },
            new Category
            {
                Name = "سیاسی",
                Slug = "politics"
            },
            new Category
            {
                Name = "اقتصاد",
                Slug = "economy"
            }
        };

        foreach (var category in categories)
        {
            var exists = await context.Categories
                .AnyAsync(c => c.Slug == category.Slug);

            if (!exists)
            {
                await context.Categories.AddAsync(category);
            }
        }
    }

    private static async Task SeedCitiesAsync(ApplicationDBContext context)
    {
        var cities = new[]
        {
            new City
            {
                Name = "تهران",
                Slug = "tehran"
            },
            new City
            {
                Name = "اهواز",
                Slug = "ahvaz"
            },
            new City
            {
                Name = "تبریز",
                Slug = "tabriz"
            },
            new City
            {
                Name = "شیراز",
                Slug = "shiraz"
            }
        };

        foreach (var city in cities)
        {
            var exists = await context.Cities
                .AnyAsync(c => c.Slug == city.Slug);

            if (!exists)
            {
                await context.Cities.AddAsync(city);
            }
        }
    }
}
