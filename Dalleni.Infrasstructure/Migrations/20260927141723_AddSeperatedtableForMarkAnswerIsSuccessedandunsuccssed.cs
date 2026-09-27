using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dalleni.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeperatedtableForMarkAnswerIsSuccessedandunsuccssed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SuccessedAnswers_AspNetUsers_UserId",
                table: "SuccessedAnswers");

            migrationBuilder.AddForeignKey(
                name: "FK_SuccessedAnswers_AspNetUsers_UserId",
                table: "SuccessedAnswers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SuccessedAnswers_AspNetUsers_UserId",
                table: "SuccessedAnswers");

            migrationBuilder.AddForeignKey(
                name: "FK_SuccessedAnswers_AspNetUsers_UserId",
                table: "SuccessedAnswers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
