using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Tarea2_CentroCuidoAdopciónAnimal.Models;
using System.Text;


namespace Tarea2_CentroCuidoAdopciónAnimal.Controllers
{
    public class AccountController : Controller
    {
        private readonly IWebHostEnvironment _hostingEnvironment;

        public AccountController(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }

       
        private string JsonPath => Path.Combine(_hostingEnvironment.ContentRootPath, "app_data", "usuarios.json");

        [HttpGet]
        public IActionResult Login()
        {
           
            if (HttpContext.Session.GetString("UserRole") != null)
            {
                return RedirectToAction("Dashboard", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> Login(string Username, string Password)
        {
            try
            {
                if (!System.IO.File.Exists(JsonPath))
                {
                    return Json(new { success = false, message = "Archivo de datos no encontrado." });
                }

             
                string jsonData = await System.IO.File.ReadAllTextAsync(JsonPath);
                var usuarios = JsonConvert.DeserializeObject<List<Usuario>>(jsonData);

                var usuarioValido = usuarios?.FirstOrDefault(u =>
                    u.Username.Equals(Username, StringComparison.OrdinalIgnoreCase) &&
                    u.Password == Password);

                if (usuarioValido != null)
                {
                
                    HttpContext.Session.SetString("UserName", usuarioValido.Username);
                    HttpContext.Session.SetString("UserRole", usuarioValido.Rol);

                    return Json(new { success = true });
                }

           
                return Json(new { success = false });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserName");
            HttpContext.Session.Remove("UserRole");
            return RedirectToAction("Login");
        }
    }
}
