using System.ComponentModel.DataAnnotations;
using AbsenceManagementSystem.DTOs.Absences;
using AbsenceManagementSystem.DTOs.Children;
using AbsenceManagementSystem.DTOs.Groups;
using AbsenceManagementSystem.DTOs.Teachers;

namespace AbsenceManagementSystem.Tests.Common;

[TestFixture]
public class DtoValidationTests
{
    private static List<ValidationResult> Errors(object dto)
    {
        var errors = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), errors, true);
        return errors;
    }

    [Test]
    public void GroupDto_Valid_IsAccepted() =>
        Assert.That(Errors(new CreateDto { Name = "Flowers", AgeGroup = 4 }), Is.Empty);

    [Test]
    public void GroupDto_InvalidAge_IsRejected() =>
        Assert.That(Errors(new CreateDto { Name = "Flowers", AgeGroup = 7 }).SelectMany(x => x.MemberNames), Does.Contain(nameof(CreateDto.AgeGroup)));

    [Test]
    public void ChildDto_EmptyNameAndMissingGroup_AreRejected() =>
        Assert.That(Errors(new ChildDto { FirstName = "", LastName = "Ivanova", GroupId = 0 }).SelectMany(x => x.MemberNames),
            Does.Contain(nameof(ChildDto.FirstName)).And.Contain(nameof(ChildDto.GroupId)));

    [Test]
    public void TeacherDto_InvalidNameAndGroup_AreRejected() =>
        Assert.That(Errors(new TeacherDto { FirstName = "A", LastName = "Ivanova", GroupId = 0 }).SelectMany(x => x.MemberNames),
            Does.Contain(nameof(TeacherDto.FirstName)).And.Contain(nameof(TeacherDto.GroupId)));

    [Test]
    public void AbsenceDto_Valid_IsAccepted() =>
        Assert.That(Errors(new AbsenceDto { ChildId = 1, Date = DateTime.Today, Type = AbsenceType.Medical }), Is.Empty);

    [Test]
    public void AbsenceDto_InvalidChildDateTypeAndNote_AreRejected() =>
        Assert.That(Errors(new AbsenceDto { ChildId = 0, Date = null, Type = (AbsenceType)99, Note = new string('x', 251) }).SelectMany(x => x.MemberNames),
            Is.EquivalentTo(new[] { nameof(AbsenceDto.ChildId), nameof(AbsenceDto.Date), nameof(AbsenceDto.Type), nameof(AbsenceDto.Note) }));
}
