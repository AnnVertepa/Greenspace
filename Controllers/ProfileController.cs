using Microsoft.AspNetCore.Mvc;
using Greenspace.Services;

namespace Greenspace.Controllers;

public class ProfileController : Controller
{
    public IActionResult Index()
    {
        var user = SeedData.Users.First();
        ViewBag.PlantCount = SeedData.Plants.Count(p => p.UserId == user.Id);
        ViewBag.EventCount = SeedData.CareEvents.Count(e =>
            SeedData.Plants.Any(p => p.Id == e.PlantId && p.UserId == user.Id));
        return View(user);
    }
}