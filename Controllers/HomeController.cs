using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Tarea2_CentroCuidoAdopciónAnimal.Helpers;

namespace Tarea2_CentroCuidoAdopciónAnimal.Controllers
{
    [SessionCheck] 
    public class HomeController : Controller
    {
        public IActionResult Dashboard()
        {
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");

            return View();
        }
    }
}
