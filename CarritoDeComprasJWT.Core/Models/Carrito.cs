namespace CarritoDeComprasJWT.Core.Models
{
    /// <summary>
    /// Representa el carrito de compra perteneciente a un usuario.
    /// </summary>
    public class Carrito
    {
        /// <summary>
        /// Identificador único del carrito.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identificador del usuario propietario del carrito.
        /// </summary>
        public int UsuarioId { get; set; }

        /// <summary>
        /// Fecha y hora en la que se creó el carrito.
        /// </summary>
        public DateTime FechaCreacion { get; set; }

        /// <summary>
        /// Usuario propietario del carrito.
        /// </summary>
        public Usuario Usuario { get; set; } = null!;

        /// <summary>
        /// Productos y cantidades que forman parte del carrito.
        /// </summary>
        public ICollection<CarritoItem> Items { get; set; } = new HashSet<CarritoItem>();
    }
}
