using CarritoDeComprasJWT.Core.DTOs;
using CarritoDeComprasJWT.Core.Interfaces;
using CarritoDeComprasJWT.Core.Models;
using CarritoDeComprasJWT.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarritoDeComprasJWT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController: ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthController(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("registro")]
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

        [HttpPost("login")]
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
