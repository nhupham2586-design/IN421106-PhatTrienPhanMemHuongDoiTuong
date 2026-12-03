using Microsoft.AspNetCore.Identity;
using ShopOnline.Ch05.Domain.Entities;

namespace ShopOnline.Ch05.API;

/// <summary>3 tai khoan mau cho demo; mat khau co the ghi de trong user-secrets/config.</summary>
public static class IdentitySeeder
{
    public static async Task SeedAsync(
        UserManager<AppUser> users,
        RoleManager<AppRole> roles,
        IConfiguration configuration)
    {
        foreach (var name in new[] { Roles.Admin, Roles.Organizer, Roles.Member })
        {
            if (!await roles.RoleExistsAsync(name))
                await roles.CreateAsync(new AppRole { Name = name });
        }

        await SeedUserAsync(users, configuration, "Admin",
            "admin@shop.local", "Admin@12345", Roles.Admin, addQrClaim: true);
        await SeedUserAsync(users, configuration, "Organizer",
            "organizer@shop.local", "Organizer@12345", Roles.Organizer, addQrClaim: true);
        await SeedUserAsync(users, configuration, "Member",
            "member@shop.local", "Member@12345", Roles.Member, addQrClaim: false);
    }

    private static async Task SeedUserAsync(
        UserManager<AppUser> users,
        IConfiguration configuration,
        string prefix,
        string defaultEmail,
        string defaultPassword,
        string role,
        bool addQrClaim)
    {
        var email = configuration[$"SeedUsers:{prefix}:Email"] ?? defaultEmail;
        var password = configuration[$"SeedUsers:{prefix}:Password"] ?? defaultPassword;

        if (await users.FindByEmailAsync(email) is not null)
            return; // chay lai khong tao trung

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            DisplayName = prefix
        };
        var result = await users.CreateAsync(user, password); // password se duoc bam Argon2id
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Khong tao duoc user {email}: {string.Join("; ", result.Errors.Select(e => e.Description))}");

        await users.AddToRoleAsync(user, role);
        if (addQrClaim)
            await users.AddClaimAsync(user,
                new System.Security.Claims.Claim(Permissions.QrIssue, "true"));
    }
}
