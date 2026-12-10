namespace CarritoDeComprasJWT.Core.DTOs
{
    /// <summary>
    /// Carrito con el total convertido a otra moneda.
    /// </summary>
    public class CarritoEnMonedaDTO
    {
        public string Moneda { get; set; } = string.Empty;
        /// <summary>
        /// Cuanto vale 1 sol en la moneda pedida.
        /// </summary>
        public decimal TipoCambio { get; set; }
        public decimal TotalSoles { get; set; }
        public decimal TotalConvertido { get; set; }
        public List<CarritoVistaDTO> Detalle { get; set; } = new();
    }
}
