using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRUD.Entities.Migrations
{
    /// <inheritdoc />
    public partial class InsertRecipe_StoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            string sp_InsertRecipes = @"
                   CREATE PROCEDURE [dbo].[InsertRecipe]
                   (@AuthorMail nvarchar(40), @CountryId uniqueidentifier,@Difficulty nvarchar(10),
                   @Instructions nvarchar(500), @IsVegetarian bit, @PublishedOn datetime2,
                   @RecipeId uniqueidentifier, @RecipeName nvarchar(40) )  
                   AS BEGIN
                        INSERT INTO [dbo].[Recipes](AuthorMail, CountryId, Difficulty,
                        Instructions, IsVegetarian, PublishedOn, RecipeId, RecipeName) 
                        VALUES(@AuthorMail, @CountryId, @Difficulty, @Instructions,
                        @IsVegetarian ,@PublishedOn, @RecipeId, @RecipeName) 
                   END";
            migrationBuilder.Sql(sp_InsertRecipes);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            string sp_InsertRecipes = @"
                   DROP PROCEDURE [dbo].[InsertRecipe]";
            migrationBuilder.Sql(sp_InsertRecipes);
        }
    }
}
