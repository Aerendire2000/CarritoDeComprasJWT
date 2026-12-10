namespace CarritoDeComprasJWT.Core.DTOs
{
    // respuesta que devuelve el servicio al controlador
    public class ResultadoServicio
    {
        public bool Exito { get; set; }
        public bool NoEncontrado { get; set; }
        public string Mensaje { get; set; } = string.Empty;

        public static ResultadoServicio Ok(string mensaje) => new() { Exito = true, Mensaje = mensaje };
        public static ResultadoServicio NoExiste(string mensaje) => new() { NoEncontrado = true, Mensaje = mensaje };
        public static ResultadoServicio Error(string mensaje) => new() { Mensaje = mensaje };
    }
}
