using CarritoDeComprasJWT.Core.Services;
using CarritoDeComprasJWT.Infrastructure.Pagos;

namespace CarritoDeComprasJWT.Tests
{
    // Estas clases no tienen dependencias, por eso se prueban sin mocks
    public class CuponServiceTests
    {
        private readonly CuponService _cupones = new();

        [Theory]
        [InlineData("BOOTCAMP10", 1000.99, 100.10)]
        [InlineData("NAVIDAD20", 500, 100)]
        [InlineData("bootcamp10", 200, 20)] // no importa mayusculas o minusculas
        public void CalcularDescuento_CuponValido_DevuelveElPorcentajeRedondeado(string cupon, decimal subtotal, decimal esperado)
        {
            var descuento = _cupones.CalcularDescuento(cupon, subtotal);

            Assert.Equal(esperado, descuento);
        }

        [Fact]
        public void CalcularDescuento_CuponQueNoExiste_DevuelveNull()
        {
            var descuento = _cupones.CalcularDescuento("GRATIS100", 300m);

            Assert.Null(descuento);
        }
    }

    public class PagoYapeServiceTests
    {
        private readonly PagoYapeService _yape = new();

        [Theory]
        [InlineData(1)]
        [InlineData(250.50)]
        [InlineData(500)] // el limite justo si se acepta
        public async Task ProcesarCobro_MontoHasta500_SeAprueba(decimal monto)
        {
            var comprobante = await _yape.ProcesarCobroAsync(monto);

            Assert.True(comprobante.Aprobado);
            Assert.Equal(monto, comprobante.TotalPagado);
            Assert.StartsWith("YAPE-", comprobante.CodigoOperacion);
        }

        [Fact]
        public async Task ProcesarCobro_MontoMayorA500_SeRechazaYNoCobraNada()
        {
            var comprobante = await _yape.ProcesarCobroAsync(500.01m);

            Assert.False(comprobante.Aprobado);
            Assert.Equal(0m, comprobante.TotalPagado);
            Assert.Empty(comprobante.CodigoOperacion);
        }
    }

    public class PagoTarjetaServiceTests
    {
        [Fact]
        public async Task ProcesarCobro_Tarjeta_SiempreApruebaYGeneraCodigo()
        {
            var tarjeta = new PagoTarjetaService();

            var comprobante = await tarjeta.ProcesarCobroAsync(2500m);

            Assert.True(comprobante.Aprobado);
            Assert.Equal("Tarjeta", comprobante.MetodoPago);
            Assert.Equal(2500m, comprobante.TotalPagado);
            Assert.Matches("^TRJ-[0-9A-F]{8}$", comprobante.CodigoOperacion);
        }
    }
}
