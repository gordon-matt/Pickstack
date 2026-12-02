using System.Diagnostics;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Pickstack.Demo.Models;

namespace Pickstack.Demo.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index() => View(new ArticleForm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(ArticleForm model)
    {
        ViewData["Posted"] = true;
        return View(model);
    }

    public IActionResult Files() => View();

    public IActionResult Privacy() => View();

    [HttpGet]
    public IActionResult Culture(string? culture, string? returnUrl)
    {
        if (culture is not null && DemoCultures.All.Contains(culture, StringComparer.OrdinalIgnoreCase))
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture, culture)),
                new CookieOptions
                {
                    Path = "/",
                    IsEssential = true,
                    MaxAge = TimeSpan.FromDays(365),
                    SameSite = SameSiteMode.Lax,
                    Secure = Request.IsHttps,
                });
        }

        return LocalRedirect(LocalReturn(returnUrl));
    }

    private static string LocalReturn(string? returnUrl) =>
        string.IsNullOrEmpty(returnUrl) ||
        !returnUrl.StartsWith('/') ||
        returnUrl.StartsWith("//", StringComparison.Ordinal) ||
        returnUrl.Contains('\\', StringComparison.Ordinal)
            ? "/"
            : returnUrl;

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}