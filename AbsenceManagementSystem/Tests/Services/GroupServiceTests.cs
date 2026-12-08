using AbsenceManagementSystem.DTOs.Groups;
using AbsenceManagementSystem.Tests.Infrastructure;

namespace AbsenceManagementSystem.Tests.Services;

[TestFixture]
public class GroupServiceTests : DatabaseTestBase
{
    private GroupService Service => new(Db);

    [Test]
    public async Task GetAll_ReturnsSortedGroupsWithChildrenAndTeachers()
    {
        var groups = (await Service.GetAllAsync()).ToList();
        Assert.That(groups.Select(g => g.Name), Is.EqualTo(new[] { "Rainbow", "Stars", "Sunshine" }));
        var sunshine = groups.Single(g => g.Id == 1);
        Assert.That(sunshine.Children.Count, Is.EqualTo(3));
        Assert.That(sunshine.Teachers.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task GetById_LoadsRelatedRecords()
    {
        var group = await Service.GetByIdAsync(1);
        Assert.That(group, Is.Not.Null);
        Assert.That(group!.Children.Single(c => c.Id == 1).Absences.Count, Is.EqualTo(2));
        Assert.That(group.Teachers.Count, Is.EqualTo(2));
    }

    [Test]
    public void GetById_MissingGroup_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.GetByIdAsync(MissingId), ErrorMessage.GroupDoesNotExist);

    [Test]
    public async Task Add_ValidGroup_TrimsAndPersists()
    {
        await Service.AddAsync(new CreateDto { Name = "  Flowers  ", AgeGroup = 3 });
        var group = await Db.Groups.AsNoTracking().SingleAsync(g => g.Name == "Flowers");
        Assert.That(group.AgeGroup, Is.EqualTo(3));
    }

    [Test]
    public void Add_Null_Throws() => Assert.ThrowsAsync<ArgumentNullException>(() => Service.AddAsync(null!));

    [TestCase("", 4)]
    [TestCase("AB", 4)]
    [TestCase("Valid", 2)]
    [TestCase("Valid", 7)]
    public void Add_InvalidData_Throws(string name, int age) =>
        Assert.ThrowsAsync<InvalidOperationException>(() => Service.AddAsync(new CreateDto { Name = name, AgeGroup = age }));

    [Test]
    public void Add_DuplicateName_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.AddAsync(new CreateDto { Name = " Sunshine ", AgeGroup = 4 }), ErrorMessage.GroupWithThisNameAlreadyExists);

    [Test]
    public async Task Update_ValidGroup_PersistsChanges()
    {
        await Service.UpdateAsync(new UpdateDto { Id = 1, Name = "  Flowers  ", AgeGroup = 6 });
        var group = await Db.Groups.AsNoTracking().SingleAsync(g => g.Id == 1);
        Assert.That(group.Name, Is.EqualTo("Flowers"));
        Assert.That(group.AgeGroup, Is.EqualTo(6));
    }

    [Test]
    public async Task Update_SameName_IsAllowed()
    {
        await Service.UpdateAsync(new UpdateDto { Id = 1, Name = "Sunshine", AgeGroup = 5 });
        Assert.That((await Db.Groups.FindAsync(1))!.AgeGroup, Is.EqualTo(5));
    }

    [Test]
    public void Update_Null_Throws() => Assert.ThrowsAsync<ArgumentNullException>(() => Service.UpdateAsync(null!));

    [TestCase("", 4)]
    [TestCase("Valid", 7)]
    public void Update_InvalidData_Throws(string name, int age) =>
        Assert.ThrowsAsync<InvalidOperationException>(() => Service.UpdateAsync(new UpdateDto { Id = 1, Name = name, AgeGroup = age }));

    [Test]
    public void Update_MissingGroup_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.UpdateAsync(new UpdateDto { Id = MissingId, Name = "Flowers", AgeGroup = 4 }), ErrorMessage.GroupDoesNotExist);

    [Test]
    public void Update_DuplicateName_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.UpdateAsync(new UpdateDto { Id = 1, Name = "Rainbow", AgeGroup = 4 }), ErrorMessage.GroupWithThisNameAlreadyExists);

    [Test]
    public async Task Delete_ExistingGroup_RemovesRecord()
    {
        Assert.That(await Service.DeleteAsync(3), Is.True);
        Assert.That(await Db.Groups.AnyAsync(g => g.Id == 3), Is.False);
    }

    [Test]
    public void Delete_MissingGroup_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.DeleteAsync(MissingId), ErrorMessage.GroupDoesNotExist);
}
