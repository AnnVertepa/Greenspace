using Microsoft.AspNetCore.Mvc;
using Greenspace.Data;
using Microsoft.EntityFrameworkCore;

namespace Greenspace.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        // Берем 8 последних добавленных растений из БД для красивой сетки
        var latestPlants = _context.Plants
            .OrderByDescending(p => p.Id) // Сначала самые новые
            .Take(8)
            .ToList();
            
        return View(latestPlants);
    }

    public IActionResult Privacy() => View();

    public IActionResult Error() => View();
}