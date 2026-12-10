using System.ComponentModel.DataAnnotations;

namespace CarritoDeComprasJWT.Core.DTOs
{
    public class ActualizarItemDTO
    {
        [Required, Range(1, 100)]
        public int NuevaCantidad { get; set; }
    }
}
