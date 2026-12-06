namespace AbsenceManagementSystem.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using AbsenceManagementSystem.Common;
    using AbsenceManagementSystem.Common.RoleConstraints;
    using AbsenceManagementSystem.DTOs.Absences;
    using AbsenceManagementSystem.Models;
    using AbsenceManagementSystem.Services.Contracts;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.EntityFrameworkCore;

    [Authorize(Policy = PolicyConstraint.StaffAccess)]
    public class AbsenceController : Controller
    {
        private readonly IAbsenceService _service;
        private readonly IChildService _childService;

        public AbsenceController(IAbsenceService service, IChildService childService)
        {
            _service = service;
            _childService = childService;
        }

        [HttpGet("Absences")]
        public async Task<IActionResult> Index(int? childId = null, string? search = null, int page = 1)
        {
            var items = childId.HasValue ? await _service.GetByChildIdAsync(childId.Value) : await _service.GetAllAsync();
            ViewBag.ChildId = childId;
            return View(Pagination.Apply(items, search, page, x => x.Child.FirstName + " " + x.Child.LastName + " " + x.Child.Group.Name + " " + x.Type, ViewData));
        }

        [Authorize(Policy = PolicyConstraint.StaffAccess)]
        [HttpGet("Absence/Add")]
        public async Task<IActionResult> Add(int? childId)
        {
            await LoadChildren();
            return View("Form", new AbsenceDto { ChildId = childId ?? 0 });
        }

        [Authorize(Policy = PolicyConstraint.StaffAccess)]
        [HttpGet("Absence/Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            await LoadChildren();
            return View("Form", new AbsenceDto { Id = id, ChildId = item.ChildId, Date = item.Date, Type = item.Type, Note = item.Note });
        }

        [Authorize(Policy = PolicyConstraint.StaffAccess)]
        [ValidateAntiForgeryToken]
        [HttpPost("Absence/Add")]
        public async Task<IActionResult> Add(AbsenceDto dto)
        {
            dto.Id = 0;
            return await Save(dto, false);
        }

        [Authorize(Policy = PolicyConstraint.StaffAccess)]
        [ValidateAntiForgeryToken]
        [HttpPost("Absence/Edit/{id:int}")]
        public async Task<IActionResult> Edit([FromRoute] int id, AbsenceDto dto)
        {
            if (id != dto.Id) return BadRequest();
            if (await _service.GetByIdAsync(id) == null) return NotFound();
            return await Save(dto, true);
        }

        private async Task<IActionResult> Save(AbsenceDto dto, bool update)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var item = new Absence { Id = dto.Id, ChildId = dto.ChildId, Date = dto.Date!.Value, Type = dto.Type!.Value, Note = dto.Note?.Trim() };
                    if (update) await _service.UpdateAsync(item);
                    else await _service.AddAsync(item);
                    TempData["Success"] = "Absence saved successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
                catch (ArgumentException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
                catch (KeyNotFoundException) { return NotFound(); }
                catch (DbUpdateException) { ModelState.AddModelError(string.Empty, "The record could not be saved. Check the selected child."); }
            }
            await LoadChildren();
            return View("Form", dto);
        }

       
        [HttpGet("Absence/Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _service.GetByIdAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        [ValidateAntiForgeryToken]
        [HttpPost("Absence/Delete/{id:int}")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
        {
            if (!await _service.DeleteAsync(id))
            {
                return NotFound();
            }

            TempData["Success"] = "Absence deleted.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadChildren()
        {
            var children = await _childService.GetAllAsync();
            ViewBag.Children = new SelectList(children.Select(c => new { c.Id, Name = c.FirstName + " " + c.LastName + " — " + c.Group.Name }), "Id", "Name");
        }
    }
}

