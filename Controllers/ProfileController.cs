using Microsoft.AspNetCore.Mvc;
using Greenspace.Services;
using Greenspace.Data;
using Microsoft.EntityFrameworkCore;

namespace Greenspace.Controllers;

public class ProfileController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly int _currentUserId = 2; // Временный ID

    public ProfileController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var user = _context.Users.Find(_currentUserId);
        if (user == null) return NotFound();

        // Считаем количество растений текущего пользователя
        ViewBag.PlantCount = _context.Plants.Count(p => p.UserId == _currentUserId);
        
        // Считаем количество событий ухода для всех растений этого пользователя
        ViewBag.EventCount = _context.CareEvents
            .Count(e => _context.Plants.Any(p => p.Id == e.PlantId && p.UserId == _currentUserId));

        return View(user);
    }
}