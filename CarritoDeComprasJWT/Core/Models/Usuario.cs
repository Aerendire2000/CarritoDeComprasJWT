namespace CarritoDeComprasJWT.Core.Models
{
    /// <summary>
    /// Representa a un usuario registrado en la aplicación.
    /// </summary>
    public class Usuario
    {
        /// <summary>
        /// Identificador único del usuario.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del usuario.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Correo electrónico utilizado para identificar al usuario.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Contraseña del usuario. Debe almacenarse usando un hash, nunca en texto plano.
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Identificador del rol asignado al usuario.
        /// </summary>
        public int RolId { get; set; }

        /// <summary>
        /// Rol relacionado con el usuario mediante <see cref="RolId"/>.
        /// </summary>
        public Rol Rol { get; set; } = null!;
    }
}
