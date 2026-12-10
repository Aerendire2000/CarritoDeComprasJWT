using Microsoft.Extensions.Configuration;
using CarritoDeComprasJWT.Core.DTOs;
using CarritoDeComprasJWT.Core.Interfaces;
using CarritoDeComprasJWT.Core.Models;
using CarritoDeComprasJWT.Infrastructure.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CarritoDeComprasJWT.Infrastructure.Repositories
{
    // Implementacion del repositorio (el "como se hace"):
    // lecturas con Dapper y escrituras con EF Core, igual que en el proyecto base
    public class CarritoRepository : ICarritoRepository
    {
        private readonly AppDbContext _context;
        private readonly string _connectionString;

        public CarritoRepository(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        // LECTURA (DAPPER)
        public async Task<List<CarritoVistaDTO>> ObtenerPorUsuarioAsync(int usuarioId)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"
                SELECT 
                    p.Id AS ProductoId,
                    p.Nombre AS ProductoNombre, 
                    p.Precio AS PrecioUnitario,
                    ci.Cantidad, 
                    (ci.Cantidad * p.Precio) AS Subtotal
                FROM CarritoItems ci
                INNER JOIN Carritos c ON ci.CarritoId = c.Id
                INNER JOIN Productos p ON ci.ProductoId = p.Id
                WHERE c.UsuarioId = @UsuarioId";

            var items = await connection.QueryAsync<CarritoVistaDTO>(sql, new { UsuarioId = usuarioId });
            return items.ToList();
        }

        // ESCRITURA (EF CORE)
        public async Task AgregarItemAsync(int usuarioId, int productoId, int cantidad)
        {
            var carrito = await _context.Carritos.Include(c => c.Items).FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

            if (carrito == null)
            {
                carrito = new Carrito { UsuarioId = usuarioId, FechaCreacion = DateTime.Now };
                _context.Carritos.Add(carrito);
            }

            var itemExistente = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);
            if (itemExistente != null)
                itemExistente.Cantidad += cantidad;
            else
                carrito.Items.Add(new CarritoItem { ProductoId = productoId, Cantidad = cantidad });

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ActualizarCantidadAsync(int usuarioId, int productoId, int nuevaCantidad)
        {
            var item = await BuscarItemAsync(usuarioId, productoId);
            if (item == null) return false;

            item.Cantidad = nuevaCantidad;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarItemAsync(int usuarioId, int productoId)
        {
            var item = await BuscarItemAsync(usuarioId, productoId);
            if (item == null) return false;

            _context.CarritoItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task VaciarCarritoAsync(int usuarioId)
        {
            var items = await _context.CarritoItems
                .Where(i => i.Carrito.UsuarioId == usuarioId)
                .ToListAsync();

            _context.CarritoItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }

        private async Task<CarritoItem?> BuscarItemAsync(int usuarioId, int productoId)
        {
            return await _context.CarritoItems
                .Include(i => i.Carrito)
                .FirstOrDefaultAsync(i => i.ProductoId == productoId && i.Carrito.UsuarioId == usuarioId);
        }
    }
}
