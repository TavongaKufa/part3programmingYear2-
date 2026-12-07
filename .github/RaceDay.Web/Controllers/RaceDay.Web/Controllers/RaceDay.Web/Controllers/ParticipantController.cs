using Microsoft.AspNetCore.Mvc;

namespace RaceDay.Web.Controllers;

public class ParticipantController : Controller
{
    public IActionResult MyEvents()
    {
        return View();
    }
}
