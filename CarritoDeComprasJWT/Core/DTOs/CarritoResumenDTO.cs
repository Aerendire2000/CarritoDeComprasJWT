namespace CarritoDeComprasJWT.Core.DTOs
{
    public class CarritoResumenDTO
    {
        public decimal TotalAPagar { get; set; }
        public List<CarritoVistaDTO> Detalle { get; set; } = new();
    }
}
