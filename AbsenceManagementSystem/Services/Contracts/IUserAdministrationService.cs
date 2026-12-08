using AbsenceManagementSystem.DTOs.Admin;

namespace AbsenceManagementSystem.Services.Contracts;

public interface IUserAdministrationService
{
    Task<IReadOnlyList<UserListItem>> GetUsersAsync();
    Task<UserRoleDto?> GetUserAsync(string id);
    Task ChangeRoleAsync(string id, string role, string currentUserId);
}
