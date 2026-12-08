using AbsenceManagementSystem.Tests.Infrastructure;

namespace AbsenceManagementSystem.Tests.Services;

[TestFixture]
public class AbsenceServiceTests : DatabaseTestBase
{
    private AbsenceService Service => new(Db);

    private static Absence Record(int id = 0, int childId = 1) => new()
    {
        Id = id, ChildId = childId, Date = Day.AddDays(3).AddHours(13),
        Type = AbsenceType.Medical, Note = "  Doctor visit  "
    };

    [Test]
    public async Task GetAll_ReturnsAllWithChildAndGroup_NewestFirst()
    {
        var list = (await Service.GetAllAsync()).ToArray();
        Assert.That(list.Length, Is.EqualTo(5));
        Assert.That(list[0].Id, Is.EqualTo(3));
        Assert.That(list.Select(a => a.Date), Is.Ordered.Descending);
        Assert.That(list[0].Child.Group.Name, Is.EqualTo("Sunshine"));
    }

    [Test]
    public async Task GetById_LoadsChildAndGroup()
    {
        var item = await Service.GetByIdAsync(2);
        Assert.That(item!.Child.FirstName, Is.EqualTo("Anna"));
        Assert.That(item.Child.Group.Name, Is.EqualTo("Sunshine"));
    }

    [Test]
    public async Task GetById_Missing_ReturnsNull() =>
        Assert.That(await Service.GetByIdAsync(MissingId), Is.Null);

    [Test]
    public async Task GetByChildId_FiltersAndSorts()
    {
        Assert.That((await Service.GetByChildIdAsync(1)).Select(a => a.Id), Is.EqualTo(new[] { 3, 1 }));
        Assert.That(await Service.GetByChildIdAsync(MissingId), Is.Empty);
    }

    [Test]
    public async Task GetByDate_UsesDayBoundariesAndOrdersByChild()
    {
        Assert.That((await Service.GetByDateAsync(Day.AddHours(15))).Select(a => a.Id),
            Is.EqualTo(new[] { 1, 2, 4, 5 }));
        Assert.That(await Service.GetByDateAsync(Day.AddDays(-1)), Is.Empty);
    }

    [Test]
    public async Task GetByGroupAndDate_FiltersAndSortsByName()
    {
        Assert.That((await Service.GetByGroupAndDateAsync(1, Day.AddHours(12))).Select(a => a.Id),
            Is.EqualTo(new[] { 5, 2, 1 }));
        Assert.That(await Service.GetByGroupAndDateAsync(3, Day), Is.Empty);
    }

    [Test]
    public async Task Add_ValidAbsence_NormalizesDateAndNote()
    {
        var item = Record();
        await Service.AddAsync(item);
        var saved = await Db.Absences.AsNoTracking().SingleAsync(a => a.Id == item.Id);
        Assert.That(saved.Date, Is.EqualTo(Day.AddDays(3)));
        Assert.That(saved.Note, Is.EqualTo("Doctor visit"));
        Assert.That(saved.Type, Is.EqualTo(AbsenceType.Medical));
        Assert.That(saved.ChildId, Is.EqualTo(1));
    }

    [Test]
    public void Add_Null_Throws() => Assert.ThrowsAsync<ArgumentNullException>(() => Service.AddAsync(null!));

    [Test]
    public void Add_MissingChild_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.AddAsync(Record(childId: MissingId)), ErrorMessage.ChildDoesNotExist);

    [Test]
    public void Add_DuplicateChildAndDay_Throws()
    {
        var item = Record();
        item.Date = Day.AddHours(12);
        ThrowsMessage<InvalidOperationException>(() => Service.AddAsync(item), "An absence already exists for this child and date.");
    }

    [Test]
    public void Add_InvalidType_Throws()
    {
        var item = Record();
        item.Type = (AbsenceType)99;
        ThrowsMessage<ArgumentException>(() => Service.AddAsync(item), ErrorMessage.InvalidAbsenceType);
    }

    [Test]
    public void Add_FutureDate_Throws()
    {
        var item = Record();
        item.Date = DateTime.Today.AddDays(1);
        Assert.ThrowsAsync<InvalidOperationException>(() => Service.AddAsync(item));
    }

    [Test]
    public async Task Update_ValidAbsence_PersistsAllChanges()
    {
        var item = Record(1, 2);
        await Service.UpdateAsync(item);
        var saved = await Db.Absences.AsNoTracking().SingleAsync(a => a.Id == 1);
        Assert.That(saved.Date, Is.EqualTo(Day.AddDays(3)));
        Assert.That(saved.Note, Is.EqualTo("Doctor visit"));
        Assert.That(saved.Type, Is.EqualTo(AbsenceType.Medical));
        Assert.That(saved.ChildId, Is.EqualTo(2));
    }

    [Test]
    public async Task Update_SameChildAndDay_IsAllowed()
    {
        var item = Record(1);
        item.Date = Day;
        await Service.UpdateAsync(item);
        Assert.That((await Db.Absences.FindAsync(1))!.Type, Is.EqualTo(AbsenceType.Medical));
    }

    [Test]
    public void Update_Null_Throws() => Assert.ThrowsAsync<ArgumentNullException>(() => Service.UpdateAsync(null!));

    [Test]
    public void Update_MissingAbsence_Throws() =>
        ThrowsMessage<KeyNotFoundException>(() => Service.UpdateAsync(Record(MissingId)), ErrorMessage.NotFoundAbsence);

    [Test]
    public void Update_MissingChild_Throws() =>
        ThrowsMessage<InvalidOperationException>(() => Service.UpdateAsync(Record(1, MissingId)), ErrorMessage.ChildDoesNotExist);

    [Test]
    public void Update_DuplicateChildAndDay_Throws()
    {
        var item = Record(1);
        item.Date = Day.AddDays(1);
        ThrowsMessage<InvalidOperationException>(() => Service.UpdateAsync(item), "An absence already exists for this child and date.");
    }

    [Test]
    public void Update_InvalidType_Throws()
    {
        var item = Record(1);
        item.Type = (AbsenceType)0;
        ThrowsMessage<ArgumentException>(() => Service.UpdateAsync(item), ErrorMessage.InvalidAbsenceType);
    }

    [Test]
    public void Update_TooLongNote_Throws()
    {
        var item = Record(1);
        item.Note = new string('x', 251);
        Assert.ThrowsAsync<InvalidOperationException>(() => Service.UpdateAsync(item));
    }

    [Test]
    public async Task Delete_ExistingAbsence_RemovesRecord()
    {
        Assert.That(await Service.DeleteAsync(1), Is.True);
        Assert.That(await Db.Absences.AnyAsync(a => a.Id == 1), Is.False);
    }

    [Test]
    public async Task Delete_MissingAbsence_ReturnsFalse() =>
        Assert.That(await Service.DeleteAsync(MissingId), Is.False);
}
