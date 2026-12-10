using CarritoDeComprasJWT.Core.Interfaces;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace CarritoDeComprasJWT.Infrastructure.ExternalApis
{
    // consume la API publica https://open.er-api.com (no necesita API key)
    public class TipoCambioService : ITipoCambioService
    {
        private readonly HttpClient _httpClient;
        private readonly ProviderOptions _opciones;

        public TipoCambioService(HttpClient httpClient, IOptions<ExternalApisOptions> opciones)
        {
            _httpClient = httpClient;
            _opciones = opciones.Value.TipoCambio;
        }

        public async Task<decimal?> ObtenerTipoCambioAsync(string monedaDestino, CancellationToken cancellationToken)
        {
            var url = $"{_opciones.BaseUrl.TrimEnd('/')}/latest/PEN";

            using var respuesta = await _httpClient.GetAsync(url, cancellationToken);
            respuesta.EnsureSuccessStatusCode();

            using var stream = await respuesta.Content.ReadAsStreamAsync(cancellationToken);
            using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var raiz = json.RootElement;

            if (raiz.GetProperty("result").GetString() != "success")
                throw new HttpRequestException("La API de tipo de cambio no respondio correctamente.");

            if (!raiz.GetProperty("rates").TryGetProperty(monedaDestino.ToUpper(), out var tasa))
                return null;

            return tasa.GetDecimal();
        }
    }
}
