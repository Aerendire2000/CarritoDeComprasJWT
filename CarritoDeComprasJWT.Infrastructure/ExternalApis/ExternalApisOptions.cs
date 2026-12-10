namespace CarritoDeComprasJWT.Infrastructure.ExternalApis
{
    // se llena con la seccion "ExternalApis" del appsettings.json
    public class ExternalApisOptions
    {
        public const string SectionName = "ExternalApis";

        public ProviderOptions TipoCambio { get; set; } = new();
    }

    // opciones comunes de un proveedor externo
    public class ProviderOptions
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty; // vacio si la API no pide key
    }
}
