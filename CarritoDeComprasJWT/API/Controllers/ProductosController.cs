using CarritoDeComprasJWT.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarritoDeComprasJWT.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoRepository _productoRepository;

        public ProductosController(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        // Cualquiera puede ver los productos (Autenticado o no)
        [HttpGet("catalogo")]
        public async Task<IActionResult> GetProductos()
        {
            return Ok(await _productoRepository.ObtenerCatalogoAsync());
        }

        // Solo el Administrador puede borrar productos
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            bool eliminado = await _productoRepository.EliminarAsync(id);
            if (!eliminado) return NotFound("El producto no existe.");

            return Ok(new { Mensaje = $"Producto {id} eliminado exitosamente." });
        }
    }
}
