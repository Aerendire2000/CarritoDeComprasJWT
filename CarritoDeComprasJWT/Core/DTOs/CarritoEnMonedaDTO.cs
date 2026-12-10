namespace CarritoDeComprasJWT.Core.DTOs
{
    public class CarritoEnMonedaDTO
    {
        public string Moneda { get; set; } = string.Empty;
        public decimal TipoCambio { get; set; }
        public decimal TotalSoles { get; set; }
        public decimal TotalConvertido { get; set; }
        public List<CarritoVistaDTO> Detalle { get; set; } = new();
    }
}
