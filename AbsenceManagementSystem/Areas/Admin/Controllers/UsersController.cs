using AbsenceManagementSystem.Common;
using AbsenceManagementSystem.Common.RoleConstraints;
using AbsenceManagementSystem.DTOs.Admin;
using AbsenceManagementSystem.Services;
using AbsenceManagementSystem.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AbsenceManagementSystem.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = PolicyConstraint.AdministratorAccess)]
public class UsersController : Controller
{
    private readonly IUserAdministrationService _service;

    public UsersController(IUserAdministrationService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int page = 1)
        => View(Pagination.Apply(await _service.GetUsersAsync(), search, page, x => x.Email + " " + x.Role, ViewData));

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        if (id == User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();
        var user = await _service.GetUserAsync(id);
        return user == null ? NotFound() : View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] string id, UserRoleDto dto)
    {
        if (id != dto.UserId) return BadRequest();
        if (id == User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();
        var user = await _service.GetUserAsync(id);
        if (user == null) return NotFound();
        dto.Email = user.Email;
        if (ModelState.IsValid)
        {
            try
            {
                await _service.ChangeRoleAsync(id, dto.Role, User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                TempData["Success"] = "User role updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (InvalidOperationException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
        }
        return View(dto);
    }
}
