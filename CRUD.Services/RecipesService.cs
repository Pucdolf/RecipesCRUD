using System.Drawing;
using System.Globalization;
using CRUD.Entities;
using CRUD.Exceptions;
using CRUD.RepositoriesContracts;
using CRUD.Services.Helpers;
using CRUD.ServicesContracts;
using CRUD.ServicesContracts.DTO;
using CRUD.ServicesContracts.Enums;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Serilog;
using SerilogTimings;

namespace CRUD.Services;

/// <summary>
///     Implements IRecipesService business logic for manipulating Recipe entities, backed by AppDbContext
/// </summary>
public class RecipesService : IRecipesService
{
    private readonly IDiagnosticContext _diagnosticContext;
    private readonly ILogger<RecipesService> _logger;
    private readonly IRecipesRepository _recipesRepository;

    /// <summary>
    ///     Creates a new RecipeService using the given database context
    /// </summary>
    /// <param name="recipesRepository">Database context used to read and write Recipe entities</param>
    /// <param name="logger"></param>
    /// <param name="diagnosticContext"></param>
    public RecipesService(
        IRecipesRepository recipesRepository,
        ILogger<RecipesService> logger,
        IDiagnosticContext diagnosticContext)
    {
        _recipesRepository = recipesRepository;
        _logger = logger;
        _diagnosticContext = diagnosticContext;
    }

    /// <summary>
    ///     Adds a recipe object to the existing list of recipes
    /// </summary>
    /// <param name="recipeAddRequest">Recipe to add</param>
    /// <returns>Returns the same recipe details along with newly generated RecipeId</returns>
    public async Task<RecipeResponse?> AddRecipe(RecipeAddRequest? recipeAddRequest)
    {
        if (recipeAddRequest == null)
            throw new ArgumentNullException(nameof(recipeAddRequest), "Recipe cannot be null");

        ValidationHelper.ModelValidation(recipeAddRequest);

        var recipe = recipeAddRequest.ToRecipe();
        recipe.RecipeId = Guid.NewGuid();
        await _recipesRepository.AddRecipe(recipe);
        return recipe.ToRecipeResponse();
    }

    /// <summary>
    ///     Returns all existing recipes
    /// </summary>
    /// <returns>Returns a list of objects of RecipeResponse type</returns>
    public async Task<List<RecipeResponse>?> GetAllRecipes()
    {
        _logger.LogInformation("{ServiceName}.{MethodName} method",
            nameof(RecipesService),
            nameof(GetAllRecipes));
        var recipes = await _recipesRepository.GetAllRecipes();
        return recipes.Select(r => r.ToRecipeResponse()).ToList();
    }

    /// <summary>
    ///     Returns Recipe object based on given id
    /// </summary>
    /// <param name="id">The id of the recipe being searched</param>
    /// <returns>RecipeResponse object with given id</returns>
    public async Task<RecipeResponse?> GetRecipeByRecipeId(Guid? id)
    {
        if (id == null) return null;

        var recipe = await _recipesRepository.GetRecipeById(id.Value);

        return recipe?.ToRecipeResponse();
    }

    /// <summary>
    ///     Returns all Recipe objects matching the given search field and search string
    /// </summary>
    /// <param name="searchBy">Search field to search</param>
    /// <param name="searchString">Search string to search</param>
    /// <returns>Returns all matching recipes based on the given search field and search string</returns>
    public async Task<List<RecipeResponse>?> GetFilteredRecipes(
        string searchBy, string? searchString)
    {
        List<Recipe> recipes;
        using (Operation.Time("Time for Filtered Recipes from Database"))
        {
            _logger.LogInformation("{ServiceName}.{MethodName} method",
                nameof(RecipesService),
                nameof(GetFilteredRecipes));

            recipes = searchBy switch
            {
                nameof(RecipeResponse.RecipeName) =>
                    await _recipesRepository.GetFilteredRecipes(recipe =>
                        recipe.RecipeName != null && recipe.RecipeName.Contains(searchString ?? "")),

                nameof(RecipeResponse.AuthorMail) =>
                    await _recipesRepository.GetFilteredRecipes(recipe =>
                        recipe.AuthorMail != null && recipe.AuthorMail.Contains(searchString ?? "")),

                nameof(RecipeResponse.PublishedOn) =>
                    await _recipesRepository.GetFilteredRecipes(recipe =>
                        recipe.PublishedOn == null ||
                        recipe.PublishedOn.Value.ToString("dd MM yyyy").Contains(
                            searchString ?? "")),

                nameof(RecipeResponse.Difficulty) =>
                    await _recipesRepository.GetFilteredRecipes(recipe =>
                        string.IsNullOrEmpty(recipe.Difficulty) ||
                        recipe.Difficulty.ToString().Contains(
                            searchString ?? "")),

                nameof(RecipeResponse.CountryId) =>
                    await _recipesRepository.GetFilteredRecipes(recipe =>
                        recipe.CountryId != null &&
                        recipe.CountryId.Value.ToString().Contains(
                            searchString ?? "")),

                nameof(RecipeResponse.Instructions) =>
                    await _recipesRepository.GetFilteredRecipes(recipe =>
                        string.IsNullOrEmpty(recipe.Instructions) ||
                        recipe.Instructions.Contains(
                            searchString ?? "")),

                _ => await _recipesRepository.GetAllRecipes()
            };
        }

        _diagnosticContext.Set("Recipes", recipes);

        return [.. recipes.Select(recipe => recipe.ToRecipeResponse())];
    }

    /// <summary>
    ///     Deletes recipe based on given id
    /// </summary>
    /// <param name="recipeId">The id of recipe to be deleted</param>
    /// <returns>True if deletion is successful, false if not</returns>
    public async Task<bool> DeleteRecipe(Guid? recipeId)
    {
        if (recipeId is null) throw new ArgumentNullException(nameof(recipeId));
        var recipe = await _recipesRepository.GetRecipeById(recipeId.Value);
        if (recipe == null) return false;
        await _recipesRepository.DeleteRecipeById(recipeId.Value);

        return true;
    }

    /// <summary>
    ///     Exports all recipes as a CSV file
    /// </summary>
    /// <returns>A MemoryStream containing the CSV representation of all recipes</returns>
    public async Task<MemoryStream> GetRecipesCSV()
    {
        var memoryStream = new MemoryStream();
        var streamWriter = new StreamWriter(memoryStream);
        var csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture);
        var csvWriter = new CsvWriter(streamWriter, csvConfiguration);

        csvWriter.WriteField(nameof(RecipeResponse.RecipeName));
        csvWriter.WriteField(nameof(RecipeResponse.AuthorMail));
        csvWriter.WriteField(nameof(RecipeResponse.PublishedOn));
        csvWriter.WriteField(nameof(RecipeResponse.DaysSincePublished));
        csvWriter.WriteField(nameof(RecipeResponse.Difficulty));
        csvWriter.WriteField(nameof(RecipeResponse.CountryName));
        csvWriter.WriteField(nameof(RecipeResponse.Instructions));
        csvWriter.WriteField(nameof(RecipeResponse.IsVegetarian));
        await csvWriter.NextRecordAsync();

        var recipes = await GetAllRecipes();

        if (recipes != null)
            foreach (var recipeResponse in recipes)
            {
                csvWriter.WriteField(recipeResponse.RecipeName);
                csvWriter.WriteField(recipeResponse.AuthorMail);
                csvWriter.WriteField(recipeResponse.PublishedOn != null
                    ? recipeResponse.PublishedOn.Value.ToString("yyyy-MM-dd")
                    : "");
                csvWriter.WriteField(recipeResponse.DaysSincePublished);
                csvWriter.WriteField(recipeResponse.Difficulty);
                csvWriter.WriteField(recipeResponse.CountryName);
                csvWriter.WriteField(recipeResponse.Instructions);
                csvWriter.WriteField(recipeResponse.IsVegetarian);
                await csvWriter.NextRecordAsync();
                await csvWriter.FlushAsync();
            }

        memoryStream.Position = 0;
        return memoryStream;
    }

    /// <summary>
    ///     Exports all recipes as an Excel (.xlsx) file
    /// </summary>
    /// <returns>A MemoryStream containing the Excel representation of all recipes</returns>
    public async Task<MemoryStream> GetRecipesExcel()
    {
        var memoryStream = new MemoryStream();
        ExcelPackage.License.SetNonCommercialPersonal("Pucdolf");
        using (var excelPackage = new ExcelPackage(memoryStream))
        {
            var worksheet = excelPackage.Workbook.Worksheets.Add("RecipesSheet");
            worksheet.Cells["A1"].Value = "Recipe Name";
            worksheet.Cells["B1"].Value = "Author Mail";
            worksheet.Cells["C1"].Value = "Published On";
            worksheet.Cells["D1"].Value = "Days Ago";
            worksheet.Cells["E1"].Value = "Difficulty";
            worksheet.Cells["F1"].Value = "Country Name";
            worksheet.Cells["G1"].Value = "Instructions";
            worksheet.Cells["H1"].Value = "Vegan";

            using (var headerCells = worksheet.Cells["A1:H1"])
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

    /// <summary>
    ///     Updates Recipe data based on given id
    /// </summary>
    /// <param name="recipeUpdateRequest">The updated recipe data, including the id of the recipe to update</param>
    /// <returns>Returns updated recipe as RecipeResponse type</returns>
    public async Task<RecipeResponse?> UpdateRecipe(RecipeUpdateRequest? recipeUpdateRequest)
    {
        if (recipeUpdateRequest == null) throw new ArgumentNullException(nameof(recipeUpdateRequest));

        ValidationHelper.ModelValidation(recipeUpdateRequest);

        var recipe = await _recipesRepository.GetRecipeById(recipeUpdateRequest.RecipeId);

        if (recipe == null) throw new InvalidRecipeIdException("Given recipe id doesn't exist");

        recipe.RecipeName = recipeUpdateRequest.RecipeName;
        recipe.AuthorMail = recipeUpdateRequest.AuthorMail;
        recipe.CountryId = recipeUpdateRequest.CountryId;
        recipe.Difficulty = recipeUpdateRequest.Difficulty.ToString();
        recipe.Instructions = recipeUpdateRequest.Instructions;
        recipe.IsVegetarian = recipeUpdateRequest.IsVegetarian;
        recipe.PublishedOn = recipeUpdateRequest.PublishedOn;
        await _recipesRepository.UpdateRecipe(recipe);
        return recipe.ToRecipeResponse();
    }

    /// <summary>
    ///     Returns sorted list of Recipes based on given arguments
    /// </summary>
    /// <param name="allRecipes">List of recipes to sort</param>
    /// <param name="sortBy">Name of the RecipeResponse property to sort by</param>
    /// <param name="sortOrder">Ascending or descending sort order</param>
    /// <returns>Returns list of RecipeResponses sorted based on sortBy and sortOrder</returns>
    public async Task<List<RecipeResponse>?> GetSortedRecipes(
        List<RecipeResponse> allRecipes,
        string sortBy,
        SortOrderOptions sortOrder)
    {
        _logger.LogInformation("{ServiceName}.{MethodName} method",
            nameof(RecipesService),
            nameof(GetSortedRecipes));
        Func<RecipeResponse, IComparable?>? keySelector = sortBy switch
        {
            nameof(RecipeResponse.RecipeName) => recipe => recipe.RecipeName,
            nameof(RecipeResponse.AuthorMail) => recipe => recipe.AuthorMail,
            nameof(RecipeResponse.PublishedOn) => recipe => recipe.PublishedOn,
            nameof(RecipeResponse.Difficulty) => recipe => recipe.Difficulty,
            nameof(RecipeResponse.CountryName) => recipe => recipe.CountryName,
            nameof(RecipeResponse.Instructions) => recipe => recipe.Instructions,
            nameof(RecipeResponse.IsVegetarian) => recipe => recipe.IsVegetarian,
            _ => null
        };

        if (keySelector is null) return allRecipes;

        var sortedRecipes = sortOrder == SortOrderOptions.Desc
            ? allRecipes.OrderByDescending(keySelector)
            : allRecipes.OrderBy(keySelector);

        return [.. sortedRecipes];
    }
}