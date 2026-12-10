namespace CarritoDeComprasJWT.Core.Models
{
    /// <summary>
    /// Representa un rol que determina los permisos o el tipo de usuario dentro de la aplicación.
    /// </summary>
    public class Rol
    {
        /// <summary>
        /// Identificador único del rol.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre descriptivo del rol, por ejemplo, Cliente o Administrador.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;
    }
}
