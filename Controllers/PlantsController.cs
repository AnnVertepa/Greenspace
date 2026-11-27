using Microsoft.AspNetCore.Mvc;
using Greenspace.Models;
using Greenspace.Models.ViewModels;
using Greenspace.Services;

namespace Greenspace.Controllers;

public class PlantsController : Controller
{
    private readonly CareTipService _tips;
    public PlantsController(CareTipService tips) => _tips = tips;

    public IActionResult Index(string? species, int page = 1)
    {
        var plants = SeedData.Plants.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(species))
            plants = plants.Where(p => p.Species.Contains(species, StringComparison.OrdinalIgnoreCase));

        ViewBag.SpeciesFilter = species;
        ViewBag.Page = page;
        return View(plants.ToList());
    }

    [HttpGet]
    public IActionResult Create() => View(new PlantFormViewModel());

    [HttpPost]
    public IActionResult Create(PlantFormViewModel vm)
    {
        if (vm.AcquiredAt > DateTime.Today)
            ModelState.AddModelError(nameof(vm.AcquiredAt), "Дата не может быть в будущем");
        if (!ModelState.IsValid) return View(vm);

        TempData["Info"] = "Сохранение растений — этап EF.";
        return RedirectToAction(nameof(Index));
    }

    // GET /plants/{id}
    public IActionResult Details(int id)
    {
        var plant = SeedData.Plants.FirstOrDefault(p => p.Id == id);
        if (plant is null) return NotFoundView();

        ViewBag.Events = SeedData.CareEvents
            .Where(e => e.PlantId == id)
            .OrderByDescending(e => e.EventDate)
            .ToList();
        ViewBag.LocationTip = _tips.Get(plant.SpeciesKey, "Location");
        ViewBag.GeneralTip  = _tips.Get(plant.SpeciesKey, "General");
        return View(plant);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var plant = SeedData.Plants.FirstOrDefault(p => p.Id == id);
        if (plant is null) return NotFoundView();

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
        if (!ModelState.IsValid) return View(vm);

        TempData["Info"] = "Редактирование — этап EF.";
        return RedirectToAction(nameof(Details), new { id = vm.Id });
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        TempData["Info"] = "Удаление — этап EF.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AddCareEvent(int id)
    {
        var plant = SeedData.Plants.FirstOrDefault(p => p.Id == id);
        if (plant is null) return NotFoundView();
        return View(new CareEventFormViewModel { PlantId = id });
    }

    [HttpPost]
    public IActionResult AddCareEvent(CareEventFormViewModel vm)
    {
        if (vm.EventDate > DateTime.Today)
            ModelState.AddModelError(nameof(vm.EventDate), "Дата не может быть в будущем");
        if (!ModelState.IsValid) return View(vm);

        var plant = SeedData.Plants.FirstOrDefault(p => p.Id == vm.PlantId);
        if (plant is null) return NotFoundView();

        ViewBag.WateringTip = _tips.Get(plant.SpeciesKey, "Watering");
        ViewBag.Info = "Событие сохранено (заглушка — на этапе EF пойдёт в БД).";
        ViewBag.Events = SeedData.CareEvents.Where(e => e.PlantId == vm.PlantId).ToList();
        ViewBag.LocationTip = _tips.Get(plant.SpeciesKey, "Location");
        ViewBag.GeneralTip  = _tips.Get(plant.SpeciesKey, "General");
        return View("Details", plant);
    }

    private IActionResult NotFoundView()
    {
        Response.StatusCode = 404;
        return View("NotFound");
    }
}