using Microsoft.AspNetCore.Mvc;

namespace Cookbook.UI.Areas.Admin.Controllers;

[Area("Admin")]
public class HomeController : Controller
{
    // [Route("admin/[controller]/[action]")]
    public IActionResult Index()
    {
        return View();
    }
}