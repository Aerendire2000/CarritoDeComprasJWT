using CarritoDeComprasJWT.Core.Interfaces;
using CarritoDeComprasJWT.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarritoDeComprasJWT.Controllers
{
    /// <summary>
    /// Catalogo de productos de la tienda.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoRepository _productoRepository;

        public ProductosController(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        /// <summary>
        /// Lista todos los productos. No necesita token.
        /// </summary>
        /// <response code="200">Lista de productos.</response>
        [HttpGet("catalogo")]
        [ProducesResponseType(typeof(List<Producto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductos()
        {
            return Ok(await _productoRepository.ObtenerCatalogoAsync());
        }

        /// <summary>
        /// Elimina un producto. Solo para el rol Administrador.
        /// </summary>
        /// <param name="id">Id del producto.</param>
        /// <response code="200">Producto eliminado.</response>
        /// <response code="401">Falta el token o expiro.</response>
        /// <response code="403">El usuario no es Administrador.</response>
        /// <response code="404">El producto no existe.</response>
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            bool eliminado = await _productoRepository.EliminarAsync(id);
            if (!eliminado) return NotFound("El producto no existe.");

            return Ok(new { Mensaje = $"Producto {id} eliminado exitosamente." });
        }
    }
}
