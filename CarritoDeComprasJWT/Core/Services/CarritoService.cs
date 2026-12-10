using CarritoDeComprasJWT.Core.DTOs;
using CarritoDeComprasJWT.Core.Interfaces;

namespace CarritoDeComprasJWT.Core.Services
{
    // Capa de servicio: aqui van las reglas de negocio del carrito.
    // Es C# puro, no usa EF Core ni Dapper, solo las interfaces de los repositorios
    // (Inversion de dependencias)
    public class CarritoService : ICarritoService
    {
        private readonly ICarritoRepository _carritoRepository;
        private readonly IProductoRepository _productoRepository;

        public CarritoService(ICarritoRepository carritoRepository, IProductoRepository productoRepository)
        {
            _carritoRepository = carritoRepository;
            _productoRepository = productoRepository;
        }

        public async Task<CarritoResumenDTO> VerCarritoAsync(int usuarioId)
        {
            var items = await _carritoRepository.ObtenerPorUsuarioAsync(usuarioId);
            return new CarritoResumenDTO
            {
                TotalAPagar = items.Sum(i => i.Subtotal),
                Detalle = items
            };
        }

        public async Task<ResultadoServicio> AgregarProductoAsync(int usuarioId, AgregarItemDTO dto)
        {
            var producto = await _productoRepository.ObtenerPorIdAsync(dto.ProductoId);
            if (producto == null)
                return ResultadoServicio.NoExiste("El producto no existe.");

            // no se puede pedir mas de lo que hay en stock
            var items = await _carritoRepository.ObtenerPorUsuarioAsync(usuarioId);
            int cantidadActual = items.FirstOrDefault(i => i.ProductoId == dto.ProductoId)?.Cantidad ?? 0;
            if (cantidadActual + dto.Cantidad > producto.Stock)
                return ResultadoServicio.Error($"Stock insuficiente. Disponible: {producto.Stock}, en tu carrito: {cantidadActual}.");

            await _carritoRepository.AgregarItemAsync(usuarioId, dto.ProductoId, dto.Cantidad);
            return ResultadoServicio.Ok("Item agregado exitosamente.");
        }

        public async Task<ResultadoServicio> ActualizarCantidadAsync(int usuarioId, int productoId, int nuevaCantidad)
        {
            var producto = await _productoRepository.ObtenerPorIdAsync(productoId);
            if (producto == null)
                return ResultadoServicio.NoExiste("El producto no existe.");

            if (nuevaCantidad > producto.Stock)
                return ResultadoServicio.Error($"Stock insuficiente. Disponible: {producto.Stock}.");

            bool actualizado = await _carritoRepository.ActualizarCantidadAsync(usuarioId, productoId, nuevaCantidad);
            return actualizado
                ? ResultadoServicio.Ok("Cantidad actualizada.")
                : ResultadoServicio.NoExiste("El producto no está en tu carrito.");
        }

        public async Task<ResultadoServicio> RemoverProductoAsync(int usuarioId, int productoId)
        {
            bool eliminado = await _carritoRepository.EliminarItemAsync(usuarioId, productoId);
            return eliminado
                ? ResultadoServicio.Ok("Producto eliminado del carrito.")
                : ResultadoServicio.NoExiste("El producto no está en tu carrito.");
        }
    }
}
