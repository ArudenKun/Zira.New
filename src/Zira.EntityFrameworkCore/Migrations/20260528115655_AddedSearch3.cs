using Microsoft.EntityFrameworkCore.Migrations;
using NpgsqlTypes;

#nullable disable

namespace Zira.Migrations
{
    /// <inheritdoc />
    public partial class AddedSearch3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AppBooks_Name_Type",
                table: "AppBooks");

            migrationBuilder.AddColumn<NpgsqlTsVector>(
                name: "SearchVector",
                table: "AppBooks",
                type: "tsvector",
                nullable: true)
                .Annotation("Npgsql:TsVectorConfig", "english")
                .Annotation("Npgsql:TsVectorProperties", new[] { "Name", "Price", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_AppBooks_SearchVector",
                table: "AppBooks",
                column: "SearchVector")
                .Annotation("Npgsql:IndexMethod", "GIN");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AppBooks_SearchVector",
                table: "AppBooks");

            migrationBuilder.DropColumn(
                name: "SearchVector",
                table: "AppBooks");

            migrationBuilder.CreateIndex(
                name: "IX_AppBooks_Name_Type",
                table: "AppBooks",
                columns: new[] { "Name", "Type" })
                .Annotation("Npgsql:IndexMethod", "GIN")
                .Annotation("Npgsql:TsVectorConfig", "english");
        }
    }
}
