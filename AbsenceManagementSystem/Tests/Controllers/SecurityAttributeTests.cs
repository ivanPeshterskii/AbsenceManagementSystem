using System.Reflection;
using AbsenceManagementSystem.Areas.Admin.Controllers;
using AbsenceManagementSystem.Common.RoleConstraints;
using AbsenceManagementSystem.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AbsenceManagementSystem.Tests.Controllers;

[TestFixture]
public class SecurityAttributeTests
{
    [TestCase(typeof(GroupController), PolicyConstraint.StaffAccess)]
    [TestCase(typeof(ChildController), PolicyConstraint.StaffAccess)]
    [TestCase(typeof(TeacherController), PolicyConstraint.StaffAccess)]
    [TestCase(typeof(AbsenceController), PolicyConstraint.StaffAccess)]
    [TestCase(typeof(UsersController), PolicyConstraint.AdministratorAccess)]
    public void Controller_RequiresExpectedPolicy(Type controller, string expected) =>
        Assert.That(controller.GetCustomAttribute<AuthorizeAttribute>()?.Policy, Is.EqualTo(expected));

    [TestCase(typeof(GroupController))]
    [TestCase(typeof(ChildController))]
    [TestCase(typeof(TeacherController))]
    [TestCase(typeof(AbsenceController))]
    [TestCase(typeof(UsersController))]
    public void WriteActions_RequireAntiForgeryToken(Type controller)
    {
        var postActions = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttribute<HttpPostAttribute>() != null).ToArray();

        Assert.That(postActions, Is.Not.Empty);
        foreach (var method in postActions)
            Assert.That(method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>(), Is.Not.Null, method.Name);
    }
}
