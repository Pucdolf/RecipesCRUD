using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cookbook.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.CountryId);
                });

            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecipeName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    AuthorMail = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    PublishedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Difficulty = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Instructions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsVegetarian = table.Column<bool>(type: "bit", nullable: false),
                    RecipeCode = table.Column<string>(type: "varchar(8)", nullable: true, defaultValue: "ABC12345")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.RecipeId);
                    table.CheckConstraint("CHK_RecipeCode", "len([RecipeCode]) = 8");
                    table.ForeignKey(
                        name: "FK_Recipes_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "CountryId");
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "CountryId", "CountryName" },
                values: new object[,]
                {
                    { new Guid("0782dabe-1292-449b-8dd2-63c6a075167a"), "Sweden" },
                    { new Guid("11f55a91-e378-444e-bcba-bd74abb2cc36"), "China" },
                    { new Guid("31a666ab-51f1-41d4-953f-a7d393d7c890"), "France" },
                    { new Guid("372fa25a-7600-4311-8911-96adf2037f08"), "Italy" },
                    { new Guid("3ebc6eaa-0c50-4d0b-94de-cceb115ce0f7"), "Greece" },
                    { new Guid("5a63f4ba-746d-46c6-bda1-a2d769c396f3"), "Netherlands" },
                    { new Guid("5e4a8bcd-40b7-42f3-847a-01470a2be224"), "United States" },
                    { new Guid("632d78c4-d4fd-446a-9a90-1a74577323a1"), "United Kingdom" },
                    { new Guid("6f826528-9f23-437e-b95b-a5842e870498"), "Switzerland" },
                    { new Guid("833b8910-6fb6-4164-827d-c79e195f1925"), "Portugal" },
                    { new Guid("88170655-9e74-4bd7-aa3a-824b9dd35f5a"), "Spain" },
                    { new Guid("89cda216-2575-42c8-9acc-5b07e7b45b34"), "Germany" },
                    { new Guid("9a45f014-2e42-45a5-a182-d18063601bf5"), "Japan" },
                    { new Guid("eb3005fc-fca9-4ffa-8a7b-95c315331930"), "Poland" },
                    { new Guid("eb3005fc-fca9-4ffa-8a7b-95c31533193d"), "Bulgaria" }
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "RecipeId", "AuthorMail", "CountryId", "Difficulty", "Instructions", "IsVegetarian", "PublishedOn", "RecipeName" },
                values: new object[,]
                {
                    { new Guid("0220d891-64bf-4bb2-b245-d5a26c9d8ca1"), "wei.zhang@example.cn", new Guid("11f55a91-e378-444e-bcba-bd74abb2cc36"), "Normal", "Stir-fry diced chicken with peanuts, dried chilies and scallions in a savory-sweet soy and vinegar sauce.", false, new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kung Pao Chicken" },
                    { new Guid("071e18f7-0b4d-40d3-b757-f9bc316f21be"), "marie.dubois@example.fr", new Guid("31a666ab-51f1-41d4-953f-a7d393d7c890"), "Expert", "Laminate butter into yeasted dough with several folds, shape into crescents, proof overnight, then bake until golden and flaky.", true, new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Croissant au Beurre" },
                    { new Guid("1a0f0d74-3bca-4ce8-807a-97eb35b24278"), "james.smith@example.co.uk", new Guid("632d78c4-d4fd-446a-9a90-1a74577323a1"), "Normal", "Batter cod fillets in a seasoned beer batter, deep fry until golden, and serve with twice-fried chips and mushy peas.", false, new DateTime(2023, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fish and Chips" },
                    { new Guid("2dcb43c5-f430-4fbf-be1d-87c5db03acad"), "carlos.garcia@example.es", new Guid("88170655-9e74-4bd7-aa3a-824b9dd35f5a"), "Hard", "Saute chicken and rabbit, add rice, saffron broth and green beans, then cook uncovered until the socarrat forms on the bottom.", false, new DateTime(2024, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paella Valenciana" },
                    { new Guid("38a33a07-de51-42f5-9f34-e297e1d6fc28"), "anna.kowalska@example.com", new Guid("eb3005fc-fca9-4ffa-8a7b-95c31533193d"), "Normal", "Boil potatoes, mash with farmer cheese, wrap in dough rounds, boil the pierogi until they float, then pan-fry with butter and onions.", true, new DateTime(2024, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pierogi Ruskie" },
                    { new Guid("5d07b9d7-b531-4eea-b4ba-6832e02a33ed"), "hans.mueller@example.de", new Guid("89cda216-2575-42c8-9acc-5b07e7b45b34"), "Easy", "Grill the bratwurst until browned, simmer sauerkraut with caraway seeds, and serve together with mustard and rye bread.", false, new DateTime(2023, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bratwurst mit Sauerkraut" },
                    { new Guid("5f6f9f20-c78b-4a05-9b07-e6cac0a6d30e"), "yuki.tanaka@example.jp", new Guid("9a45f014-2e42-45a5-a182-d18063601bf5"), "Expert", "Season cooked rice with vinegar, shape into small mounds, top each with a slice of fresh raw fish and a touch of wasabi.", false, new DateTime(2023, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sushi Nigiri" },
                    { new Guid("6a434f6a-48de-42b5-90df-b284b85dc6af"), "joao.silva@example.pt", new Guid("833b8910-6fb6-4164-827d-c79e195f1925"), "Normal", "Line tart tins with puff pastry, fill with egg custard, and bake at very high heat until the tops are caramelized and spotted.", true, new DateTime(2023, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pastel de Nata" },
                    { new Guid("84d432e8-9e6b-4f86-9dce-2a56b507e7aa"), "giulia.rossi@example.it", new Guid("372fa25a-7600-4311-8911-96adf2037f08"), "Normal", "Stretch the pizza dough, top with tomato sauce, fresh mozzarella and basil, and bake in a very hot oven until the crust blisters.", true, new DateTime(2023, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Margherita Pizza" },
                    { new Guid("92ffa986-29e6-4837-a0d3-cf341c34f4c8"), "sanne.devries@example.nl", new Guid("5a63f4ba-746d-46c6-bda1-a2d769c396f3"), "Hard", "Bake thin waffle discs in a special iron, split while hot, and sandwich with a warm caramel syrup filling.", true, new DateTime(2024, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stroopwafel" },
                    { new Guid("b5455bde-b713-431d-8625-2edcad852f13"), "eleni.papadopoulos@example.gr", new Guid("3ebc6eaa-0c50-4d0b-94de-cceb115ce0f7"), "Hard", "Layer fried eggplant with a spiced ground lamb sauce, top with bechamel, and bake until golden and set.", false, new DateTime(2024, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Moussaka" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_CountryId",
                table: "Recipes",
                column: "CountryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "Countries");
        }
    }
}
