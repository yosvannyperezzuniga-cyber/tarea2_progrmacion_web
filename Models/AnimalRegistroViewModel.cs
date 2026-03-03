namespace Tarea2_CentroCuidoAdopciónAnimal.Models
{
    public class AnimalRegistroViewModel
    {
        public string NumeroExpediente { get; set; }

        public string Nombre { get; set; }
        public string Especie { get; set; } 
        public string Raza { get; set; }
        public int Edad { get; set; } 
        public string Sexo { get; set; }
        public string Color { get; set; }

        public string MotivoIngreso { get; set; } 
        public string Temperamento { get; set; } 
        public string NecesidadesMedicas { get; set; }
        public string HistorialVacunas { get; set; }

        public string NombreRescatista { get; set; } 
        public string TelefonoRescatista { get; set; }
        public string CorreoRescatista { get; set; }
        public string FechaIngreso { get; set; }
        public List<Tratamiento>  Tratamiento { get; set; } = new List<Tratamiento>();
    }
}
