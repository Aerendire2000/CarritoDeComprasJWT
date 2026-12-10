using CarritoDeComprasJWT.Core.DTOs;
using CarritoDeComprasJWT.Core.Interfaces;
using CarritoDeComprasJWT.Core.Models;
using CarritoDeComprasJWT.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarritoDeComprasJWT.Controllers
{
    /// <summary>
    /// Registro e inicio de sesion de usuarios.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController: ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthController(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        /// <summary>
        /// Registra un nuevo usuario. La contraseña se guarda encriptada con BCrypt.
        /// </summary>
        /// <param name="registroDTO">Email, contraseña y rol (1 = Administrador, 2 = Cliente).</param>
        /// <response code="200">Usuario registrado.</response>
        /// <response code="400">Datos invalidos, correo repetido o rol inexistente.</response>
        [HttpPost("registro")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Registro([FromBody] RegistroDTO registroDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (await _context.Usuarios.AnyAsync(u => u.Email == registroDTO.Email))
            {
                return BadRequest("El correo electrónico ya está en uso.");
            }
            if (!await _context.Roles.AnyAsync(r => r.Id == registroDTO.RolId))
            {
                return BadRequest("El rol especificado no existe.");
            }
            string pwd = BCrypt.Net.BCrypt.HashPassword(registroDTO.Password);
            var nuevoUsuario = new Usuario
            {
                Email = registroDTO.Email,
                Password = pwd,
                RolId = registroDTO.RolId
            };

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Usuario registrado." });
        }

        /// <summary>
        /// Inicia sesion y devuelve el token JWT.
        /// </summary>
        /// <remarks>
        /// Copia el valor de "token" y pegalo en el boton Authorize (candado) de Swagger.
        /// </remarks>
        /// <param name="loginDTO">Email y contraseña.</param>
        /// <response code="200">Login correcto, devuelve el token.</response>
        /// <response code="400">Faltan datos.</response>
        /// <response code="401">Email o contraseña incorrectos.</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(TokenDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuario = await _context.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Email == loginDTO.Email);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(loginDTO.Password, usuario.Password))
            {
                return Unauthorized("Credenciales inválidas.");
            }

            return Ok(_tokenService.GenerarToken(usuario));
        }
    }
}
