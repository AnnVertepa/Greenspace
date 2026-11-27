using Microsoft.AspNetCore.Mvc;
using Greenspace.Models;
using Greenspace.Models.ViewModels;
using Greenspace.Services;
using Greenspace.Data;
using Microsoft.EntityFrameworkCore;

namespace Greenspace.Controllers;

public class PlantsController : Controller
{
    private readonly CareTipService _tips;
    private readonly ApplicationDbContext _context;
    private readonly int _currentUserId = 2; 

    public PlantsController(CareTipService tips, ApplicationDbContext context)
    {
        _tips = tips;
        _context = context;
    }

    public IActionResult Index(string? species, int page = 1)
    {
        var plants = _context.Plants.Where(p => p.UserId == _currentUserId).AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(species))
            plants = plants.Where(p => p.Species.Contains(species));

        ViewBag.SpeciesFilter = species;
        ViewBag.Page = page;
        
        var pageSize = 10;
        var pagedPlants = plants.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        
        return View(pagedPlants);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.SpeciesList = _context.PlantSpecies.Select(s => s.Name).ToList();
        var generalTips = _context.PlantTips.Where(t => t.Category == "General").ToDictionary(t => t.Species, t => t.Text);
        ViewBag.GeneralTips = generalTips;
        return View(new PlantFormViewModel());
    }

    [HttpPost]
    public IActionResult Create(PlantFormViewModel vm)
    {
        if (vm.AcquiredAt > DateTime.Today)
            ModelState.AddModelError(nameof(vm.AcquiredAt), "Дата не может быть в будущем");
            
        if (!ModelState.IsValid) 
        {
            ViewBag.SpeciesList = _context.PlantSpecies.Select(s => s.Name).ToList();
            var generalTips = _context.PlantTips.Where(t => t.Category == "General").ToDictionary(t => t.Species, t => t.Text);
            ViewBag.GeneralTips = generalTips;
            return View(vm);
        }

        var plant = new Plant
        {
            Name = vm.Name,
            Species = vm.Species,
            Location = vm.Location,
            AcquiredAt = vm.AcquiredAt,
            UserId = _currentUserId
        };

        _context.Plants.Add(plant);
        _context.SaveChanges();

        TempData["Info"] = "Растение успешно добавлено!";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Details(int id)
    {
        var plant = _context.Plants.FirstOrDefault(p => p.Id == id && p.UserId == _currentUserId);
        if (plant is null) return NotFoundView();

        ViewBag.Events = _context.CareEvents
            .Where(e => e.PlantId == id)
            .OrderByDescending(e => e.EventDate)
            .ToList();
            
        // Передаем рекомендации в View
        ViewBag.LocationTip = _tips.Get(plant.Species, "Location");
        ViewBag.GeneralTip  = _tips.Get(plant.Species, "General");
        ViewBag.WateringTip = _tips.Get(plant.Species, "Watering");
        return View(plant);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var plant = _context.Plants.FirstOrDefault(p => p.Id == id && p.UserId == _currentUserId);
        if (plant is null) return NotFoundView();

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
    public IActionResult Edit(PlantFormViewModel vm)
    {
        if (vm.AcquiredAt > DateTime.Today)
            ModelState.AddModelError(nameof(vm.AcquiredAt), "Дата не может быть в будущем");
            
        if (!ModelState.IsValid) 
        {
            ViewBag.SpeciesList = _context.PlantSpecies.Select(s => s.Name).ToList();
            return View(vm);
        }

        var plant = _context.Plants.FirstOrDefault(p => p.Id == vm.Id && p.UserId == _currentUserId);
        if (plant is null) return NotFoundView();

        plant.Name = vm.Name;
        plant.Species = vm.Species;
        plant.Location = vm.Location;
        plant.AcquiredAt = vm.AcquiredAt;

        _context.SaveChanges();
        TempData["Info"] = "Изменения сохранены!";
        return RedirectToAction(nameof(Details), new { id = vm.Id });
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var plant = _context.Plants.FirstOrDefault(p => p.Id == id && p.UserId == _currentUserId);
        if (plant != null)
        {
            _context.Plants.Remove(plant);
            _context.SaveChanges();
            TempData["Info"] = "Растение удалено.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AddCareEvent(int id)
    {
        var plant = _context.Plants.FirstOrDefault(p => p.Id == id && p.UserId == _currentUserId);
        if (plant is null) return NotFoundView();
        return View(new CareEventFormViewModel { PlantId = id });
    }

    [HttpPost]
    public IActionResult AddCareEvent(CareEventFormViewModel vm)
    {
        if (vm.EventDate > DateTime.Today)
            ModelState.AddModelError(nameof(vm.EventDate), "Дата не может быть в будущем");
        if (!ModelState.IsValid) return View(vm);

        var plant = _context.Plants.FirstOrDefault(p => p.Id == vm.PlantId && p.UserId == _currentUserId);
        if (plant is null) return NotFoundView();

        var careEvent = new CareEvent
        {
            PlantId = vm.PlantId,
            EventType = vm.EventType,
            EventDate = vm.EventDate,
            Comment = vm.Comment
        };

        _context.CareEvents.Add(careEvent);
        _context.SaveChanges();

        TempData["Info"] = "Событие ухода успешно добавлено!";
        return RedirectToAction(nameof(Details), new { id = vm.PlantId });
    }

    private IActionResult NotFoundView()
    {
        Response.StatusCode = 404;
        return View("NotFound");
    }
}