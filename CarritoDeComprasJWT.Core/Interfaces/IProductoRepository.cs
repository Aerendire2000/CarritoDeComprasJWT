using CarritoDeComprasJWT.Core.Models;

namespace CarritoDeComprasJWT.Core.Interfaces
{
    // Interfaz adicional 1: repositorio de productos
    public interface IProductoRepository
    {
        Task<List<Producto>> ObtenerCatalogoAsync();
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task<bool> EliminarAsync(int id);
    }
}
