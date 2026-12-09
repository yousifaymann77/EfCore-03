using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EfCore_03Assign.Migrations
{
    /// <inheritdoc />
    public partial class Enrollment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnrollementConfigurations_Courses_CourseId",
                table: "EnrollementConfigurations");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollementConfigurations_Student_StudentId",
                table: "EnrollementConfigurations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnrollementConfigurations",
                table: "EnrollementConfigurations");

            migrationBuilder.RenameTable(
                name: "EnrollementConfigurations",
                newName: "Enrollement");

            migrationBuilder.RenameIndex(
                name: "IX_EnrollementConfigurations_CourseId",
                table: "Enrollement",
                newName: "IX_Enrollement_CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Enrollement",
                table: "Enrollement",
                columns: new[] { "StudentId", "CourseId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollement_Courses_CourseId",
                table: "Enrollement",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollement_Student_StudentId",
                table: "Enrollement",
                column: "StudentId",
                principalTable: "Student",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollement_Courses_CourseId",
                table: "Enrollement");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollement_Student_StudentId",
                table: "Enrollement");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Enrollement",
                table: "Enrollement");

            migrationBuilder.RenameTable(
                name: "Enrollement",
                newName: "EnrollementConfigurations");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollement_CourseId",
                table: "EnrollementConfigurations",
                newName: "IX_EnrollementConfigurations_CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnrollementConfigurations",
                table: "EnrollementConfigurations",
                columns: new[] { "StudentId", "CourseId" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollementConfigurations_Courses_CourseId",
                table: "EnrollementConfigurations",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollementConfigurations_Student_StudentId",
                table: "EnrollementConfigurations",
                column: "StudentId",
                principalTable: "Student",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
