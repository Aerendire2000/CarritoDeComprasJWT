namespace CarritoDeComprasJWT.Core.DTOs
{
    /// <summary>
    /// Datos para pagar el carrito.
    /// </summary>
    public class PagarCarritoDTO
    {
        /// <summary>
        /// Cupon de descuento opcional, ej: BOOTCAMP10 o NAVIDAD20.
        /// </summary>
        public string? Cupon { get; set; }
    }

    /// <summary>
    /// Resultado del pago que devuelve la pasarela.
    /// </summary>
    public class ComprobanteDTO
    {
        /// <summary>
        /// true si la pasarela acepto el pago.
        /// </summary>
        public bool Aprobado { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string CodigoOperacion { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        /// <summary>
        /// Monto cobrado despues del descuento (0 si se rechazo).
        /// </summary>
        public decimal TotalPagado { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}
