using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dalleni.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeperatedtableForMarkAnswerIsSuccessed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Votes_Questions_QuestionId1",
                table: "Votes");

            migrationBuilder.DropIndex(
                name: "IX_Votes_QuestionId1",
                table: "Votes");

            migrationBuilder.DropColumn(
                name: "QuestionId1",
                table: "Votes");

            migrationBuilder.AddColumn<int>(
                name: "UnsuccessCount",
                table: "Answers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SuccessedAnswers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AnswerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsSuccessed = table.Column<bool>(type: "bit", nullable: false),
                    UserId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AnswerId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuccessedAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SuccessedAnswers_Answers_AnswerId",
                        column: x => x.AnswerId,
                        principalTable: "Answers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SuccessedAnswers_Answers_AnswerId1",
                        column: x => x.AnswerId1,
                        principalTable: "Answers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SuccessedAnswers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_SuccessedAnswers_AspNetUsers_UserId1",
                        column: x => x.UserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SuccessedAnswers_AnswerId",
                table: "SuccessedAnswers",
                column: "AnswerId");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SuccessedAnswers");

            migrationBuilder.DropColumn(
                name: "UnsuccessCount",
                table: "Answers");

            migrationBuilder.AddColumn<Guid>(
                name: "QuestionId1",
                table: "Votes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Votes_QuestionId1",
                table: "Votes",
                column: "QuestionId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Votes_Questions_QuestionId1",
                table: "Votes",
                column: "QuestionId1",
                principalTable: "Questions",
                principalColumn: "Id");
        }
    }
}
