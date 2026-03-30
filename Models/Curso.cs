using System.ComponentModel.DataAnnotations;

namespace Relaciones_Avanzadas.Models
{
    public class Curso
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        public int Creditos { get; set; }

        // Relación con la tabla intermedia
        public virtual ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>(); //
    }
}