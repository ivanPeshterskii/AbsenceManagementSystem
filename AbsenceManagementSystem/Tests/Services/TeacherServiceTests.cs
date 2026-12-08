using AbsenceManagementSystem.Tests.Infrastructure;

namespace AbsenceManagementSystem.Tests.Services;

[TestFixture]
public class TeacherServiceTests : DatabaseTestBase
{
    private TeacherService Service => new(Db);

    private static Teacher TeacherRecord(int id = 0, int groupId = 1) =>
        new() { Id = id, FirstName = "  Maria  ", LastName = "  Georgieva  ", GroupId = groupId };

    [Test]
    public async Task GetAll_ReturnsSortedTeachersWithGroups()
    {
        var list = (await Service.GetAllAsync()).ToArray();
        Assert.That(list.Select(t => t.Id), Is.EqualTo(new[] { 3, 2, 1 }));
        Assert.That(list[0].Group.Name, Is.EqualTo("Rainbow"));
    }

    [Test]
    public async Task GetByGroupId_FiltersAndSorts()
    {
        Assert.That((await Service.GetByGroupIdAsync(1)).Select(t => t.Id), Is.EqualTo(new[] { 2, 1 }));
        Assert.That(await Service.GetByGroupIdAsync(MissingId), Is.Empty);
    }

    [Test]
    public async Task GetById_ReturnsTeacherWithGroup()
    {
        var teacher = await Service.GetByIdAsync(1);
        Assert.That(teacher!.FirstName, Is.EqualTo("Zara"));
        Assert.That(teacher.Group.Name, Is.EqualTo("Sunshine"));
    }

    [Test]
    public async Task GetById_MissingTeacher_ReturnsNull() =>
        Assert.That(await Service.GetByIdAsync(MissingId), Is.Null);

    [Test]
    public async Task Add_ValidTeacher_TrimsAndPersists()
    {
        var teacher = TeacherRecord();
        await Service.AddAsync(teacher);
        var saved = await Db.Teachers.AsNoTracking().SingleAsync(t => t.Id == teacher.Id);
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
        var teacher = TeacherRecord();
        teacher.FirstName = first;
        teacher.LastName = last;
        Assert.ThrowsAsync<InvalidOperationException>(() => Service.AddAsync(teacher));
    }

    [Test]
    public void Add_MissingGroup_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.AddAsync(TeacherRecord(groupId: MissingId)), ErrorMessage.GroupWithThisNameDoesNotExist);

    [Test]
    public async Task Update_ValidTeacher_PersistsChanges()
    {
        await Service.UpdateAsync(TeacherRecord(1, 2));
        var saved = await Db.Teachers.AsNoTracking().SingleAsync(t => t.Id == 1);
        Assert.That(saved.FirstName, Is.EqualTo("Maria"));
        Assert.That(saved.LastName, Is.EqualTo("Georgieva"));
        Assert.That(saved.GroupId, Is.EqualTo(2));
    }

    [Test]
    public void Update_Null_Throws() => Assert.ThrowsAsync<ArgumentNullException>(() => Service.UpdateAsync(null!));

    [Test]
    public void Update_InvalidName_Throws()
    {
        var teacher = TeacherRecord(1);
        teacher.FirstName = " ";
        Assert.ThrowsAsync<InvalidOperationException>(() => Service.UpdateAsync(teacher));
    }

    [Test]
    public void Update_MissingTeacher_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.UpdateAsync(TeacherRecord(MissingId)), ErrorMessage.TeacherDoesNotExist);

    [Test]
    public void Update_MissingGroup_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.UpdateAsync(TeacherRecord(1, MissingId)), ErrorMessage.GroupDoesNotExist);

    [Test]
    public async Task Delete_ExistingTeacher_RemovesRecord()
    {
        Assert.That(await Service.DeleteAsync(1), Is.True);
        Assert.That(await Db.Teachers.AnyAsync(t => t.Id == 1), Is.False);
    }

    [Test]
    public void Delete_MissingTeacher_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.DeleteAsync(MissingId), ErrorMessage.TeacherWithThisIdDoesNotExist);
}
