using System.Security.Claims;
using AbsenceManagementSystem.Areas.Admin.Controllers;
using AbsenceManagementSystem.Common.RoleConstraints;
using AbsenceManagementSystem.Controllers;
using AbsenceManagementSystem.DTOs.Absences;
using AbsenceManagementSystem.DTOs.Admin;
using AbsenceManagementSystem.DTOs.Children;
using AbsenceManagementSystem.DTOs.Groups;
using AbsenceManagementSystem.DTOs.Teachers;
using AbsenceManagementSystem.Services.Contracts;
using AbsenceManagementSystem.Tests.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging.Abstractions;

namespace AbsenceManagementSystem.Tests.Controllers;

[TestFixture]
public class ControllerTests : DatabaseTestBase
{
    private T Prepare<T>(T controller) where T : Controller
    {
        var http = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "actor") }, "Test"))
        };
        controller.ControllerContext = new ControllerContext { HttpContext = http };
        controller.ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), controller.ModelState);
        controller.TempData = new TempDataDictionary(http, new MemoryTempDataProvider());
        return controller;
    }

    private GroupController Groups => Prepare(new GroupController(new GroupService(Db)));
    private ChildController Children => Prepare(new ChildController(new ChildService(Db), new GroupService(Db)));
    private TeacherController Teachers => Prepare(new TeacherController(new TeacherService(Db), new GroupService(Db)));
    private AbsenceController Absences => Prepare(new AbsenceController(new AbsenceService(Db), new ChildService(Db)));

    [Test]
    public async Task GroupIndex_FiltersAndShowsOverallCounts()
    {
        var controller = Groups;
        var view = (ViewResult)await controller.Index("rain", 1);
        var groups = (IEnumerable<Group>)view.Model!;
        Assert.That(groups.Select(g => g.Name), Is.EqualTo(new[] { "Rainbow" }));
        Assert.That(controller.ViewData["GroupCount"], Is.EqualTo(3));
        Assert.That(controller.ViewData["ChildCount"], Is.EqualTo(4));
        Assert.That(controller.ViewData["TeacherCount"], Is.EqualTo(3));
    }

    [Test]
    public async Task GroupDetails_Missing_ReturnsNotFound() =>
        Assert.That(await Groups.Details(MissingId), Is.TypeOf<NotFoundResult>());

    [Test]
    public async Task GroupAdd_Valid_RedirectsAndSaves()
    {
        var result = await Groups.AddGroup(new CreateDto { Name = "Flowers", AgeGroup = 3 });
        Assert.That(((RedirectToActionResult)result).ActionName, Is.EqualTo(nameof(GroupController.Index)));
        Assert.That(await Db.Groups.AnyAsync(g => g.Name == "Flowers"), Is.True);
    }

    [Test]
    public async Task GroupAdd_InvalidModel_ReturnsFormWithoutPersisting()
    {
        var controller = Groups;
        controller.ModelState.AddModelError("Name", "Required");
        var result = (ViewResult)await controller.AddGroup(new CreateDto { Name = "Flowers", AgeGroup = 3 });
        Assert.That(result.ViewName, Is.EqualTo("Add"));
        Assert.That(await Db.Groups.AnyAsync(g => g.Name == "Flowers"), Is.False);
    }

    [Test]
    public async Task GroupAdd_DuplicateName_ReturnsModelError()
    {
        var controller = Groups;
        var result = (ViewResult)await controller.AddGroup(new CreateDto { Name = "Sunshine", AgeGroup = 4 });
        Assert.That(result.ViewName, Is.EqualTo("Add"));
        Assert.That(controller.ModelState.IsValid, Is.False);
    }

    [Test]
    public async Task GroupUpdate_MismatchedRouteId_ReturnsBadRequest() =>
        Assert.That(await Groups.UpdateGroup(1, new UpdateDto { Id = 2, Name = "Flowers", AgeGroup = 4 }),
            Is.TypeOf<BadRequestResult>());

    [Test]
    public async Task GroupUpdate_MissingGroup_ReturnsNotFound() =>
        Assert.That(await Groups.UpdateGroup(MissingId, new UpdateDto { Id = MissingId, Name = "Flowers", AgeGroup = 4 }),
            Is.TypeOf<NotFoundResult>());

    [Test]
    public async Task ChildIndex_SearchesByGroup()
    {
        var view = (ViewResult)await Children.Index("rainbow");
        Assert.That(((IEnumerable<Child>)view.Model!).Select(c => c.Id), Is.EqualTo(new[] { 3 }));
    }

    [Test]
    public async Task ChildDetails_Missing_ReturnsNotFound() =>
        Assert.That(await Children.Details(MissingId), Is.TypeOf<NotFoundResult>());

    [Test]
    public async Task ChildEdit_MismatchedRouteId_ReturnsBadRequest() =>
        Assert.That(await Children.Edit(1, new ChildDto { Id = 2 }), Is.TypeOf<BadRequestResult>());

    [Test]
    public async Task ChildAdd_Valid_IgnoresPostedIdAndPersists()
    {
        var result = await Children.Add(new ChildDto { Id = 500, FirstName = "Maria", LastName = "Georgieva", GroupId = 1 });
        Assert.That(((RedirectToActionResult)result).ActionName, Is.EqualTo(nameof(ChildController.Index)));
        var saved = await Db.Children.SingleAsync(c => c.FirstName == "Maria");
        Assert.That(saved.Id, Is.Not.EqualTo(500));
    }

    [Test]
    public async Task ChildAdd_InvalidGroup_ReturnsFormWithGroups()
    {
        var controller = Children;
        var view = (ViewResult)await controller.Add(new ChildDto { FirstName = "Maria", LastName = "Georgieva", GroupId = MissingId });
        Assert.That(view.ViewName, Is.EqualTo("Form"));
        Assert.That(controller.ModelState.IsValid, Is.False);
        Assert.That(((ChildDto)view.Model!).Groups.Count(), Is.EqualTo(3));
    }

    [Test]
    public async Task TeacherIndex_FiltersByName()
    {
        var view = (ViewResult)await Teachers.Index("anna");
        Assert.That(((IEnumerable<Teacher>)view.Model!).Select(t => t.Id), Is.EqualTo(new[] { 3, 2 }));
    }

    [Test]
    public async Task TeacherDetails_Missing_ReturnsNotFound() =>
        Assert.That(await Teachers.Details(MissingId), Is.TypeOf<NotFoundResult>());

    [Test]
    public async Task TeacherEdit_MismatchedRouteId_ReturnsBadRequest() =>
        Assert.That(await Teachers.EditTeacher(1, new TeacherDto { Id = 2 }), Is.TypeOf<BadRequestResult>());

    [Test]
    public async Task TeacherAdd_Valid_Persists()
    {
        var result = await Teachers.AddTeacher(new TeacherDto { FirstName = "Maria", LastName = "Georgieva", GroupId = 1 });
        Assert.That(((RedirectToActionResult)result).ActionName, Is.EqualTo(nameof(TeacherController.Index)));
        Assert.That(await Db.Teachers.AnyAsync(t => t.FirstName == "Maria"), Is.True);
    }

    [Test]
    public async Task TeacherAdd_InvalidGroup_ReturnsFormAndError()
    {
        var controller = Teachers;
        var result = (ViewResult)await controller.AddTeacher(new TeacherDto { FirstName = "Maria", LastName = "Georgieva", GroupId = MissingId });
        Assert.That(result.ViewName, Is.EqualTo("Form"));
        Assert.That(controller.ModelState.IsValid, Is.False);
        Assert.That(controller.ViewData["Groups"], Is.Not.Null);
    }

    [Test]
    public async Task AbsenceIndex_FiltersByChildAndType()
    {
        var view = (ViewResult)await Absences.Index(1, "unexcused");
        Assert.That(((IEnumerable<Absence>)view.Model!).Select(a => a.Id), Is.EqualTo(new[] { 1 }));
    }

    [Test]
    public async Task AbsenceEdit_MismatchedRouteId_ReturnsBadRequest() =>
        Assert.That(await Absences.Edit(1, new AbsenceDto { Id = 2 }), Is.TypeOf<BadRequestResult>());

    [Test]
    public async Task AbsenceEdit_Missing_ReturnsNotFound() =>
        Assert.That(await Absences.Edit(MissingId), Is.TypeOf<NotFoundResult>());

    [Test]
    public async Task AbsenceAdd_Valid_SavesAndRedirects()
    {
        var result = await Absences.Add(new AbsenceDto { ChildId = 1, Date = Day.AddDays(2), Type = AbsenceType.Medical, Note = " note " });
        Assert.That(((RedirectToActionResult)result).ActionName, Is.EqualTo(nameof(AbsenceController.Index)));
        var saved = await Db.Absences.SingleAsync(a => a.ChildId == 1 && a.Date == Day.AddDays(2));
        Assert.That(saved.Note, Is.EqualTo("note"));
    }

    [Test]
    public async Task AbsenceAdd_Duplicate_ReturnsFormAndError()
    {
        var controller = Absences;
        var view = (ViewResult)await controller.Add(new AbsenceDto { ChildId = 1, Date = Day, Type = AbsenceType.Medical });
        Assert.That(view.ViewName, Is.EqualTo("Form"));
        Assert.That(controller.ModelState.IsValid, Is.False);
        Assert.That(await Db.Absences.CountAsync(), Is.EqualTo(5));
    }

    [Test]
    public async Task AbsenceDelete_Missing_ReturnsNotFound() =>
        Assert.That(await Absences.DeleteConfirmed(MissingId), Is.TypeOf<NotFoundResult>());

    [TestCase(404, 404)]
    [TestCase(500, 500)]
    [TestCase(200, 404)]
    public void HomeStatus_SetsCorrectHttpCode(int requested, int expected)
    {
        var controller = Prepare(new HomeController(NullLogger<HomeController>.Instance));
        var result = (ViewResult)controller.Status(requested);
        Assert.That(result.ViewName, Is.EqualTo("Status"));
        Assert.That(result.Model, Is.EqualTo(expected));
        Assert.That(controller.Response.StatusCode, Is.EqualTo(expected));
    }

    [Test]
    public void HomeError_Returns500AndRequestIdentifier()
    {
        var controller = Prepare(new HomeController(NullLogger<HomeController>.Instance));
        var view = (ViewResult)controller.Error();
        Assert.That(controller.Response.StatusCode, Is.EqualTo(500));
        Assert.That(((ErrorViewModel)view.Model!).ShowRequestId, Is.True);
    }

    [Test]
    public async Task AdminEdit_OwnRole_ReturnsForbid() =>
        Assert.That(await Prepare(new UsersController(new StubAdminService())).Edit("actor"), Is.TypeOf<ForbidResult>());

    [Test]
    public async Task AdminEdit_MismatchedId_ReturnsBadRequest() =>
        Assert.That(await Prepare(new UsersController(new StubAdminService())).Edit("target", new UserRoleDto { UserId = "other" }),
            Is.TypeOf<BadRequestResult>());

    [Test]
    public async Task AdminEdit_Valid_DelegatesToServiceAndRedirects()
    {
        var service = new StubAdminService();
        var controller = Prepare(new UsersController(service));
        var result = await controller.Edit("target", new UserRoleDto { UserId = "target", Role = RoleConstraint.Director });
        Assert.That(((RedirectToActionResult)result).ActionName, Is.EqualTo(nameof(UsersController.Index)));
        Assert.That(service.LastChange, Is.EqualTo(("target", RoleConstraint.Director, "actor")));
    }

    private sealed class StubAdminService : IUserAdministrationService
    {
        public (string, string, string)? LastChange { get; private set; }

        public Task<IReadOnlyList<UserListItem>> GetUsersAsync() =>
            Task.FromResult<IReadOnlyList<UserListItem>>(Array.Empty<UserListItem>());

        public Task<UserRoleDto?> GetUserAsync(string id) =>
            Task.FromResult<UserRoleDto?>(id == "target" ? new UserRoleDto { UserId = id, Email = "target@example.test", Role = RoleConstraint.Teacher } : null);

        public Task ChangeRoleAsync(string id, string role, string currentUserId)
        {
            LastChange = (id, role, currentUserId);
            return Task.CompletedTask;
        }
    }

    private sealed class MemoryTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
