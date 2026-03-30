using System.ComponentModel.DataAnnotations;

namespace Relaciones_Avanzadas.Models.ViewModels
{
    public class UsuarioPerfilVM
    {
        // Datos de Usuario
        [Required] public string Nombre { get; set; }
        [Required, EmailAddress] public string Email { get; set; }

        // Datos de Perfil
        [Required] public string Direccion { get; set; }
        [Required] public string Telefono { get; set; }
        [Required, DataType(DataType.Date)] public DateTime FechaNacimiento { get; set; }
    }
}