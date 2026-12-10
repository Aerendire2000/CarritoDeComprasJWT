namespace CarritoDeComprasJWT.Core.DTOs
{
    public class TokenDTO
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expira { get; set; }
    }
}
