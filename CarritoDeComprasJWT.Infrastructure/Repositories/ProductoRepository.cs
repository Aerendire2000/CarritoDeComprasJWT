using Microsoft.Extensions.Configuration;
using CarritoDeComprasJWT.Core.Interfaces;
using CarritoDeComprasJWT.Core.Models;
using CarritoDeComprasJWT.Infrastructure.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CarritoDeComprasJWT.Infrastructure.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;
        private readonly string _connectionString;

        public ProductoRepository(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        // DAPPER: lectura rapida del catalogo
        public async Task<List<Producto>> ObtenerCatalogoAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = "SELECT Id, Nombre, Precio, Stock FROM Productos";

            var productos = await connection.QueryAsync<Producto>(sql);
            return productos.ToList();
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos.FindAsync(id);
        }

        // EF CORE: borrado
        public async Task<bool> EliminarAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return false;

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
