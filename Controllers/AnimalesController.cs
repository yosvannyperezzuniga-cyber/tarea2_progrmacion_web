using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Tarea2_CentroCuidoAdopciónAnimal.Helpers;
using Tarea2_CentroCuidoAdopciónAnimal.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tarea2_CentroCuidoAdopciónAnimal.Controllers
{

    [SessionCheck]
    public class AnimalesController : Controller
    {
  
    private readonly IWebHostEnvironment _env;
        private const string SESSION_KEY = "RegistroAnimalActual";

        public AnimalesController(IWebHostEnvironment env) => _env = env;

        [HttpGet]
        public IActionResult Registro(int paso = 1)
        {
           
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Dashboard", "Home");
            }

            var modelo = GetSessionModel();
            ViewBag.PasoActual = paso;
            return View(modelo);
        }

        [HttpPost]
        public JsonResult GuardarPaso(AnimalRegistroViewModel datos, int pasoSiguiente)
        {

            var modeloActual = GetSessionModel();


            HttpContext.Session.SetString(SESSION_KEY, JsonConvert.SerializeObject(datos));

            return Json(new { success = true, redirectUrl = Url.Action("Registro", new { paso = pasoSiguiente }) });
        }

        [HttpPost]
        public async Task<JsonResult> FinalizarRegistro(AnimalRegistroViewModel datos)
        {
            try
            {
                datos.NumeroExpediente = $"{DateTime.Now.Year}-{new Random().Next(1000, 9999)}";
                datos.FechaIngreso = DateTime.Now.ToString("dd-MM-yyyy");
              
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

          
                listaSesion.Add(datos);

                HttpContext.Session.SetString("ListaAnimales", JsonConvert.SerializeObject(listaSesion));


       
                HttpContext.Session.Remove(SESSION_KEY);

                return Json(new { success = true, nExpediente = datos.NumeroExpediente });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private AnimalRegistroViewModel GetSessionModel()
        {
            var sessionData = HttpContext.Session.GetString(SESSION_KEY);
            return sessionData == null ? new AnimalRegistroViewModel() : JsonConvert.DeserializeObject<AnimalRegistroViewModel>(sessionData);
        }


        public IActionResult Expedientes(string id, int paso = 1)
        {

            var jsonLista = HttpContext.Session.GetString("ListaAnimales");

            if (string.IsNullOrEmpty(jsonLista))
            {
                return RedirectToAction("Home/Dashboard"); // Si no hay lista, volver al listado
            }

            List<AnimalRegistroViewModel> listaSesion = JsonConvert.DeserializeObject<List<AnimalRegistroViewModel>>(jsonLista);

            var animalBuscado = listaSesion.FirstOrDefault(a => a.NumeroExpediente == id);

    
            if (animalBuscado == null)
            {
                TempData["Error"] = "El expediente solicitado no existe.";
                return RedirectToAction("Index");
            }

            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            ViewBag.PasoActual = paso;

            return View(animalBuscado);
        }


        [HttpGet]
        public JsonResult GetMedicamentosFromXml()
        {
       
            string path = Path.Combine(_env.ContentRootPath, "app_data", "medicamentos.xml");
            XDocument doc = XDocument.Load(path);

            var medicamentos = doc.Descendants("Medicamento")
                .Select(m => new {
                    id = m.Element("Id")?.Value,
                    nombre = m.Element("Nombre")?.Value
                })
                .OrderBy(m => m.nombre)
                .ToList();

            return Json(medicamentos);
        }


        [HttpPost]
        public JsonResult GuardarTratamiento(string NumeroExpediente,
    DateTime FechaAplicacion,
    string Tipo,
    string Medicamento,
    string Dosis,
    string Observaciones)
        {
            var jsonLista = HttpContext.Session.GetString("ListaAnimales");
            if (string.IsNullOrEmpty(jsonLista))
            {
                return Json(new { success = false, message = "No se encontró la lista de animales en la sesión." });
            }

            List<AnimalRegistroViewModel> listaSesion = JsonConvert.DeserializeObject<List<AnimalRegistroViewModel>>(jsonLista);

        
            var animalBuscado = listaSesion.FirstOrDefault(a => a.NumeroExpediente == NumeroExpediente);

            if (animalBuscado == null)
            {
                return Json(new { success = false, message = "Animal no encontrado." });
            }

       
            if (animalBuscado.Tratamiento == null)
            {
                animalBuscado.Tratamiento = new List<Tratamiento>();
            }

            // 4. AGREGAR EL NUEVO REGISTRO
            animalBuscado.Tratamiento.Add(new Tratamiento
            {
                FechaAplicacion = FechaAplicacion,
                Tipo = Tipo,
                Medicamento = Medicamento,
                Dosis = Dosis,
                Observaciones = Observaciones,
                UsuarioAplico = HttpContext.Session.GetString("UserName")
            });

            listaSesion.RemoveAll(a => a.NumeroExpediente == NumeroExpediente);

            listaSesion.Add(animalBuscado);

    
               var nuevoJson = JsonConvert.SerializeObject(listaSesion);
            HttpContext.Session.SetString("ListaAnimales", nuevoJson);

            return Json(new { success = true });

        }

        [HttpPost]
        public async Task<JsonResult> ModificarRegistro(AnimalRegistroViewModel datos)
        {
            try
            {
          
                var listaExistenteJson = HttpContext.Session.GetString("ListaAnimales");

                List<AnimalRegistroViewModel> listaSesion = JsonConvert.DeserializeObject<List<AnimalRegistroViewModel>>(listaExistenteJson);

       
                var animalBuscado = listaSesion.FirstOrDefault(a => a.NumeroExpediente == datos.NumeroExpediente);

                if (animalBuscado == null)
                {
                    return Json(new { success = false, message = "Animal no encontrado." });
                }
                datos.FechaIngreso = animalBuscado.FechaIngreso;
                datos.Tratamiento = animalBuscado.Tratamiento;

                listaSesion.RemoveAll(a => a.NumeroExpediente == datos.NumeroExpediente);


                listaSesion.Add(datos);


                HttpContext.Session.SetString("ListaAnimales", JsonConvert.SerializeObject(listaSesion));



                HttpContext.Session.Remove(SESSION_KEY);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}
