using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Tarea2_CentroCuidoAdopciónAnimal.Helpers;
using Tarea2_CentroCuidoAdopciónAnimal.Models;

namespace Tarea2_CentroCuidoAdopciónAnimal.Controllers
{
    [SessionCheck]
    public class TratamientosController : Controller
    {
        private readonly IWebHostEnvironment _env;
        public TratamientosController(IWebHostEnvironment env) => _env = env;

      
        public async Task<IActionResult> Index()
        {
            List<AnimalRegistroViewModel> listaSesion;
            var listaExistenteJson = HttpContext.Session.GetString("ListaAnimales");

            if (string.IsNullOrEmpty(listaExistenteJson))
            {
                
                listaSesion = new List<AnimalRegistroViewModel>();
            }
            else
            {
              
                listaSesion = JsonConvert.DeserializeObject<List<AnimalRegistroViewModel>>(listaExistenteJson);
            }


            return View(listaSesion);
        }

       
        private List<MedicamentoCatalogo> LeerMedicamentosXml()
        {
            string path = Path.Combine(_env.ContentRootPath, "Data", "medicamentos.xml");
            return new List<MedicamentoCatalogo>();
        }

        [HttpPost]
        public async Task<JsonResult> AgregarTratamiento(string expedienteId, Tratamiento nuevo)
        {
          
            return Json(new { success = false });
        }
    }
}
