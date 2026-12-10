namespace CarritoDeComprasJWT.Core.Models
{
    /// <summary>
    /// Representa un producto disponible para la venta.
    /// </summary>
    public class Producto
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre comercial del producto.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Precio unitario del producto.
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Número de unidades disponibles en inventario.
        /// </summary>
        public int Stock { get; set; }
    }
}
