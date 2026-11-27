using Microsoft.AspNetCore.Mvc;
using Greenspace.Data;
using Greenspace.Models;
using Greenspace.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Greenspace.Controllers;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.UsersCount = _context.Users.Count();
        // Загружаем ВСЕ растения из базы (вместе с их владельцами)
        ViewBag.AllPlants = _context.Plants.Include(p => p.User).OrderByDescending(p => p.Id).ToList();
        
        var tips = _context.PlantTips.ToList();
        return View(tips);
    }

    public IActionResult ManageUsers()
    {
        var users = _context.Users.Include(u => u.Role).ToList();
        return View(users);
    }

    [HttpPost]
    public IActionResult ChangeRole(int userId, int newRoleId)
    {
        var user = _context.Users.Find(userId);
        if (user != null)
        {
            user.RoleId = newRoleId;
            _context.SaveChanges();
            TempData["Info"] = $"Роль пользователя {user.UserName} изменена!";
        }
        return RedirectToAction(nameof(ManageUsers));
    }

    // --- РЕДАКТИРОВАНИЕ И УДАЛЕНИЕ РАСТЕНИЯ (ПОЛЬЗОВАТЕЛЬСКОГО) ---
    [HttpGet]
    public IActionResult EditPlant(int id)
    {
        var plant = _context.Plants.Find(id);
        if (plant == null) return NotFound();

        ViewBag.SpeciesList = _context.PlantSpecies.Select(s => s.Name).ToList();
        
        return View(new PlantFormViewModel
        {
            Id = plant.Id,
            Name = plant.Name,
            Species = plant.Species,
            Location = plant.Location,
            AcquiredAt = plant.AcquiredAt
        });
    }

    [HttpPost]
    public IActionResult EditPlant(PlantFormViewModel vm)
    {
        if (vm.AcquiredAt > DateTime.Today)
            ModelState.AddModelError(nameof(vm.AcquiredAt), "Дата не может быть в будущем");
            
        if (!ModelState.IsValid) 
        {
            ViewBag.SpeciesList = _context.PlantSpecies.Select(s => s.Name).ToList();
            return View(vm);
        }

        var plant = _context.Plants.Find(vm.Id);
        if (plant == null) return NotFound();

        plant.Name = vm.Name;
        plant.Species = vm.Species;
        plant.Location = vm.Location;
        plant.AcquiredAt = vm.AcquiredAt;

        _context.SaveChanges();
        TempData["Info"] = "Растение успешно отредактировано!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult DeletePlant(int id)
    {
        var plant = _context.Plants.Find(id);
        if (plant != null)
        {
            _context.Plants.Remove(plant);
            _context.SaveChanges();
            TempData["Info"] = "Растение удалено!";
        }
        return RedirectToAction(nameof(Index));
    }

    // --- СОЗДАНИЕ ВИДА ---
    [HttpGet]
    public IActionResult AddSpecies() => View();

    [HttpPost]
    public IActionResult AddSpecies(string speciesName, string generalTip, string locationTip, string wateringTip)
    {
        if (!string.IsNullOrWhiteSpace(speciesName))
        {
            var species = new PlantSpecies { Name = speciesName };
            _context.PlantSpecies.Add(species);
            _context.SaveChanges();

            if (!string.IsNullOrWhiteSpace(generalTip))
                _context.PlantTips.Add(new PlantTip { Species = speciesName, Category = "General", Text = generalTip });
            
            if (!string.IsNullOrWhiteSpace(locationTip))
                _context.PlantTips.Add(new PlantTip { Species = speciesName, Category = "Location", Text = locationTip });
            
            if (!string.IsNullOrWhiteSpace(wateringTip))
                _context.PlantTips.Add(new PlantTip { Species = speciesName, Category = "Watering", Text = wateringTip });

            _context.SaveChanges();
            TempData["Info"] = $"Вид '{speciesName}' успешно добавлен!";
            return RedirectToAction(nameof(Index));
        }
        return View();
    }

    // --- РЕДАКТИРОВАНИЕ ВИДА (ЧТОБЫ ИСПРАВИТЬ ОПЕЧАТКИ) ---
    [HttpGet]
    public IActionResult EditSpecies(string name)
    {
        var species = _context.PlantSpecies.FirstOrDefault(s => s.Name == name);
        if (species == null) return NotFound();

        var tips = _context.PlantTips.Where(t => t.Species == name).ToList();
        ViewBag.GeneralTip = tips.FirstOrDefault(t => t.Category == "General")?.Text;
        ViewBag.LocationTip = tips.FirstOrDefault(t => t.Category == "Location")?.Text;
        ViewBag.WateringTip = tips.FirstOrDefault(t => t.Category == "Watering")?.Text;
        
        ViewBag.OldName = name;
        return View(species);
    }

    [HttpPost]
    public IActionResult EditSpecies(string oldName, string newName, string generalTip, string locationTip, string wateringTip)
    {
        var species = _context.PlantSpecies.FirstOrDefault(s => s.Name == oldName);
        if (species != null && !string.IsNullOrWhiteSpace(newName))
        {
            species.Name = newName;

            // Обновляем рекомендации
            var tips = _context.PlantTips.Where(t => t.Species == oldName).ToList();
            
            void UpdateTip(string category, string text) {
                var tip = tips.FirstOrDefault(t => t.Category == category);
                if (tip != null) {
                    if (string.IsNullOrWhiteSpace(text)) _context.PlantTips.Remove(tip);
                    else tip.Text = text;
                } else if (!string.IsNullOrWhiteSpace(text)) {
                    _context.PlantTips.Add(new PlantTip { Species = newName, Category = category, Text = text });
                }
            }

            UpdateTip("General", generalTip);
            UpdateTip("Location", locationTip);
            UpdateTip("Watering", wateringTip);

            // Обновляем название вида у растений, которые уже добавлены пользователями
            var plants = _context.Plants.Where(p => p.Species == oldName).ToList();
            foreach (var p in plants) p.Species = newName;

            _context.SaveChanges();
            TempData["Info"] = "Вид и рекомендации успешно обновлены!";
        }
        return RedirectToAction(nameof(Index));
    }

    // --- УДАЛЕНИЕ ВИДА ---
    [HttpPost]
    public IActionResult DeleteSpecies(string name)
    {
        var species = _context.PlantSpecies.FirstOrDefault(s => s.Name == name);
        if (species != null)
        {
            // Удаляем связанные рекомендации
            var tips = _context.PlantTips.Where(t => t.Species == name).ToList();
            _context.PlantTips.RemoveRange(tips);
            
            // Удаляем сам вид
            _context.PlantSpecies.Remove(species);
            _context.SaveChanges();
            TempData["Info"] = "Вид растения удален!";
        }
        return RedirectToAction(nameof(Index));
    }
}