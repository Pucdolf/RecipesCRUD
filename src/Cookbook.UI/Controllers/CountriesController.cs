using Cookbook.Core.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.UI.Controllers;

/// <summary>
///     MVC controller handling the Countries Excel upload page
/// </summary>
[Route("[controller]")]
[Authorize]
public class CountriesController : Controller
{
    private readonly ICountriesService _countriesService;

    /// <summary>
    ///     Creates a new CountriesController using the given service
    /// </summary>
    /// <param name="countriesService">Service used to read and write countries</param>
    public CountriesController(ICountriesService countriesService)
    {
        _countriesService = countriesService;
    }

    /// <summary>
    ///     Displays the Excel upload form
    /// </summary>
    /// <returns>The UploadFromExcel view</returns>
    [Route("[action]")]
    public IActionResult UploadFromExcel()
    {
        return View();
    }


    /// <summary>
    ///     Handles submission of the Excel upload form, inserting any new countries found in the file
    /// </summary>
    /// <param name="excelFile">The uploaded .xlsx file</param>
    /// <returns>The upload view with a success message or a validation error</returns>
    [HttpPost]
    [Route("[action]")]
    public async Task<IActionResult> UploadFromExcel(IFormFile excelFile)
    {
        if (excelFile == null || excelFile.Length == 0)
        {
            ViewBag.ErrorMessage = "Please select an xlsx file";
            return View();
        }

        if (!Path.GetExtension(excelFile.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            ViewBag.ErrorMessage = "Unsupported file type. 'xlsx' is expected";
            return View();
        }

        var countriesInserted = await _countriesService.UploadCountriesFromExcelFile(excelFile);
        ViewBag.Message = $"{countriesInserted} Countries uploaded";
        return View();
    }
}