using CarritoDeComprasJWT.Core.Interfaces;

namespace CarritoDeComprasJWT.Core.Services
{
    // los cupones estan en memoria y no cambian, por eso se registra como Singleton
    public class CuponService : ICuponService
    {
        private readonly Dictionary<string, decimal> _cupones = new(StringComparer.OrdinalIgnoreCase)
        {
            { "BOOTCAMP10", 0.10m },
            { "NAVIDAD20", 0.20m }
        };

        public decimal? CalcularDescuento(string codigo, decimal subtotal)
        {
            if (!_cupones.TryGetValue(codigo, out var porcentaje))
                return null;

            return Math.Round(subtotal * porcentaje, 2);
        }
    }
}
