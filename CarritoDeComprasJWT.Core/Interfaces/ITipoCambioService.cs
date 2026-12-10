namespace CarritoDeComprasJWT.Core.Interfaces
{
    // API externa: tipo de cambio desde soles (PEN) a otra moneda
    public interface ITipoCambioService
    {
        // devuelve cuanto vale 1 sol en la moneda pedida, o null si la moneda no existe
        Task<decimal?> ObtenerTipoCambioAsync(string monedaDestino, CancellationToken cancellationToken);
    }
}
