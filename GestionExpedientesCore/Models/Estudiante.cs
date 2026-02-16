using System.ComponentModel.DataAnnotations;

namespace GestionExpedientesCore.Models
{
    public class Estudiante
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La edad es obligatoria")]
        [Range(17, 100, ErrorMessage = "La edad debe estar entre 17 y 100")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "La carrera es obligatoria")]
        public string Carrera { get; set; } = string.Empty;

        [Required(ErrorMessage = "La matrícula es obligatoria")]
        public string Matricula { get; set; } = string.Empty;
    }
}
