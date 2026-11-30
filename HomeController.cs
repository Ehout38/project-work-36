using Blog36.Models;
using Microsoft.AspNetCore.Mvc;

namespace Blog36.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        List<News> news =
        [
            new(1, "Small discoveries", "A look at new things learned this week.", new DateTime(2026, 11, 18)),
            new(2, "Why I write", "The value of recording everyday observations.", new DateTime(2026, 11, 20)),
            new(3, "A slower morning", "Simple habits that make reading easier.", new DateTime(2026, 11, 24))
        ];
        return View("~/Views/HomeIndex.cshtml", news);
    }
}
