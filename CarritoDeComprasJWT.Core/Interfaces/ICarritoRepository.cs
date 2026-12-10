using CarritoDeComprasJWT.Core.DTOs;

namespace CarritoDeComprasJWT.Core.Interfaces
{
    // Contrato del repositorio: el Core solo define QUE operaciones existen,
    // no sabe si por detras se usa EF Core, Dapper u otra base de datos
    public interface ICarritoRepository
    {
        Task<List<CarritoVistaDTO>> ObtenerPorUsuarioAsync(int usuarioId);
        Task AgregarItemAsync(int usuarioId, int productoId, int cantidad);
        Task<bool> ActualizarCantidadAsync(int usuarioId, int productoId, int nuevaCantidad);
        Task<bool> EliminarItemAsync(int usuarioId, int productoId);
        Task VaciarCarritoAsync(int usuarioId);
    }
}
