using Cookbook.Core.Domain.IdentityEntities;
using Cookbook.Core.DTO;
using Cookbook.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.UI.Controllers;

[Controller]
[Route("[controller]/[action]")]
// [AllowAnonymous]
public class AccountController : Controller
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(
        UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,
        RoleManager<ApplicationRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    [HttpGet]
    [Authorize("NotAuthenticated")]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [Authorize("NotAuthenticated")]
    // [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDTO registerDto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return View(registerDto);
        }

        var user = new ApplicationUser
        {
            PersonName = registerDto.PersonName,
            Email = registerDto.Email,
            UserName = registerDto.Email,
            PhoneNumber = registerDto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);
        if (result.Succeeded)
        {
            var roleName = registerDto.UserType.ToString();

            if (await _roleManager.FindByNameAsync(roleName) is null)
                await _roleManager.CreateAsync(new ApplicationRole { Name = roleName });

            await _userManager.AddToRoleAsync(user, roleName);

            await _signInManager.SignInAsync(user, false);
            return RedirectToAction(nameof(RecipesController.Index), "Recipes");
        }

        foreach (var error in result.Errors) ModelState.AddModelError("Register", error.Description);

        return View(registerDto);
    }

    [HttpGet]
    [Authorize("NotAuthenticated")]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [Authorize("NotAuthenticated")]
    public async Task<IActionResult> Login(LoginDTO loginDto, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return View(loginDto);
        }

        var result = await _signInManager.PasswordSignInAsync(
            loginDto.Email, loginDto.Password, false, false);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user != null)
                if (await _userManager.IsInRoleAsync(user, nameof(UserTypeOptions.Admin)))
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);
            return RedirectToAction(nameof(RecipesController.Index), "Recipes");
        }

        ModelState.AddModelError("Login", "Invalid email or password");
        return View(loginDto);
    }

    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(RecipesController.Index), "Recipes");
    }

    [AllowAnonymous]
    public async Task<IActionResult> IsEmailAlreadyRegistered(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user != null) return Json(false);
        return Json(true);
    }
}