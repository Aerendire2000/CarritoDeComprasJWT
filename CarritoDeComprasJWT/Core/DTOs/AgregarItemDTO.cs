using System.ComponentModel.DataAnnotations;

namespace CarritoDeComprasJWT.Core.DTOs
{
    /// <summary>
    /// Datos necesarios para añadir un producto al carrito de compra.
    /// </summary>
    public class AgregarItemDTO
    {
        /// <summary>
        /// Identificador del producto que se desea añadir.
        /// </summary>
        [Required(ErrorMessage = "El Id del producto es obligatorio.")]
        public int ProductoId { get; set; }

        /// <summary>
        /// Número de unidades que se desean añadir al carrito.
        /// </summary>
        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public int Cantidad { get; set; }
    }
}
