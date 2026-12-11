using CarritoDeComprasJWT.Core.DTOs;
using CarritoDeComprasJWT.Core.Interfaces;
using CarritoDeComprasJWT.Core.Models;
using CarritoDeComprasJWT.Core.Services;
using Moq;

namespace CarritoDeComprasJWT.Tests
{
    // Pruebas de la capa de servicio del carrito.
    // Los repositorios, cupones, tipo de cambio y pasarela son mocks,
    // asi no se usa la base de datos ni internet.
    public class CarritoServiceTests
    {
        private readonly Mock<ICarritoRepository> _carritoRepo = new();
        private readonly Mock<IProductoRepository> _productoRepo = new();
        private readonly Mock<ICuponService> _cuponService = new();
        private readonly Mock<ITipoCambioService> _tipoCambio = new();
        private readonly Mock<IPasarelaPago> _pasarela = new();
        private readonly CarritoService _service;

        private const int UsuarioId = 1;

        public CarritoServiceTests()
        {
            _service = new CarritoService(_carritoRepo.Object, _productoRepo.Object,
                _cuponService.Object, _tipoCambio.Object);
        }

        // metodo de ayuda para armar una linea del carrito
        private static CarritoVistaDTO Item(int productoId, decimal precio, int cantidad)
        {
            return new CarritoVistaDTO
            {
                ProductoId = productoId,
                ProductoNombre = "Producto " + productoId,
                PrecioUnitario = precio,
                Cantidad = cantidad,
                Subtotal = precio * cantidad
            };
        }

        private void CarritoConItems(params CarritoVistaDTO[] items)
        {
            _carritoRepo.Setup(r => r.ObtenerPorUsuarioAsync(UsuarioId)).ReturnsAsync(items.ToList());
        }

        // ---------- Ver carrito ----------

        [Fact]
        public async Task VerCarrito_ConVariosItems_SumaLosSubtotales()
        {
            // Arrange
            CarritoConItems(Item(1, 1000.99m, 1), Item(3, 15.49m, 2));

            // Act
            var resumen = await _service.VerCarritoAsync(UsuarioId);

            // Assert
            Assert.Equal(1031.97m, resumen.TotalAPagar);
            Assert.Equal(2, resumen.Detalle.Count);
        }

        [Fact]
        public async Task VerCarrito_SinItems_TotalEsCero()
        {
            CarritoConItems();

            var resumen = await _service.VerCarritoAsync(UsuarioId);

            Assert.Equal(0m, resumen.TotalAPagar);
            Assert.Empty(resumen.Detalle);
        }

        // ---------- Agregar producto ----------

        [Fact]
        public async Task AgregarProducto_ProductoNoExiste_DevuelveNoEncontrado()
        {
            // Arrange
            _productoRepo.Setup(p => p.ObtenerPorIdAsync(99)).ReturnsAsync((Producto?)null);

            // Act
            var resultado = await _service.AgregarProductoAsync(UsuarioId, new AgregarItemDTO { ProductoId = 99, Cantidad = 1 });

            // Assert
            Assert.True(resultado.NoEncontrado);
            Assert.False(resultado.Exito);
            _carritoRepo.Verify(r => r.AgregarItemAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task AgregarProducto_ConStockSuficiente_LoGuardaUnaVez()
        {
            // Arrange
            _productoRepo.Setup(p => p.ObtenerPorIdAsync(2))
                .ReturnsAsync(new Producto { Id = 2, Nombre = "Celular", Precio = 650m, Stock = 40 });
            CarritoConItems();

            // Act
            var resultado = await _service.AgregarProductoAsync(UsuarioId, new AgregarItemDTO { ProductoId = 2, Cantidad = 3 });

            // Assert
            Assert.True(resultado.Exito);
            _carritoRepo.Verify(r => r.AgregarItemAsync(UsuarioId, 2, 3), Times.Once);
        }

        [Fact]
        public async Task AgregarProducto_SuperaElStockContandoLoQueYaHayEnElCarrito_DevuelveError()
        {
            // Arrange: hay 5 de stock y el usuario ya tiene 4 en su carrito
            _productoRepo.Setup(p => p.ObtenerPorIdAsync(4))
                .ReturnsAsync(new Producto { Id = 4, Nombre = "Mochila", Precio = 89.90m, Stock = 5 });
            CarritoConItems(Item(4, 89.90m, 4));

            // Act: quiere agregar 2 mas (4 + 2 = 6 > 5)
            var resultado = await _service.AgregarProductoAsync(UsuarioId, new AgregarItemDTO { ProductoId = 4, Cantidad = 2 });

            // Assert
            Assert.False(resultado.Exito);
            Assert.Contains("Stock insuficiente", resultado.Mensaje);
            _carritoRepo.Verify(r => r.AgregarItemAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-5)]
        public async Task AgregarProducto_CantidadInvalida_DevuelveErrorYNoConsultaNiGuarda(int cantidad)
        {
            var resultado = await _service.AgregarProductoAsync(UsuarioId, new AgregarItemDTO { ProductoId = 1, Cantidad = cantidad });

            Assert.False(resultado.Exito);
            Assert.Equal("La cantidad debe ser mayor a cero.", resultado.Mensaje);
            _productoRepo.Verify(p => p.ObtenerPorIdAsync(It.IsAny<int>()), Times.Never);
            _carritoRepo.Verify(r => r.AgregarItemAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        // ---------- Actualizar y remover ----------

        [Fact]
        public async Task ActualizarCantidad_MayorAlStock_NoActualiza()
        {
            _productoRepo.Setup(p => p.ObtenerPorIdAsync(4))
                .ReturnsAsync(new Producto { Id = 4, Nombre = "Mochila", Precio = 89.90m, Stock = 5 });

            var resultado = await _service.ActualizarCantidadAsync(UsuarioId, 4, 10);

            Assert.False(resultado.Exito);
            _carritoRepo.Verify(r => r.ActualizarCantidadAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task ActualizarCantidad_ProductoQueNoEstaEnElCarrito_DevuelveNoEncontrado()
        {
            _productoRepo.Setup(p => p.ObtenerPorIdAsync(3))
                .ReturnsAsync(new Producto { Id = 3, Nombre = "Cuaderno", Precio = 15.49m, Stock = 75 });
            _carritoRepo.Setup(r => r.ActualizarCantidadAsync(UsuarioId, 3, 2)).ReturnsAsync(false);

            var resultado = await _service.ActualizarCantidadAsync(UsuarioId, 3, 2);

            Assert.True(resultado.NoEncontrado);
            Assert.Equal("El producto no está en tu carrito.", resultado.Mensaje);
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(false, false)]
        public async Task RemoverProducto_DevuelveExitoSegunLoQueRespondaElRepositorio(bool eliminado, bool exitoEsperado)
        {
            _carritoRepo.Setup(r => r.EliminarItemAsync(UsuarioId, 1)).ReturnsAsync(eliminado);

            var resultado = await _service.RemoverProductoAsync(UsuarioId, 1);

            Assert.Equal(exitoEsperado, resultado.Exito);
        }

        // ---------- Pagar ----------

        [Fact]
        public async Task Pagar_CarritoVacio_DevuelveErrorYNoLlamaALaPasarela()
        {
            CarritoConItems();

            var (comprobante, error) = await _service.PagarAsync(UsuarioId, null, _pasarela.Object);

            Assert.Null(comprobante);
            Assert.Equal("Tu carrito está vacío.", error);
            _pasarela.Verify(p => p.ProcesarCobroAsync(It.IsAny<decimal>()), Times.Never);
        }

        [Fact]
        public async Task Pagar_CuponInvalido_DevuelveErrorYNoCobra()
        {
            CarritoConItems(Item(2, 650m, 1));
            _cuponService.Setup(c => c.CalcularDescuento("GRATIS100", 650m)).Returns((decimal?)null);

            var (comprobante, error) = await _service.PagarAsync(UsuarioId, "GRATIS100", _pasarela.Object);

            Assert.Null(comprobante);
            Assert.Contains("GRATIS100", error);
            _pasarela.Verify(p => p.ProcesarCobroAsync(It.IsAny<decimal>()), Times.Never);
        }

        [Fact]
        public async Task Pagar_ConCuponValido_CobraElMontoConDescuentoYVaciaElCarrito()
        {
            // Arrange: 1000 de subtotal, el cupon descuenta 100
            CarritoConItems(Item(1, 1000m, 1));
            _cuponService.Setup(c => c.CalcularDescuento("BOOTCAMP10", 1000m)).Returns(100m);
            _pasarela.Setup(p => p.ProcesarCobroAsync(900m))
                .ReturnsAsync(new ComprobanteDTO { Aprobado = true, TotalPagado = 900m });

            // Act
            var (comprobante, error) = await _service.PagarAsync(UsuarioId, "BOOTCAMP10", _pasarela.Object);

            // Assert
            Assert.Null(error);
            Assert.NotNull(comprobante);
            Assert.Equal(1000m, comprobante.Subtotal);
            Assert.Equal(100m, comprobante.Descuento);
            _pasarela.Verify(p => p.ProcesarCobroAsync(900m), Times.Once);
            _carritoRepo.Verify(r => r.VaciarCarritoAsync(UsuarioId), Times.Once);
        }

        [Fact]
        public async Task Pagar_PasarelaRechazaElPago_NoVaciaElCarrito()
        {
            CarritoConItems(Item(2, 650m, 1));
            _pasarela.Setup(p => p.ProcesarCobroAsync(650m))
                .ReturnsAsync(new ComprobanteDTO { Aprobado = false, Mensaje = "Rechazado" });

            var (comprobante, error) = await _service.PagarAsync(UsuarioId, null, _pasarela.Object);

            Assert.Null(error);
            Assert.False(comprobante!.Aprobado);
            _carritoRepo.Verify(r => r.VaciarCarritoAsync(It.IsAny<int>()), Times.Never);
        }

        // ---------- Ver carrito en otra moneda (API externa) ----------

        [Fact]
        public async Task VerCarritoEnMoneda_ConvierteElTotalYRedondeaADosDecimales()
        {
            CarritoConItems(Item(3, 15.49m, 4)); // 61.96 soles
            _tipoCambio.Setup(t => t.ObtenerTipoCambioAsync("usd", It.IsAny<CancellationToken>()))
                .ReturnsAsync(0.288538m);

            var (carrito, error) = await _service.VerCarritoEnMonedaAsync(UsuarioId, "usd", CancellationToken.None);

            Assert.Null(error);
            Assert.Equal("USD", carrito!.Moneda);
            Assert.Equal(61.96m, carrito.TotalSoles);
            Assert.Equal(17.88m, carrito.TotalConvertido);
        }

        [Fact]
        public async Task VerCarritoEnMoneda_MonedaQueNoExiste_DevuelveError()
        {
            CarritoConItems(Item(1, 100m, 1));
            _tipoCambio.Setup(t => t.ObtenerTipoCambioAsync("XYZ", It.IsAny<CancellationToken>()))
                .ReturnsAsync((decimal?)null);

            var (carrito, error) = await _service.VerCarritoEnMonedaAsync(UsuarioId, "XYZ", CancellationToken.None);

            Assert.Null(carrito);
            Assert.Equal("La moneda XYZ no existe.", error);
        }

        [Fact]
        public async Task VerCarritoEnMoneda_CarritoVacio_NoConsultaLaApiExterna()
        {
            CarritoConItems();

            var (carrito, error) = await _service.VerCarritoEnMonedaAsync(UsuarioId, "USD", CancellationToken.None);

            Assert.Null(carrito);
            Assert.NotNull(error);
            _tipoCambio.Verify(t => t.ObtenerTipoCambioAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
