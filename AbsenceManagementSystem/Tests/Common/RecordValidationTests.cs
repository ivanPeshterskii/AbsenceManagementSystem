using AbsenceManagementSystem.Common;
using AbsenceManagementSystem.Common.Attributes;

namespace AbsenceManagementSystem.Tests.Common;

[TestFixture]
public class RecordValidationTests
{
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    [TestCase(" A ")]
    [TestCase("123456")]
    public void ValidateName_Invalid_Throws(string? name) =>
        Assert.Throws<InvalidOperationException>(() => RecordValidation.ValidateName(name, 2, 5));

    [TestCase("AB")]
    [TestCase("ABCDE")]
    [TestCase("  Maria  ")]
    public void ValidateName_Valid_DoesNotThrow(string name) =>
        Assert.DoesNotThrow(() => RecordValidation.ValidateName(name, 2, 5));

    [TestCase(2)]
    [TestCase(7)]
    public void ValidateAge_Invalid_Throws(int age) =>
        Assert.Throws<InvalidOperationException>(() => RecordValidation.ValidateAge(age));

    [TestCase(3)]
    [TestCase(4)]
    [TestCase(6)]
    public void ValidateAge_Valid_DoesNotThrow(int age) =>
        Assert.DoesNotThrow(() => RecordValidation.ValidateAge(age));

    [Test]
    public void ValidateAbsence_NormalizesDateAndNote()
    {
        var item = new Absence { Date = new DateTime(2025, 9, 15, 18, 0, 0), Note = "  medical  " };
        RecordValidation.ValidateAbsence(item);
        Assert.That(item.Date, Is.EqualTo(new DateTime(2025, 9, 15)));
        Assert.That(item.Note, Is.EqualTo("medical"));
    }

    [Test]
    public void ValidateAbsence_DefaultDate_Throws() =>
        Assert.Throws<InvalidOperationException>(() => RecordValidation.ValidateAbsence(new Absence()));

    [Test]
    public void ValidateAbsence_FutureDate_Throws() =>
        Assert.Throws<InvalidOperationException>(() => RecordValidation.ValidateAbsence(new Absence { Date = DateTime.Today.AddDays(1) }));

    [TestCase(250, true)]
    [TestCase(251, false)]
    public void ValidateAbsence_NoteLengthBoundary(int length, bool valid)
    {
        var item = new Absence { Date = DateTime.Today, Note = new string('x', length) };
        if (valid) Assert.DoesNotThrow(() => RecordValidation.ValidateAbsence(item));
        else Assert.Throws<InvalidOperationException>(() => RecordValidation.ValidateAbsence(item));
    }

    [Test]
    public void ValidateAbsence_NullNote_IsAllowed() =>
        Assert.DoesNotThrow(() => RecordValidation.ValidateAbsence(new Absence { Date = DateTime.Today }));

    [TestCase(null, true)]
    [TestCase(1, true)]
    [TestCase(0, false)]
    [TestCase(-1, false)]
    [TestCase("1", false)]
    public void NotNegativeNumber_ValidatesPositiveIntegers(object? value, bool expected) =>
        Assert.That(new NotNegativeNumber().IsValid(value), Is.EqualTo(expected));
}
