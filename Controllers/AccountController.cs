using Microsoft.AspNetCore.Mvc;
using Greenspace.Models.ViewModels;

namespace Greenspace.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    public IActionResult Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        TempData["Info"] = "Вход пока не реализован (этап авторизации).";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    public IActionResult Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        TempData["Info"] = "Регистрация пока не реализована (этап авторизации).";
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout() => RedirectToAction("Index", "Home");
}