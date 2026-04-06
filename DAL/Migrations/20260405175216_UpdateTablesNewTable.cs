using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTablesNewTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourseScheduleId",
                table: "StudyGroups",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CourseScheduleId",
                table: "Enrollments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "SelectedDate",
                table: "Enrollments",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "SelectedHour",
                table: "Enrollments",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SelectedTeacherId",
                table: "Enrollments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CourseSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Duration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvailableDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TypeOfGroup = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DayType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseSchedules_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudyGroups_CourseScheduleId",
                table: "StudyGroups",
                column: "CourseScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CourseScheduleId",
                table: "Enrollments",
                column: "CourseScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSchedules_CourseId",
                table: "CourseSchedules",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_CourseSchedules_CourseScheduleId",
                table: "Enrollments",
                column: "CourseScheduleId",
                principalTable: "CourseSchedules",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudyGroups_CourseSchedules_CourseScheduleId",
                table: "StudyGroups",
                column: "CourseScheduleId",
                principalTable: "CourseSchedules",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_CourseSchedules_CourseScheduleId",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_StudyGroups_CourseSchedules_CourseScheduleId",
                table: "StudyGroups");

            migrationBuilder.DropTable(
                name: "CourseSchedules");

            migrationBuilder.DropIndex(
                name: "IX_StudyGroups_CourseScheduleId",
                table: "StudyGroups");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_CourseScheduleId",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "CourseScheduleId",
                table: "StudyGroups");

            migrationBuilder.DropColumn(
                name: "CourseScheduleId",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "SelectedDate",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "SelectedHour",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "SelectedTeacherId",
                table: "Enrollments");
        }
    }
}
