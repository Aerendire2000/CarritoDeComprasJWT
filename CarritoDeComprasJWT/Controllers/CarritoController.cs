using CarritoDeComprasJWT.Core.DTOs;
using CarritoDeComprasJWT.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarritoDeComprasJWT.Controllers
{
    /// <summary>
    /// Carrito de compras del cliente logueado. Todos los endpoints piden token con rol Cliente.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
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

        /// <summary>
        /// Muestra los productos del carrito y el total a pagar en soles.
        /// </summary>
        /// <response code="200">Detalle del carrito (o mensaje si esta vacio).</response>
        /// <response code="401">Falta el token o expiro.</response>
        /// <response code="403">El usuario no es Cliente.</response>
        [HttpGet("mis-items")]
        [ProducesResponseType(typeof(CarritoResumenDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> VerMiCarrito()
        {
            var carrito = await _carritoService.VerCarritoAsync(UsuarioId);

            if (!carrito.Detalle.Any()) return Ok(new { Mensaje = "Tu carrito está vacío." });

            return Ok(carrito);
        }

        /// <summary>
        /// Muestra el carrito convertido a otra moneda usando una API externa de tipo de cambio.
        /// </summary>
        /// <param name="moneda">Codigo de la moneda, por ejemplo USD o EUR.</param>
        /// <param name="cancellationToken">Cancela la consulta si el cliente corta la peticion.</param>
        /// <response code="200">Carrito con el total convertido.</response>
        /// <response code="400">Carrito vacio o moneda inexistente.</response>
        /// <response code="401">Falta el token o expiro.</response>
        /// <response code="403">El usuario no es Cliente.</response>
        /// <response code="503">La API de tipo de cambio no respondio.</response>
        [HttpGet("mis-items/{moneda}")]
        [ProducesResponseType(typeof(CarritoEnMonedaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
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

        /// <summary>
        /// Agrega un producto al carrito. Si ya estaba, suma la cantidad.
        /// </summary>
        /// <param name="dto">Id del producto y cantidad.</param>
        /// <response code="200">Producto agregado.</response>
        /// <response code="400">Cantidad invalida o stock insuficiente.</response>
        /// <response code="401">Falta el token o expiro.</response>
        /// <response code="403">El usuario no es Cliente.</response>
        /// <response code="404">El producto no existe.</response>
        [HttpPost("agregar")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AgregarProducto([FromBody] AgregarItemDTO dto)
        {
            var resultado = await _carritoService.AgregarProductoAsync(UsuarioId, dto);
            return Responder(resultado);
        }

        /// <summary>
        /// Cambia la cantidad de un producto que ya esta en el carrito.
        /// </summary>
        /// <param name="productoId">Id del producto.</param>
        /// <param name="dto">Nueva cantidad.</param>
        /// <response code="200">Cantidad actualizada.</response>
        /// <response code="400">Cantidad invalida o stock insuficiente.</response>
        /// <response code="401">Falta el token o expiro.</response>
        /// <response code="403">El usuario no es Cliente.</response>
        /// <response code="404">El producto no esta en el carrito.</response>
        [HttpPut("actualizar-cantidad/{productoId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActualizarCantidad(int productoId, [FromBody] ActualizarItemDTO dto)
        {
            var resultado = await _carritoService.ActualizarCantidadAsync(UsuarioId, productoId, dto.NuevaCantidad);
            return Responder(resultado);
        }

        /// <summary>
        /// Quita un producto del carrito.
        /// </summary>
        /// <param name="productoId">Id del producto.</param>
        /// <response code="200">Producto quitado.</response>
        /// <response code="401">Falta el token o expiro.</response>
        /// <response code="403">El usuario no es Cliente.</response>
        /// <response code="404">El producto no esta en el carrito.</response>
        [HttpDelete("remover/{productoId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoverItem(int productoId)
        {
            var resultado = await _carritoService.RemoverProductoAsync(UsuarioId, productoId);
            return Responder(resultado);
        }

        /// <summary>
        /// Paga el carrito con Yape (maximo S/ 500). Si se aprueba, el carrito se vacia.
        /// </summary>
        /// <remarks>
        /// La pasarela se inyecta con [FromKeyedServices("yape")]. Cupones: BOOTCAMP10, NAVIDAD20.
        /// </remarks>
        /// <param name="dto">Cupon de descuento (opcional).</param>
        /// <param name="pasarela">Pasarela de pago Yape (la inyecta el contenedor).</param>
        /// <response code="200">Pago aprobado, devuelve el comprobante.</response>
        /// <response code="400">Carrito vacio o cupon invalido.</response>
        /// <response code="401">Falta el token o expiro.</response>
        /// <response code="403">El usuario no es Cliente.</response>
        /// <response code="422">Pago rechazado por la pasarela.</response>
        [HttpPost("pagar/yape")]
        [ProducesResponseType(typeof(ComprobanteDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ComprobanteDTO), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> PagarConYape([FromBody] PagarCarritoDTO dto,
            [FromKeyedServices("yape")] IPasarelaPago pasarela)
        {
            return await Pagar(dto, pasarela);
        }

        /// <summary>
        /// Paga el carrito con tarjeta. Si se aprueba, el carrito se vacia.
        /// </summary>
        /// <param name="dto">Cupon de descuento (opcional).</param>
        /// <param name="pasarela">Pasarela de pago con tarjeta (la inyecta el contenedor).</param>
        /// <response code="200">Pago aprobado, devuelve el comprobante.</response>
        /// <response code="400">Carrito vacio o cupon invalido.</response>
        /// <response code="401">Falta el token o expiro.</response>
        /// <response code="403">El usuario no es Cliente.</response>
        /// <response code="422">Pago rechazado por la pasarela.</response>
        [HttpPost("pagar/tarjeta")]
        [ProducesResponseType(typeof(ComprobanteDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ComprobanteDTO), StatusCodes.Status422UnprocessableEntity)]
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
