using CarritoDeComprasJWT.Core.DTOs;
using CarritoDeComprasJWT.Core.Models;

namespace CarritoDeComprasJWT.Core.Interfaces
{
    // generar el JWT se saca del AuthController
    public interface ITokenService
    {
        TokenDTO GenerarToken(Usuario usuario);
    }
}
