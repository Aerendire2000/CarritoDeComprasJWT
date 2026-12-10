using System.ComponentModel.DataAnnotations;

namespace CarritoDeComprasJWT.Core.DTOs
{
    /// <summary>
    /// Credenciales que recibe la API para iniciar sesión.
    /// </summary>
    public class LoginDTO
    {
        /// <summary>
        /// Correo electrónico de la cuenta que intenta autenticarse.
        /// </summary>
        [Required, EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Contraseña proporcionada por el usuario.
        /// </summary>
        [Required, MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public string Password { get; set; } = string.Empty;
    }
}
