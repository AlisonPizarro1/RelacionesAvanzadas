using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Relaciones_Avanzadas.Models
{
    public class Pedido
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Fecha del Pedido")]
        [DataType(DataType.DateTime)]
        public DateTime FechaPedido { get; set; } = DateTime.Now;

        // El requisito dice "Total (calculado)". Guardaremos el valor aquí.
        [Required]
        [Column(TypeName = "decimal(18,2)")] // Buena práctica para dinero en SQL Server
        public decimal Total { get; set; }

        // Clave Foránea (Relación con el Cliente)
        [Required]
        public int ClienteId { get; set; }

        [ForeignKey("ClienteId")]
        public virtual Cliente Cliente { get; set; }
    }
}