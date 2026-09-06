using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRUD.Entities.Migrations
{
    /// <inheritdoc />
    public partial class GetRecipes_StoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            string sp_GetAllRecipes = @"
                   CREATE PROCEDURE [dbo].[GetAllRecipes]
                   AS BEGIN
                       SELECT RecipeId, RecipeName, AuthorMail, PublishedOn,
                       Difficulty, CountryId, Instructions, IsVegetarian FROM [dbo].[Recipes]
                   END";
            migrationBuilder.Sql(sp_GetAllRecipes);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            string sp_GetAllRecipes = @"
                   DROP PROCEDURE [dbo].[GetAllRecipes]";
            migrationBuilder.Sql(sp_GetAllRecipes);
        }
    }
}
