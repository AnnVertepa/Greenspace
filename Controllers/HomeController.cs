using Microsoft.AspNetCore.Mvc;
using Greenspace.Services;

namespace Greenspace.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var latest = SeedData.Plants
            .OrderByDescending(p => p.AcquiredAt)
            .Take(5)
            .ToList();
        return View(latest);
    }

    public IActionResult Privacy() => View();

    public IActionResult Error() => View();
}