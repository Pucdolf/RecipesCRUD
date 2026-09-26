using System.Drawing;
using Cookbook.Core.DTO;
using Cookbook.Core.ServiceContracts;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace Cookbook.Core.Services;

public class RecipesGetterServiceWithFewExcelFields : IRecipesGetterService
{
    private readonly RecipesGetterService _recipesGetterService;

    public RecipesGetterServiceWithFewExcelFields(RecipesGetterService recipesGetterService)
    {
        _recipesGetterService = recipesGetterService;
    }

    public async Task<List<RecipeResponse>?> GetAllRecipes()
    {
        return await _recipesGetterService.GetAllRecipes();
    }

    public async Task<RecipeResponse?> GetRecipeByRecipeId(Guid? id)
    {
        return await _recipesGetterService.GetRecipeByRecipeId(id);
    }

    public async Task<List<RecipeResponse>?> GetFilteredRecipes(string searchBy, string? searchString)
    {
        return await _recipesGetterService.GetFilteredRecipes(searchBy, searchString);
    }

    public async Task<MemoryStream> GetRecipesCSV()
    {
        return await _recipesGetterService.GetRecipesCSV();
    }

    public async Task<MemoryStream> GetRecipesExcel()
    {
        var memoryStream = new MemoryStream();
        ExcelPackage.License.SetNonCommercialPersonal("Pucdolf");
        using (var excelPackage = new ExcelPackage(memoryStream))
        {
            var worksheet = excelPackage.Workbook.Worksheets.Add("RecipesSheet");
            worksheet.Cells["A1"].Value = "Recipe Name";
            worksheet.Cells["C1"].Value = "Difficulty";
            worksheet.Cells["D1"].Value = "Country Name";
            worksheet.Cells["E1"].Value = "Instructions";
            worksheet.Cells["F1"].Value = "Vegan";

            using (var headerCells = worksheet.Cells["A1:F1"])
            {
                headerCells.Style.Font.Bold = true;
                headerCells.Style.Fill.PatternType = ExcelFillStyle.Solid;
                headerCells.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
            }

            var row = 2;
            var recipes = await GetAllRecipes();

            if (recipes != null)
                foreach (var recipe in recipes)
                {
                    worksheet.Cells[row, 1].Value = recipe.RecipeName;
                    worksheet.Cells[row, 5].Value = recipe.Difficulty;
                    worksheet.Cells[row, 6].Value = recipe.CountryName;
                    worksheet.Cells[row, 7].Value = recipe.Instructions;
                    worksheet.Cells[row, 8].Value = string.Format(recipe.IsVegetarian.ToString()).ToLower();

                    row++;
                }

            worksheet.Cells[$"A1:H{row}"].AutoFitColumns();
            await excelPackage.SaveAsync();
        }

        memoryStream.Position = 0;
        return memoryStream;
    }
}