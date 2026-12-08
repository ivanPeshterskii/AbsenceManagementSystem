using AbsenceManagementSystem.Common;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace AbsenceManagementSystem.Tests.Common;

[TestFixture]
public class PaginationTests
{
    private static ViewDataDictionary NewViewData() =>
        new(new EmptyModelMetadataProvider(), new ModelStateDictionary());

    [Test]
    public void Apply_SecondPage_ReturnsCorrectItemsAndMetadata()
    {
        var data = NewViewData();
        var items = Enumerable.Range(1, 23).ToArray();
        var result = Pagination.Apply(items, null, 2, n => n.ToString(), data);
        Assert.That(result, Is.EqualTo(Enumerable.Range(11, 10)));
        Assert.That(data["Page"], Is.EqualTo(2));
        Assert.That(data["TotalPages"], Is.EqualTo(3));
        Assert.That(data["TotalCount"], Is.EqualTo(23));
    }

    [Test]
    public void Apply_Search_TrimsAndIgnoresCase()
    {
        var data = NewViewData();
        var result = Pagination.Apply(new[] { "Anna", "ANNA Maria", "Zara" }, " anna ", 1, x => x, data);
        Assert.That(result, Is.EqualTo(new[] { "Anna", "ANNA Maria" }));
        Assert.That(data["Search"], Is.EqualTo("anna"));
        Assert.That(data["TotalCount"], Is.EqualTo(2));
    }

    [TestCase(0, 1)]
    [TestCase(-10, 1)]
    [TestCase(99, 3)]
    public void Apply_PageOutOfRange_Clamps(int requested, int expected)
    {
        var data = NewViewData();
        var result = Pagination.Apply(Enumerable.Range(1, 23), " ", requested, n => n.ToString(), data);
        Assert.That(data["Page"], Is.EqualTo(expected));
        Assert.That(result.Count, Is.EqualTo(expected == 3 ? 3 : 10));
    }

    [Test]
    public void Apply_NoMatches_ReturnsEmptyFirstPage()
    {
        var data = NewViewData();
        var result = Pagination.Apply(new[] { "Anna" }, "Zara", 3, x => x, data);
        Assert.That(result, Is.Empty);
        Assert.That(data["TotalPages"], Is.EqualTo(1));
        Assert.That(data["Page"], Is.EqualTo(1));
        Assert.That(data["TotalCount"], Is.Zero);
    }
}
