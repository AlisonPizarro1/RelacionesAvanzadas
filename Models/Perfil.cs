using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Relaciones_Avanzadas.Models
{
    public class Perfil
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Direccion { get; set; }

        [Required]
        [Phone]
        public string Telefono { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        // Clave Foránea
        public int UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; }
    }
}