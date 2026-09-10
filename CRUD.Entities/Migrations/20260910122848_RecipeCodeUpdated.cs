using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRUD.Entities.Migrations
{
    /// <inheritdoc />
    public partial class RecipeCodeUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "RecipeCode",
                table: "Recipes",
                type: "varchar(8)",
                nullable: true,
                defaultValue: "ABC12345",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("0220d891-64bf-4bb2-b245-d5a26c9d8ca1"),
                column: "RecipeCode",
                value: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("071e18f7-0b4d-40d3-b757-f9bc316f21be"),
                column: "RecipeCode",
                value: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("1a0f0d74-3bca-4ce8-807a-97eb35b24278"),
                column: "RecipeCode",
                value: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("2dcb43c5-f430-4fbf-be1d-87c5db03acad"),
                column: "RecipeCode",
                value: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("38a33a07-de51-42f5-9f34-e297e1d6fc28"),
                column: "RecipeCode",
                value: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("5d07b9d7-b531-4eea-b4ba-6832e02a33ed"),
                column: "RecipeCode",
                value: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("5f6f9f20-c78b-4a05-9b07-e6cac0a6d30e"),
                column: "RecipeCode",
                value: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("6a434f6a-48de-42b5-90df-b284b85dc6af"),
                column: "RecipeCode",
                value: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("84d432e8-9e6b-4f86-9dce-2a56b507e7aa"),
                column: "RecipeCode",
                value: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("92ffa986-29e6-4837-a0d3-cf341c34f4c8"),
                column: "RecipeCode",
                value: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("b5455bde-b713-431d-8625-2edcad852f13"),
                column: "RecipeCode",
                value: "ABC12345");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "RecipeCode",
                table: "Recipes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(8)",
                oldNullable: true,
                oldDefaultValue: "ABC12345");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("0220d891-64bf-4bb2-b245-d5a26c9d8ca1"),
                column: "RecipeCode",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("071e18f7-0b4d-40d3-b757-f9bc316f21be"),
                column: "RecipeCode",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("1a0f0d74-3bca-4ce8-807a-97eb35b24278"),
                column: "RecipeCode",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("2dcb43c5-f430-4fbf-be1d-87c5db03acad"),
                column: "RecipeCode",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("38a33a07-de51-42f5-9f34-e297e1d6fc28"),
                column: "RecipeCode",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("5d07b9d7-b531-4eea-b4ba-6832e02a33ed"),
                column: "RecipeCode",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("5f6f9f20-c78b-4a05-9b07-e6cac0a6d30e"),
                column: "RecipeCode",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("6a434f6a-48de-42b5-90df-b284b85dc6af"),
                column: "RecipeCode",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("84d432e8-9e6b-4f86-9dce-2a56b507e7aa"),
                column: "RecipeCode",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("92ffa986-29e6-4837-a0d3-cf341c34f4c8"),
                column: "RecipeCode",
                value: null);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: new Guid("b5455bde-b713-431d-8625-2edcad852f13"),
                column: "RecipeCode",
                value: null);
        }
    }
}
