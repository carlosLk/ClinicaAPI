using System.ComponentModel.DataAnnotations;

namespace ClinicaAPI.Models
{
    public class Paciente
    {
        [Key] // Indica que 'Id' es la clave principal (llave primaria)
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Diagnostico { get; set; }
    }
}