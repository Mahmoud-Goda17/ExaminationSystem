using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Presistence.Data.MigrationsFile
{
    /// <inheritdoc />
    public partial class FixedStudentAnswer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_studentAnswers_StudentExams_StudentExamId1_StudentExamId2",
                table: "studentAnswers");

            migrationBuilder.DropIndex(
                name: "IX_studentAnswers_StudentExamId1_StudentExamId2",
                table: "studentAnswers");

            migrationBuilder.RenameColumn(
                name: "StudentExamId2",
                table: "studentAnswers",
                newName: "StudentID");

            migrationBuilder.RenameColumn(
                name: "StudentExamId1",
                table: "studentAnswers",
                newName: "ExamId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SubmitedAt",
                table: "StudentExams",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.CreateIndex(
                name: "IX_studentAnswers_StudentID_ExamId",
                table: "studentAnswers",
                columns: new[] { "StudentID", "ExamId" });

            migrationBuilder.AddForeignKey(
                name: "FK_studentAnswers_StudentExams_StudentID_ExamId",
                table: "studentAnswers",
                columns: new[] { "StudentID", "ExamId" },
                principalTable: "StudentExams",
                principalColumns: new[] { "StudentId", "ExamId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_studentAnswers_StudentExams_StudentID_ExamId",
                table: "studentAnswers");

            migrationBuilder.DropIndex(
                name: "IX_studentAnswers_StudentID_ExamId",
                table: "studentAnswers");

            migrationBuilder.RenameColumn(
                name: "StudentID",
                table: "studentAnswers",
                newName: "StudentExamId2");

            migrationBuilder.RenameColumn(
                name: "ExamId",
                table: "studentAnswers",
                newName: "StudentExamId1");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SubmitedAt",
                table: "StudentExams",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_studentAnswers_StudentExamId1_StudentExamId2",
                table: "studentAnswers",
                columns: new[] { "StudentExamId1", "StudentExamId2" });

            migrationBuilder.AddForeignKey(
                name: "FK_studentAnswers_StudentExams_StudentExamId1_StudentExamId2",
                table: "studentAnswers",
                columns: new[] { "StudentExamId1", "StudentExamId2" },
                principalTable: "StudentExams",
                principalColumns: new[] { "StudentId", "ExamId" });
        }
    }
}
