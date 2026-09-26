using System.Drawing;
using Cookbook.Core.Domain.RepositoryContracts;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Serilog;

namespace Cookbook.Core.Services;

public class RecipesGetterServiceChild : RecipesGetterService
{
    public RecipesGetterServiceChild(
        IRecipesRepository recipesRepository,
        ILogger<RecipesGetterService> logger,
        IDiagnosticContext diagnosticContext)
        : base(recipesRepository, logger, diagnosticContext)
    {
    }

    public override async Task<MemoryStream> GetRecipesExcel()
    {
        var memoryStream = new MemoryStream();
        ExcelPackage.License.SetNonCommercialPersonal("Pucdolf");
        using (var excelPackage = new ExcelPackage(memoryStream))
        {
            var worksheet = excelPackage.Workbook.Worksheets.Add("RecipesSheet");
            worksheet.Cells["B1"].Value = "Author Mail";
            worksheet.Cells["C1"].Value = "Published On";
            worksheet.Cells["D1"].Value = "Days Ago";

            using (var headerCells = worksheet.Cells["A1:C1"])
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
                    worksheet.Cells[row, 2].Value = recipe.AuthorMail;
                    if (recipe.PublishedOn.HasValue)
                        worksheet.Cells[row, 3].Value = recipe.PublishedOn;
                    worksheet.Cells[row, 4].Value = recipe.DaysSincePublished;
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