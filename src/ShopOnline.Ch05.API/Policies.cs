using Microsoft.AspNetCore.Authorization;
using ShopOnline.Ch05.Domain.Entities;

namespace ShopOnline.Ch05.API;

/// <summary>Policy = luat co ten; doi luat mot cho, moi endpoint dung chung deu doi (slide 5.3).</summary>
public static class Policies
{
    public const string AdminOnly = "AdminOnly";
    public const string CanIssueQr = "CanIssueQr";

    public static void Configure(AuthorizationOptions options)
    {
        options.AddPolicy(AdminOnly, p => p.RequireRole(Roles.Admin));

        options.AddPolicy(CanIssueQr, p => p.RequireAssertion(ctx =>
            ctx.User.IsInRole(Roles.Admin) ||
            ctx.User.HasClaim(Permissions.QrIssue, "true")));
    }
}
