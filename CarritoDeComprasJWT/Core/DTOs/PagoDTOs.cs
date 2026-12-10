namespace CarritoDeComprasJWT.Core.DTOs
{
    public class PagarCarritoDTO
    {
        // opcional, ej: BOOTCAMP10
        public string? Cupon { get; set; }
    }

    public class ComprobanteDTO
    {
        public bool Aprobado { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string CodigoOperacion { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal TotalPagado { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}
