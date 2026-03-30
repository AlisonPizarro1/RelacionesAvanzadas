using System.ComponentModel.DataAnnotations;

namespace Relaciones_Avanzadas.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string Email { get; set; }

        // Relación 1:1 (Navegación)
        public virtual Perfil Perfil { get; set; }
    }
}