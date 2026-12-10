namespace CarritoDeComprasJWT.Core.Models
{
    /// <summary>
    /// Representa una línea del carrito: un producto y la cantidad seleccionada.
    /// </summary>
    public class CarritoItem
    {
        /// <summary>
        /// Identificador único de la línea del carrito.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Identificador del carrito al que pertenece esta línea.
        /// </summary>
        public int CarritoId { get; set; }

        /// <summary>
        /// Identificador del producto seleccionado.
        /// </summary>
        public int ProductoId { get; set; }

        /// <summary>
        /// Número de unidades del producto que se desean comprar.
        /// </summary>
        public int Cantidad { get; set; }

        /// <summary>
        /// Carrito al que pertenece esta línea.
        /// </summary>
        public Carrito Carrito { get; set; } = null!;

        /// <summary>
        /// Producto asociado a esta línea del carrito.
        /// </summary>
        public Producto Producto { get; set; } = null!;
    }
}
