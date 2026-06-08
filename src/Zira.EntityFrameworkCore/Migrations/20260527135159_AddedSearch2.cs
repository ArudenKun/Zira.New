using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zira.Migrations
{
    /// <inheritdoc />
    public partial class AddedSearch2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AppBooks_Name",
                table: "AppBooks");

            migrationBuilder.CreateIndex(
                name: "IX_AppBooks_Name_Type",
                table: "AppBooks",
                columns: new[] { "Name", "Type" })
                .Annotation("Npgsql:IndexMethod", "GIN")
                .Annotation("Npgsql:TsVectorConfig", "english");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AppBooks_Name_Type",
                table: "AppBooks");

            migrationBuilder.CreateIndex(
                name: "IX_AppBooks_Name",
                table: "AppBooks",
                column: "Name")
                .Annotation("Npgsql:IndexMethod", "GIN")
                .Annotation("Npgsql:TsVectorConfig", "english");
        }
    }
}
