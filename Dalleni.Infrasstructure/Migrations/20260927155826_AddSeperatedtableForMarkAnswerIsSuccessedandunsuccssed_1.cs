using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dalleni.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeperatedtableForMarkAnswerIsSuccessedandunsuccssed_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SuccessedAnswers_Answers_AnswerId1",
                table: "SuccessedAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_SuccessedAnswers_AspNetUsers_UserId1",
                table: "SuccessedAnswers");

            migrationBuilder.DropIndex(
                name: "IX_SuccessedAnswers_AnswerId1",
                table: "SuccessedAnswers");

            migrationBuilder.DropIndex(
                name: "IX_SuccessedAnswers_UserId_AnswerId",
                table: "SuccessedAnswers");

            migrationBuilder.DropIndex(
                name: "IX_SuccessedAnswers_UserId1",
                table: "SuccessedAnswers");

            migrationBuilder.DropColumn(
                name: "AnswerId1",
                table: "SuccessedAnswers");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "SuccessedAnswers");

            migrationBuilder.CreateIndex(
                name: "IX_SuccessedAnswers_UserId_AnswerId",
                table: "SuccessedAnswers",
                columns: new[] { "UserId", "AnswerId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SuccessedAnswers_UserId_AnswerId",
                table: "SuccessedAnswers");

            migrationBuilder.AddColumn<Guid>(
                name: "AnswerId1",
                table: "SuccessedAnswers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                table: "SuccessedAnswers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_SuccessedAnswers_AnswerId1",
                table: "SuccessedAnswers",
                column: "AnswerId1");

            migrationBuilder.CreateIndex(
                name: "IX_SuccessedAnswers_UserId_AnswerId",
                table: "SuccessedAnswers",
                columns: new[] { "UserId", "AnswerId" });

            migrationBuilder.CreateIndex(
                name: "IX_SuccessedAnswers_UserId1",
                table: "SuccessedAnswers",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_SuccessedAnswers_Answers_AnswerId1",
                table: "SuccessedAnswers",
                column: "AnswerId1",
                principalTable: "Answers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SuccessedAnswers_AspNetUsers_UserId1",
                table: "SuccessedAnswers",
                column: "UserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
