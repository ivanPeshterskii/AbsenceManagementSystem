namespace AbsenceManagementSystem.Tests.Infrastructure;

[TestFixture]
public class SqlServerSchemaTests
{
    // SQL Server provider generates DDL locally. No server connection is opened.
    private static string GenerateSqlServerSchema()
    {
        var options = new DbContextOptionsBuilder<AbsenceDbContext>()
            .UseSqlServer("Server=localhost;Database=UnitTestSchemaOnly;Integrated Security=true;TrustServerCertificate=true")
            .Options;
        using var db = new AbsenceDbContext(options);
        return db.Database.GenerateCreateScript();
    }

    [Test]
    public void SqlServerSchema_DefinesCheckConstraints()
    {
        var sql = GenerateSqlServerSchema();
        Assert.That(sql, Does.Contain("CK_Groups_AgeGroup"));
        Assert.That(sql, Does.Contain("[AgeGroup] BETWEEN 3 AND 6"));
        Assert.That(sql, Does.Contain("CK_Absences_Type"));
        Assert.That(sql, Does.Contain("[Type] BETWEEN 1 AND 3"));
    }

    [Test]
    public void SqlServerSchema_DefinesUniqueIndexesAndForeignKeys()
    {
        var sql = GenerateSqlServerSchema();
        Assert.That(sql, Does.Contain("CREATE UNIQUE INDEX [IX_Groups_Name]"));
        Assert.That(sql, Does.Contain("CREATE UNIQUE INDEX [IX_Absences_ChildId_Date]"));
        Assert.That(sql, Does.Contain("FK_Absences_Children_ChildId"));
        Assert.That(sql, Does.Contain("FK_Children_Groups_GroupId"));
        Assert.That(sql, Does.Contain("FK_Teachers_Groups_GroupId"));
    }
}
