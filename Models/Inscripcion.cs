using System.ComponentModel.DataAnnotations;

namespace Relaciones_Avanzadas.Models
{
    public class Inscripcion
    {
        public int EstudianteId { get; set; }
        public virtual Estudiante Estudiante { get; set; }

        public int CursoId { get; set; }
        public virtual Curso Curso { get; set; }

        [Display(Name = "Fecha de Inscripción")]
        public DateTime FechaInscripcion { get; set; } = DateTime.Now;

        public string Estado { get; set; } // Ej: "Activo" o "Pendiente"
    }
}