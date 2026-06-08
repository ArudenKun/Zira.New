using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zira.Migrations
{
    /// <inheritdoc />
    public partial class AddNavigationProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AppBooks_CreatorId",
                table: "AppBooks",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_AppBooks_LastModifierId",
                table: "AppBooks",
                column: "LastModifierId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppBooks_AbpUsers_CreatorId",
                table: "AppBooks",
                column: "CreatorId",
                principalTable: "AbpUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppBooks_AbpUsers_LastModifierId",
                table: "AppBooks",
                column: "LastModifierId",
                principalTable: "AbpUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppBooks_AbpUsers_CreatorId",
                table: "AppBooks");

            migrationBuilder.DropForeignKey(
                name: "FK_AppBooks_AbpUsers_LastModifierId",
                table: "AppBooks");

            migrationBuilder.DropIndex(
                name: "IX_AppBooks_CreatorId",
                table: "AppBooks");

            migrationBuilder.DropIndex(
                name: "IX_AppBooks_LastModifierId",
                table: "AppBooks");
        }
    }
}
