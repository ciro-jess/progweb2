using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShop.Migrations
{
    /// <inheritdoc />
    public partial class DividiRepartiPreparazione : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RepartoPreparazione",
                table: "Prodotti",
                type: "TEXT",
                nullable: false,
                defaultValue: "Cucina");

            migrationBuilder.Sql(
                "UPDATE \"Prodotti\" SET \"RepartoPreparazione\" = 'Kebabberia' " +
                "WHERE lower(trim(\"Categoria\")) IN ('kebab', 'kebak', 'kebap') " +
                "OR lower(\"Nome\") LIKE '%kebab%' OR lower(\"Nome\") LIKE '%kebak%';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RepartoPreparazione",
                table: "Prodotti");
        }
    }
}
