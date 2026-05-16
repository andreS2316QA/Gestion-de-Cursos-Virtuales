using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Gestion_de_Cursos_Virtuales.Models
{
    public class Cursos
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del curso es obligatorio.")]
        [StringLength(50, ErrorMessage = "El nombre del curso no puede exceder los 100 caracteres.")]
        public string NombreCurso { get; set; }

        [Required(ErrorMessage = "El nombre del instructor es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre del instructor no puede exceder los 100 caracteres.")]
        public string Instructor { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        public Boolean Activo { get; set; }


    }
}
