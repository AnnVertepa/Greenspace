using Microsoft.AspNetCore.Mvc;
using Greenspace.Services;

namespace Greenspace.Controllers;

public class AdminController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Users  = SeedData.Users;
        ViewBag.Plants = SeedData.Plants;
        return View();
    }

    public IActionResult ManageUsers()
    {
        ViewBag.Roles = new[] { SeedData.AdminRole, SeedData.UserRole };
        return View(SeedData.Users);
    }
}