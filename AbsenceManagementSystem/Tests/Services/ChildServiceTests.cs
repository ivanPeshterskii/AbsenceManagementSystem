using AbsenceManagementSystem.Tests.Infrastructure;

namespace AbsenceManagementSystem.Tests.Services;

[TestFixture]
public class ChildServiceTests : DatabaseTestBase
{
    private ChildService Service => new(Db);

    private static Child ChildRecord(int id = 0, int groupId = 1) =>
        new() { Id = id, FirstName = "  Maria  ", LastName = "  Georgieva ", GroupId = groupId };

    [Test]
    public async Task GetAll_ReturnsSortedChildrenWithGroups()
    {
        var children = (await Service.GetAllAsync()).ToArray();
        Assert.That(children.Select(c => c.Id), Is.EqualTo(new[] { 3, 4, 2, 1 }));
        Assert.That(children[0].Group.Name, Is.EqualTo("Rainbow"));
    }

    [Test]
    public async Task GetByGroupId_FiltersAndSorts()
    {
        Assert.That((await Service.GetByGroupIdAsync(1)).Select(c => c.Id), Is.EqualTo(new[] { 4, 2, 1 }));
        Assert.That(await Service.GetByGroupIdAsync(3), Is.Empty);
    }

    [Test]
    public void GetByGroupId_MissingGroup_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.GetByGroupIdAsync(MissingId), ErrorMessage.GroupDoesNotExist);

    [Test]
    public async Task GetById_LoadsGroupAndAbsences()
    {
        var child = await Service.GetByIdAsync(1);
        Assert.That(child!.Group.Name, Is.EqualTo("Sunshine"));
        Assert.That(child.Absences.Select(a => a.Id), Is.EquivalentTo(new[] { 1, 3 }));
    }

    [Test]
    public void GetById_MissingChild_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.GetByIdAsync(MissingId), ErrorMessage.ChildDoesNotExist);

    [Test]
    public async Task GetGroups_ReturnsSortedSelectItems()
    {
        var groups = (await Service.GetGroupsAsync()).ToArray();
        Assert.That(groups.Select(g => g.Text), Is.EqualTo(new[] { "Rainbow", "Stars", "Sunshine" }));
        Assert.That(groups.Select(g => g.Value), Is.EqualTo(new[] { "2", "3", "1" }));
    }

    [Test]
    public async Task Add_ValidChild_TrimsAndPersists()
    {
        var child = ChildRecord();
        await Service.AddAsync(child);
        var saved = await Db.Children.AsNoTracking().SingleAsync(c => c.Id == child.Id);
        Assert.That(saved.FirstName, Is.EqualTo("Maria"));
        Assert.That(saved.LastName, Is.EqualTo("Georgieva"));
        Assert.That(saved.GroupId, Is.EqualTo(1));
    }

    [Test]
    public void Add_Null_Throws() => Assert.ThrowsAsync<ArgumentNullException>(() => Service.AddAsync(null!));

    [TestCase("", "Valid")]
    [TestCase("Valid", "A")]
    public void Add_InvalidNames_Throws(string first, string last)
    {
        var child = ChildRecord();
        child.FirstName = first;
        child.LastName = last;
        Assert.ThrowsAsync<InvalidOperationException>(() => Service.AddAsync(child));
    }

    [Test]
    public void Add_MissingGroup_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.AddAsync(ChildRecord(groupId: MissingId)), ErrorMessage.GroupDoesNotExist);

    [Test]
    public void Add_DuplicateId_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.AddAsync(ChildRecord(1)), ErrorMessage.ChildAlreadyExist);

    [Test]
    public async Task Update_ValidChild_PersistsNamesAndGroup()
    {
        await Service.UpdateAsync(ChildRecord(1, 2));
        var saved = await Db.Children.AsNoTracking().SingleAsync(c => c.Id == 1);
        Assert.That(saved.FirstName, Is.EqualTo("Maria"));
        Assert.That(saved.LastName, Is.EqualTo("Georgieva"));
        Assert.That(saved.GroupId, Is.EqualTo(2));
    }

    [Test]
    public void Update_Null_Throws() => Assert.ThrowsAsync<ArgumentNullException>(() => Service.UpdateAsync(null!));

    [Test]
    public void Update_InvalidName_Throws()
    {
        var child = ChildRecord(1);
        child.LastName = " ";
        Assert.ThrowsAsync<InvalidOperationException>(() => Service.UpdateAsync(child));
    }

    [Test]
    public void Update_MissingChild_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.UpdateAsync(ChildRecord(MissingId)), ErrorMessage.ChildDoesNotExist);

    [Test]
    public void Update_MissingGroup_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.UpdateAsync(ChildRecord(1, MissingId)), ErrorMessage.GroupDoesNotExist);

    [Test]
    public async Task Delete_ExistingChild_RemovesRecord()
    {
        // A child without dependents isolates deletion from database cascade behaviour.
        var child = ChildRecord();
        await Service.AddAsync(child);
        Assert.That(await Service.DeleteAsync(child.Id), Is.True);
        Assert.That(await Db.Children.AnyAsync(c => c.Id == child.Id), Is.False);
    }

    [Test]
    public void Delete_MissingChild_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.DeleteAsync(MissingId), ErrorMessage.ChildDoesNotExist);
}
