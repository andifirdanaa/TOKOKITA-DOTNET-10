using Microsoft.AspNetCore.Mvc;

namespace TokoKita.Web.Controllers;

public class ProductsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}