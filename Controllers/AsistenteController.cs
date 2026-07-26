using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlamApp.Controllers;

[Authorize]
public class AsistenteController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
