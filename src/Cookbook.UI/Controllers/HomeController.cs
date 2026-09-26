using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.UI.Controllers;

[Controller]
public class HomeController : Controller
{
    [Route("[action]")]
    public IActionResult Error(int? statusCode)
    {
        if (statusCode == StatusCodes.Status404NotFound)
            return View("NotFound");

        var exceptionHandlerPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionHandlerPathFeature != null)
            ViewBag.ErrorMessage = exceptionHandlerPathFeature.Error.Message;
        return View();
    }
}