using System.ComponentModel.DataAnnotations;

namespace CarritoDeComprasJWT.Core.DTOs
{
    /// <summary>
    /// Datos necesarios para registrar un nuevo usuario.
    /// </summary>
    public class RegistroDTO
    {
        /// <summary>
        /// Correo electrónico que se asociará a la nueva cuenta.
        /// </summary>
        [Required, EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Contraseña inicial de la cuenta.
        /// </summary>
        [Required, MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Identificador del rol que se asignará al usuario.
        /// </summary>
        [Required]
        public int RolId { get; set; }
    }
}
