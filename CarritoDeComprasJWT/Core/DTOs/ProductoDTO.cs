using System.ComponentModel.DataAnnotations;

namespace CarritoDeComprasJWT.Core.DTOs
{
    /// <summary>
    /// Datos de un producto que la API puede recibir o devolver.
    /// </summary>
    public class ProductoDTO
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Nombre comercial del producto.
        /// </summary>
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre del producto no puede exceder los 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Precio unitario del producto.
        /// </summary>
        [Required(ErrorMessage = "El precio del producto es obligatorio.")]
        public decimal Precio { get; set; }

        /// <summary>
        /// Cantidad disponible o estado de stock que expone este DTO.
        /// </summary>
        [Required(ErrorMessage = "El estado del stock es obligatorio.")]
        public int EstadoStock { get; set; }
    }
}
