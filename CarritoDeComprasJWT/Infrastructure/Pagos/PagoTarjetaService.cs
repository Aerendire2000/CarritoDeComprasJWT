using CarritoDeComprasJWT.Core.DTOs;
using CarritoDeComprasJWT.Core.Interfaces;

namespace CarritoDeComprasJWT.Infrastructure.Pagos
{
    // simulacion del pago con tarjeta de credito o debito
    public class PagoTarjetaService : IPasarelaPago
    {
        public string Nombre => "Tarjeta";

        public Task<ComprobanteDTO> ProcesarCobroAsync(decimal monto)
        {
            var comprobante = new ComprobanteDTO
            {
                Aprobado = true,
                MetodoPago = Nombre,
                TotalPagado = monto,
                CodigoOperacion = "TRJ-" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
                Mensaje = "Pago con tarjeta aprobado.",
                Fecha = DateTime.Now
            };
            return Task.FromResult(comprobante);
        }
    }
}
