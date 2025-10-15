using Microsoft.AspNetCore.Mvc;

namespace MVCApp.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
