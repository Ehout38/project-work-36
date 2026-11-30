using Microsoft.AspNetCore.Mvc;

namespace Blog36.Controllers;

public class SettingsController : Controller
{
    private const string CookieName = "reading-theme";

    public IActionResult Index()
    {
        var theme = Request.Cookies[CookieName] == "dark" ? "dark" : "light";
        return View("~/Views/SettingsIndex.cshtml", theme);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Save(string theme)
    {
        if (theme is not ("light" or "dark")) return BadRequest();

        Response.Cookies.Append(CookieName, theme, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            MaxAge = TimeSpan.FromDays(365)
        });
        return RedirectToAction(nameof(Index));
    }
}
