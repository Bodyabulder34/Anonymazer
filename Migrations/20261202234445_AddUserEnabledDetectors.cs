using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anonymazer.Migrations
{
    /// <inheritdoc />
    public partial class AddUserEnabledDetectors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EnabledDetectors",
                table: "Users",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'[\"EMAIL\",\"PHONE\",\"PASSPORT\",\"SNILS\",\"INN\",\"FULL_NAME\",\"BANK_CARD\"]'::jsonb");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnabledDetectors",
                table: "Users");
        }
    }
}
