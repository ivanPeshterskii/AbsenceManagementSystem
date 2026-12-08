using System.ComponentModel.DataAnnotations;

namespace AbsenceManagementSystem.DTOs.Admin;

public class UserRoleDto
{
    [Required]
    public string UserId { get; set; } = "";
    [Required]
    public string Role { get; set; } = "";
    public string? Email { get; set; }
}

public record UserListItem(string Id, string Email, string Role);
