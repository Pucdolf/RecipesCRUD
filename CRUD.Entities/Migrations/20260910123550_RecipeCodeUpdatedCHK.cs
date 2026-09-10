using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRUD.Entities.Migrations
{
    /// <inheritdoc />
    public partial class RecipeCodeUpdatedCHK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CHK_RecipeCode",
                table: "Recipes",
                sql: "len([RecipeCode]) = 8");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CHK_RecipeCode",
                table: "Recipes");
        }
    }
}
