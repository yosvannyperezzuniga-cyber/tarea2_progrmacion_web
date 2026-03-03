namespace Tarea2_CentroCuidoAdopciónAnimal.Models
{
    public class Tratamiento
    {

        public string Id { get; set; }
        public DateTime FechaAplicacion { get; set; }
        public string Medicamento { get; set; }
        public string Dosis { get; set; }
        public string UsuarioAplico { get; set; } 
        public string Observaciones { get; set; }
        public string Tipo { get; set; } 

    }

    public class MedicamentoCatalogo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}
