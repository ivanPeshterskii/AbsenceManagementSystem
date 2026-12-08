using AbsenceManagementSystem.Common.RoleConstraints;
using AbsenceManagementSystem.Tests.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AbsenceManagementSystem.Tests.Services;

[TestFixture]
public class UserAdministrationServiceTests : DatabaseTestBase
{
    private UserManager<ApplicationUser> _manager = null!;
    private UserAdministrationService Service => new(_manager, Db);

    [SetUp]
    public async Task SeedIdentity()
    {
        _manager = new TestUserManager(Db);
        foreach (var role in UserAdministrationService.AssignableRoles)
        {
            Db.Roles.Add(new IdentityRole(role)
            {
                NormalizedName = role.ToUpperInvariant()
            });
        }
        await Db.SaveChangesAsync();
        await CreateUser("actor", "admin@example.test", RoleConstraint.User, RoleConstraint.Administrator);
        await CreateUser("target", "teacher@example.test", RoleConstraint.User, RoleConstraint.Teacher);
        await CreateUser("legacy", "legacy@example.test", RoleConstraint.Director);
        await CreateUser("plain", null);
        Db.ChangeTracker.Clear();
    }

    [TearDown]
    public void DisposeIdentity() => _manager?.Dispose();

    private async Task CreateUser(string id, string? email, params string[] roles)
    {
        var user = new ApplicationUser { Id = id, UserName = email ?? id, Email = email };
        Assert.That((await _manager.CreateAsync(user)).Succeeded, Is.True);
        foreach (var role in roles)
            Assert.That((await _manager.AddToRoleAsync(user, role)).Succeeded, Is.True);
    }

    [TestCase(new string[] { }, RoleConstraint.User)]
    [TestCase(new[] { RoleConstraint.Parent }, RoleConstraint.User)]
    [TestCase(new[] { RoleConstraint.User, RoleConstraint.Teacher }, RoleConstraint.Teacher)]
    [TestCase(new[] { RoleConstraint.Teacher, RoleConstraint.Director }, RoleConstraint.Director)]
    [TestCase(new[] { RoleConstraint.Administrator, RoleConstraint.Director }, RoleConstraint.Administrator)]
    public void DisplayRole_ReturnsHighestAssignableRole(string[] roles, string expected) =>
        Assert.That(UserAdministrationService.DisplayRole(roles), Is.EqualTo(expected));

    [Test]
    public async Task GetUsers_ReturnsAllUsersAndHighestRoles()
    {
        var list = await Service.GetUsersAsync();
        Assert.That(list.Count, Is.EqualTo(4));
        Assert.That(list.Where(x => x.Id != "plain").Select(x => x.Email), Is.Ordered);
        Assert.That(list.Single(x => x.Id == "target").Role, Is.EqualTo(RoleConstraint.Teacher));
        Assert.That(list.Single(x => x.Id == "actor").Role, Is.EqualTo(RoleConstraint.Administrator));
        Assert.That(list.Single(x => x.Id == "plain").Email, Is.EqualTo("plain"));
        Assert.That(list.Single(x => x.Id == "plain").Role, Is.EqualTo(RoleConstraint.User));
    }

    [Test]
    public async Task GetUser_ReturnsDtoAndRole()
    {
        var user = await Service.GetUserAsync("target");
        Assert.That(user!.UserId, Is.EqualTo("target"));
        Assert.That(user.Email, Is.EqualTo("teacher@example.test"));
        Assert.That(user.Role, Is.EqualTo(RoleConstraint.Teacher));
    }

    [Test]
    public async Task GetUser_NoEmail_FallsBackToUsername()
    {
        var user = await Service.GetUserAsync("plain");
        Assert.That(user!.Email, Is.EqualTo("plain"));
        Assert.That(user.Role, Is.EqualTo(RoleConstraint.User));
    }

    [Test]
    public async Task GetUser_Missing_ReturnsNull() =>
        Assert.That(await Service.GetUserAsync("missing"), Is.Null);

    [TestCase("target")]
    [TestCase("")]
    public void ChangeRole_OwnRoleOrMissingActor_Throws(string actorId) =>
        ThrowsMessage<InvalidOperationException>(() => Service.ChangeRoleAsync("target", RoleConstraint.Director, actorId),
            "You cannot change your own role.");

    [TestCase("Unknown")]
    [TestCase(RoleConstraint.Parent)]
    public void ChangeRole_InvalidRole_Throws(string role) =>
        ThrowsMessage<InvalidOperationException>(() => Service.ChangeRoleAsync("target", role, "actor"),
            "Select a valid role.");

    [Test]
    public void ChangeRole_MissingUser_Throws() =>
        Assert.ThrowsAsync<KeyNotFoundException>(() => Service.ChangeRoleAsync("missing", RoleConstraint.Teacher, "actor"));

    [Test]
    public async Task ChangeRole_Promotion_RemovesOldRoleAndUpdatesStamp()
    {
        var oldStamp = (await _manager.FindByIdAsync("target"))!.SecurityStamp;
        await Service.ChangeRoleAsync("target", RoleConstraint.Director, "actor");
        Db.ChangeTracker.Clear();
        var user = (await _manager.FindByIdAsync("target"))!;
        Assert.That(await _manager.GetRolesAsync(user), Is.EquivalentTo(new[] { RoleConstraint.User, RoleConstraint.Director }));
        Assert.That(user.SecurityStamp, Is.Not.EqualTo(oldStamp));
    }

    [Test]
    public async Task ChangeRole_ToUser_RemovesElevatedRoles()
    {
        await Service.ChangeRoleAsync("target", RoleConstraint.User, "actor");
        var user = (await _manager.FindByIdAsync("target"))!;
        Assert.That(await _manager.GetRolesAsync(user), Is.EquivalentTo(new[] { RoleConstraint.User }));
    }

    [Test]
    public async Task ChangeRole_LegacyUser_AddsBaseRole()
    {
        await Service.ChangeRoleAsync("legacy", RoleConstraint.Director, "actor");
        var user = (await _manager.FindByIdAsync("legacy"))!;
        Assert.That(await _manager.GetRolesAsync(user), Is.EquivalentTo(new[] { RoleConstraint.User, RoleConstraint.Director }));
    }

    [Test]
    public async Task ChangeRole_AlreadyAssigned_DoesNotDuplicate()
    {
        await Service.ChangeRoleAsync("target", RoleConstraint.Teacher, "actor");
        var user = (await _manager.FindByIdAsync("target"))!;
        Assert.That(await _manager.GetRolesAsync(user), Is.EquivalentTo(new[] { RoleConstraint.User, RoleConstraint.Teacher }));
    }

    [Test]
    public void ChangeRole_IdentityFailure_ReportsError()
    {
        ((TestUserManager)_manager).FailStampUpdate = true;
        ThrowsMessage<InvalidOperationException>(() => Service.ChangeRoleAsync("target", RoleConstraint.Teacher, "actor"),
            "Security stamp failed.");
    }

    // Real Identity store for normal behaviour, with one injectable failure.
    private sealed class TestUserManager : UserManager<ApplicationUser>
    {
        public bool FailStampUpdate { get; set; }

        public TestUserManager(AbsenceDbContext db) : base(
            new UserStore<ApplicationUser>(db),
            Microsoft.Extensions.Options.Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            new[] { new UserValidator<ApplicationUser>() },
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(),
            null!, NullLogger<UserManager<ApplicationUser>>.Instance)
        {
        }

        public override Task<IdentityResult> UpdateSecurityStampAsync(ApplicationUser user) =>
            FailStampUpdate
                ? Task.FromResult(IdentityResult.Failed(new IdentityError { Description = "Security stamp failed." }))
                : base.UpdateSecurityStampAsync(user);
    }
}
