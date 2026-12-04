using AbsenceManagementSystem.Common.RoleConstraints;
using AbsenceManagementSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace AbsenceManagementSystem.Data;

public static class IdentityDataSeeder
{
    public static async Task SeedRolesAsync(
        RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in RoleConstraint.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                EnsureSuccess(
                    await roleManager.CreateAsync(
                        new IdentityRole(role)));
            }
        }
    }

    public static async Task SeedAdministratorAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        var email =
            configuration["SeedAdministrator:Email"];

        var password =
            configuration["SeedAdministrator:Password"];

        if (string.IsNullOrWhiteSpace(email) &&
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Configure both administrator secrets.");
        }

        var user = await userManager.FindByEmailAsync(email);

        if (user != null)
        {
            if (!await userManager.IsInRoleAsync(
                user, RoleConstraint.Administrator))
            {
                throw new InvalidOperationException(
                    "Seed administrator email is already registered.");
            }

            return;
        }

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        EnsureSuccess(
            await userManager.CreateAsync(user, password));

        var result = await userManager.AddToRoleAsync(
            user, RoleConstraint.Administrator);

        if (!result.Succeeded)
        {
            EnsureSuccess(
                await userManager.DeleteAsync(user));

            EnsureSuccess(result);
        }
    }

    public static async Task RemoveUnusedParentRoleAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        var role = await roleManager.FindByNameAsync("Parent");

        if (role != null &&
            (await userManager.GetUsersInRoleAsync("Parent")).Count == 0)
        {
            EnsureSuccess(
                await roleManager.DeleteAsync(role));
        }
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                    result.Errors.Select(e => e.Description)));
        }
    }
}