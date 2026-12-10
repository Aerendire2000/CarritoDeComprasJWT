using CarritoDeComprasJWT.Core.DTOs;
using CarritoDeComprasJWT.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarritoDeComprasJWT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // Solo clientes pueden operar el carrito
    [Authorize(Roles = "Cliente")]
    public class CarritoController : ControllerBase
    {
        // el controlador ya no usa el DbContext ni Dapper, solo el servicio
        private readonly ICarritoService _carritoService;

        public CarritoController(ICarritoService carritoService)
        {
            _carritoService = carritoService;
        }

        private int UsuarioId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        [HttpGet("mis-items")]
        public async Task<IActionResult> VerMiCarrito()
        {
            var carrito = await _carritoService.VerCarritoAsync(UsuarioId);

            if (!carrito.Detalle.Any()) return Ok(new { Mensaje = "Tu carrito está vacío." });

            return Ok(carrito);
        }

        // usa la API externa de tipo de cambio, ej: api/carrito/mis-items/USD
        [HttpGet("mis-items/{moneda}")]
        public async Task<IActionResult> VerMiCarritoEnMoneda(string moneda, CancellationToken cancellationToken)
        {
            try
            {
                var (carrito, error) = await _carritoService.VerCarritoEnMonedaAsync(UsuarioId, moneda, cancellationToken);
                if (error != null) return BadRequest(error);
                return Ok(carrito);
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No se pudo consultar el tipo de cambio, intenta mas tarde.");
            }
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> AgregarProducto([FromBody] AgregarItemDTO dto)
        {
            var resultado = await _carritoService.AgregarProductoAsync(UsuarioId, dto);
            return Responder(resultado);
        }

        [HttpPut("actualizar-cantidad/{productoId}")]
        public async Task<IActionResult> ActualizarCantidad(int productoId, [FromBody] ActualizarItemDTO dto)
        {
            var resultado = await _carritoService.ActualizarCantidadAsync(UsuarioId, productoId, dto.NuevaCantidad);
            return Responder(resultado);
        }

        [HttpDelete("remover/{productoId}")]
        public async Task<IActionResult> RemoverItem(int productoId)
        {
            var resultado = await _carritoService.RemoverProductoAsync(UsuarioId, productoId);
            return Responder(resultado);
        }

        // Inyeccion selectiva: [FromKeyedServices] pide la implementacion por su clave
        [HttpPost("pagar/yape")]
        public async Task<IActionResult> PagarConYape([FromBody] PagarCarritoDTO dto,
            [FromKeyedServices("yape")] IPasarelaPago pasarela)
        {
            return await Pagar(dto, pasarela);
        }

        [HttpPost("pagar/tarjeta")]
        public async Task<IActionResult> PagarConTarjeta([FromBody] PagarCarritoDTO dto,
            [FromKeyedServices("tarjeta")] IPasarelaPago pasarela)
        {
            return await Pagar(dto, pasarela);
        }

        private async Task<IActionResult> Pagar(PagarCarritoDTO dto, IPasarelaPago pasarela)
        {
            var (comprobante, error) = await _carritoService.PagarAsync(UsuarioId, dto.Cupon, pasarela);
            if (error != null) return BadRequest(error);
            if (!comprobante!.Aprobado) return UnprocessableEntity(comprobante);

            return Ok(comprobante);
        }

        private IActionResult Responder(ResultadoServicio resultado)
        {
            if (resultado.Exito) return Ok(new { resultado.Mensaje });
            if (resultado.NoEncontrado) return NotFound(resultado.Mensaje);
            return BadRequest(resultado.Mensaje);
        }
    }
}
