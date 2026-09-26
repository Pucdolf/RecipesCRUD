using Cookbook.Core.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.UI.Controllers;

[Controller]
[Route("[controller]/[action]")]
public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult Register(RegisterDTO registerRequest)
    {
        return RedirectToAction(nameof(RecipesController.Index), "Recipes");
    }
}
// [HttpGet]
// public IActionResult Login()
// {
// }
//
// [HttpPost]
// public IActionResult Login()
// {
// }