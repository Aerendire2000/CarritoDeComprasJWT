using CarritoDeComprasJWT.Core.DTOs;
using CarritoDeComprasJWT.Core.Interfaces;

namespace CarritoDeComprasJWT.Infrastructure.Pagos
{
    // simulacion del pago con Yape
    public class PagoYapeService : IPasarelaPago
    {
        private const decimal LimiteYape = 500m;

        public string Nombre => "Yape";

        public Task<ComprobanteDTO> ProcesarCobroAsync(decimal monto)
        {
            var comprobante = new ComprobanteDTO
            {
                MetodoPago = Nombre,
                Fecha = DateTime.Now
            };

            if (monto > LimiteYape)
            {
                comprobante.Aprobado = false;
                comprobante.Mensaje = $"Yape no permite pagos mayores a S/ {LimiteYape}.";
                return Task.FromResult(comprobante);
            }

            comprobante.Aprobado = true;
            comprobante.TotalPagado = monto;
            comprobante.CodigoOperacion = "YAPE-" + Random.Shared.Next(100000, 999999);
            comprobante.Mensaje = "Pago con Yape realizado.";
            return Task.FromResult(comprobante);
        }
    }
}
