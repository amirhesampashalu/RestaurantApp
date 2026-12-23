using Microsoft.AspNetCore.Mvc;

namespace FoodOrderingPlatform.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Error()
    {
        return View();
    }
}
