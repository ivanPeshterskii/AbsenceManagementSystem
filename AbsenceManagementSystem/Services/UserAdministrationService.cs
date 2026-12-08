using AbsenceManagementSystem.Common.RoleConstraints;
using AbsenceManagementSystem.Data;
using AbsenceManagementSystem.DTOs.Admin;
using AbsenceManagementSystem.Models;
using AbsenceManagementSystem.Services.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AbsenceManagementSystem.Services;

public class UserAdministrationService : IUserAdministrationService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly AbsenceDbContext _context;

    public static IReadOnlyList<string> AssignableRoles { get; } = Array.AsReadOnly(new[]
    {
        RoleConstraint.User, RoleConstraint.Teacher, RoleConstraint.Director, RoleConstraint.Administrator
    });

    public UserAdministrationService(UserManager<ApplicationUser> users, AbsenceDbContext context)
    {
        _users = users;
        _context = context;
    }

    public async Task<IReadOnlyList<UserListItem>> GetUsersAsync()
    {
        var users = await _users.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync();
        var items = new List<UserListItem>();
        foreach (var user in users)
            items.Add(new UserListItem(user.Id, user.Email ?? user.UserName ?? "", DisplayRole(await _users.GetRolesAsync(user))));
        return items;
    }

    public async Task<UserRoleDto?> GetUserAsync(string id)
    {
        var user = await _users.FindByIdAsync(id);
        return user == null ? null : new UserRoleDto
        {
            UserId = user.Id,
            Email = user.Email ?? user.UserName ?? "",
            Role = DisplayRole(await _users.GetRolesAsync(user))
        };
    }

    public static string DisplayRole(IEnumerable<string> roles) =>
        AssignableRoles.Reverse().FirstOrDefault(roles.Contains) ?? RoleConstraint.User;

    public async Task ChangeRoleAsync(string id, string role, string currentUserId)
    {
        if (string.IsNullOrEmpty(currentUserId) || id == currentUserId)
            throw new InvalidOperationException("You cannot change your own role.");
        if (!AssignableRoles.Contains(role))
            throw new InvalidOperationException("Select a valid role.");

        var user = await _users.FindByIdAsync(id) ?? throw new KeyNotFoundException();
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var existing = await _users.GetRolesAsync(user);
        var remove = existing.Where(r => r != role && r != RoleConstraint.User).ToArray();
        if (remove.Length > 0) Ensure(await _users.RemoveFromRolesAsync(user, remove));
        if (!existing.Contains(RoleConstraint.User))
            Ensure(await _users.AddToRoleAsync(user, RoleConstraint.User));
        if (role != RoleConstraint.User && !existing.Contains(role))
            Ensure(await _users.AddToRoleAsync(user, role));

        Ensure(await _users.UpdateSecurityStampAsync(user));
        await transaction.CommitAsync();
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
