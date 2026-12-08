using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbsenceManagementSystem.Migrations
{
    public partial class AddRecordConstraints : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM [Absences] GROUP BY [ChildId], CONVERT(date, [Date]) HAVING COUNT(*) > 1)
                    THROW 51000, 'Resolve duplicate child/day absences before applying this migration.', 1;
                UPDATE [Absences] SET [Date] = CONVERT(date, [Date]);
            ");
            migrationBuilder.DropIndex(
                name: "IX_Absences_ChildId",
                table: "Absences");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_Name",
                table: "Groups",
                column: "Name",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Groups_AgeGroup",
                table: "Groups",
                sql: "[AgeGroup] BETWEEN 3 AND 6");

            migrationBuilder.CreateIndex(
                name: "IX_Absences_ChildId_Date",
                table: "Absences",
                columns: new[] { "ChildId", "Date" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Absences_Type",
                table: "Absences",
                sql: "[Type] BETWEEN 1 AND 3");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Groups_Name",
                table: "Groups");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Groups_AgeGroup",
                table: "Groups");

            migrationBuilder.DropIndex(
                name: "IX_Absences_ChildId_Date",
                table: "Absences");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Absences_Type",
                table: "Absences");

            migrationBuilder.CreateIndex(
                name: "IX_Absences_ChildId",
                table: "Absences",
                column: "ChildId");
        }
    }
}
