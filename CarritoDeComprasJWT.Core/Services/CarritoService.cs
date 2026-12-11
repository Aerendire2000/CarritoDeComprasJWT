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
        private readonly ICuponService _cuponService;
        private readonly ITipoCambioService _tipoCambioService;

        public CarritoService(ICarritoRepository carritoRepository, IProductoRepository productoRepository,
            ICuponService cuponService, ITipoCambioService tipoCambioService)
        {
            _carritoRepository = carritoRepository;
            _productoRepository = productoRepository;
            _cuponService = cuponService;
            _tipoCambioService = tipoCambioService;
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

        public async Task<(CarritoEnMonedaDTO? Carrito, string? Error)> VerCarritoEnMonedaAsync(int usuarioId, string moneda, CancellationToken cancellationToken)
        {
            var carrito = await VerCarritoAsync(usuarioId);
            if (!carrito.Detalle.Any())
                return (null, "Tu carrito está vacío.");

            var tipoCambio = await _tipoCambioService.ObtenerTipoCambioAsync(moneda, cancellationToken);
            if (tipoCambio == null)
                return (null, $"La moneda {moneda} no existe.");

            var resultado = new CarritoEnMonedaDTO
            {
                Moneda = moneda.ToUpper(),
                TipoCambio = tipoCambio.Value,
                TotalSoles = carrito.TotalAPagar,
                TotalConvertido = Math.Round(carrito.TotalAPagar * tipoCambio.Value, 2),
                Detalle = carrito.Detalle
            };
            return (resultado, null);
        }

        public async Task<ResultadoServicio> AgregarProductoAsync(int usuarioId, AgregarItemDTO dto)
        {
            // el DTO ya valida esto, pero el servicio tambien lo revisa por si se llama desde otro lado
            if (dto.Cantidad <= 0)
                return ResultadoServicio.Error("La cantidad debe ser mayor a cero.");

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
    
        public async Task<(ComprobanteDTO? Comprobante, string? Error)> PagarAsync(int usuarioId, string? cupon, IPasarelaPago pasarela)
        {
            var items = await _carritoRepository.ObtenerPorUsuarioAsync(usuarioId);
            if (!items.Any())
                return (null, "Tu carrito está vacío.");

            decimal subtotal = items.Sum(i => i.Subtotal);
            decimal descuento = 0;

            if (!string.IsNullOrWhiteSpace(cupon))
            {
                var montoCupon = _cuponService.CalcularDescuento(cupon, subtotal);
                if (montoCupon == null)
                    return (null, $"El cupón {cupon} no es válido.");
                descuento = montoCupon.Value;
            }

            var comprobante = await pasarela.ProcesarCobroAsync(subtotal - descuento);
            comprobante.Subtotal = subtotal;
            comprobante.Descuento = descuento;

            // si el pago se aprobo se vacia el carrito
            if (comprobante.Aprobado)
                await _carritoRepository.VaciarCarritoAsync(usuarioId);

            return (comprobante, null);
        }
    }
}
