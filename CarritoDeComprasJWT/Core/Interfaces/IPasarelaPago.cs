using CarritoDeComprasJWT.Core.DTOs;

namespace CarritoDeComprasJWT.Core.Interfaces
{
    // Interfaz adicional: pasarela de pago.
    // Tiene varias implementaciones (Yape, Tarjeta) registradas con clave (keyed services)
    public interface IPasarelaPago
    {
        string Nombre { get; }
        Task<ComprobanteDTO> ProcesarCobroAsync(decimal monto);
    }
}
