using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITCourses.Data.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueConstraintToStudentsAndCourses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentsAndCourses_StudentID",
                table: "StudentsAndCourses");

            migrationBuilder.CreateIndex(
                name: "IX_StudentsAndCourses_StudentID_CourseID",
                table: "StudentsAndCourses",
                columns: new[] { "StudentID", "CourseID" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentsAndCourses_StudentID_CourseID",
                table: "StudentsAndCourses");

            migrationBuilder.CreateIndex(
                name: "IX_StudentsAndCourses_StudentID",
                table: "StudentsAndCourses",
                column: "StudentID");
        }
    }
}
