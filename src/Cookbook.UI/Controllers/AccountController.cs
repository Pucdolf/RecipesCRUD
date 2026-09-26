using Cookbook.Core.Domain.IdentityEntities;
using Cookbook.Core.DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.UI.Controllers;

[Controller]
[Route("[controller]/[action]")]
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDTO registerDTO)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return View(registerDTO);
        }

        var user = new ApplicationUser
        {
            PersonName = registerDTO.PersonName,
            Email = registerDTO.Email,
            UserName = registerDTO.Email,
            PhoneNumber = registerDTO.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, registerDTO.Password);
        if (result.Succeeded) return RedirectToAction(nameof(RecipesController.Index), "Recipes");
        foreach (var error in result.Errors) ModelState.AddModelError("Register", error.Description);

        return View(registerDTO);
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