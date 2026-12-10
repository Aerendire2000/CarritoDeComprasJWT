using CarritoDeComprasJWT.Core.DTOs;

namespace CarritoDeComprasJWT.Core.Interfaces
{
    // Interfaz adicional 2: capa de servicio con la logica de negocio del carrito
    public interface ICarritoService
    {
        Task<CarritoResumenDTO> VerCarritoAsync(int usuarioId);
        Task<(CarritoEnMonedaDTO? Carrito, string? Error)> VerCarritoEnMonedaAsync(int usuarioId, string moneda, CancellationToken cancellationToken);
        Task<ResultadoServicio> AgregarProductoAsync(int usuarioId, AgregarItemDTO dto);
        Task<ResultadoServicio> ActualizarCantidadAsync(int usuarioId, int productoId, int nuevaCantidad);
        Task<ResultadoServicio> RemoverProductoAsync(int usuarioId, int productoId);

        // la pasarela llega como parametro: puede ser Yape, Tarjeta o cualquier otra
        Task<(ComprobanteDTO? Comprobante, string? Error)> PagarAsync(int usuarioId, string? cupon, IPasarelaPago pasarela);
    }
}
