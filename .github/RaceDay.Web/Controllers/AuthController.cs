using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace RaceDay.Web.Controllers;

public class AuthController : Controller
{
    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        // In a real app, this calls the API. 
        // For now, we simulate a successful login to show functionality.
        HttpContext.Session.SetString("UserId", "1");
        HttpContext.Session.SetString("Role", "Organiser");
        HttpContext.Session.SetString("UserName", "Thandi");
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View();
}
