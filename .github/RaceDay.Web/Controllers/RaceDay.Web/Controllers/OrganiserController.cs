using Microsoft.AspNetCore.Mvc;

namespace RaceDay.Web.Controllers;

public class OrganiserController : Controller
{
    public IActionResult Dashboard()
    {
        ViewBag.TotalEvents = 3;
        ViewBag.TotalEnrolments = 15;
        return View();
    }
}
