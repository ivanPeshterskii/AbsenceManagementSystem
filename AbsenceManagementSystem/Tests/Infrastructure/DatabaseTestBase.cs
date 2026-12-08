using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AbsenceManagementSystem.Tests.Infrastructure;

// Every test starts with its own database and deterministic records.
public abstract class DatabaseTestBase
{
    protected AbsenceDbContext Db = null!;
    protected static readonly DateTime Day = new(2025, 9, 15);
    protected const int MissingId = 9999;

    [SetUp]
    public async Task CreateDatabase()
    {
        var options = new DbContextOptionsBuilder<AbsenceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        Db = new AbsenceDbContext(options);
        Db.Groups.AddRange(
            new Group { Id = 1, Name = "Sunshine", AgeGroup = 4 },
            new Group { Id = 2, Name = "Rainbow", AgeGroup = 5 },
            new Group { Id = 3, Name = "Stars", AgeGroup = 6 });
        Db.Children.AddRange(
            new Child { Id = 1, FirstName = "Zara", LastName = "Ivanova", GroupId = 1 },
            new Child { Id = 2, FirstName = "Anna", LastName = "Petrova", GroupId = 1 },
            new Child { Id = 3, FirstName = "Anna", LastName = "Andreeva", GroupId = 2 },
            new Child { Id = 4, FirstName = "Anna", LastName = "Dimitrova", GroupId = 1 });
        Db.Teachers.AddRange(
            new Teacher { Id = 1, FirstName = "Zara", LastName = "Ivanova", GroupId = 1 },
            new Teacher { Id = 2, FirstName = "Anna", LastName = "Petrova", GroupId = 1 },
            new Teacher { Id = 3, FirstName = "Anna", LastName = "Andreeva", GroupId = 2 });
        Db.Absences.AddRange(
            new Absence { Id = 1, ChildId = 1, Date = Day, Type = AbsenceType.Unexcused },
            new Absence { Id = 2, ChildId = 2, Date = Day, Type = AbsenceType.Medical },
            new Absence { Id = 3, ChildId = 1, Date = Day.AddDays(1), Type = AbsenceType.Excused },
            new Absence { Id = 4, ChildId = 3, Date = Day, Type = AbsenceType.Excused },
            new Absence { Id = 5, ChildId = 4, Date = Day, Type = AbsenceType.Medical });
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
    }

    [TearDown]
    public async Task DisposeDatabase()
    {
        if (Db != null)
            await Db.DisposeAsync();
    }

    protected static void ThrowsMessage<T>(AsyncTestDelegate action, string message) where T : Exception
    {
        var exception = Assert.ThrowsAsync<T>(action);
        Assert.That(exception!.Message, Is.EqualTo(message));
    }
}
