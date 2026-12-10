using CarritoDeComprasJWT.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CarritoDeComprasJWT.Infrastructure.Data
{
    /// <summary>
    /// Representa la sesión de acceso de Entity Framework Core a la base de datos de la tienda.
    /// </summary>
    public class AppDbContext: DbContext
    {
        /// <summary>
        /// Inicializa el contexto con las opciones configuradas por la aplicación.
        /// </summary>
        /// <param name="options">Opciones como el proveedor y la cadena de conexión.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        /// <summary>
        /// Roles disponibles para los usuarios.
        /// </summary>
        public DbSet<Rol> Roles { get; set; } = null!;

        /// <summary>
        /// Usuarios registrados en la aplicación.
        /// </summary>
        public DbSet<Usuario> Usuarios { get; set; } = null!;

        /// <summary>
        /// Catálogo de productos disponibles.
        /// </summary>
        public DbSet<Producto> Productos { get; set; } = null!;

        /// <summary>
        /// Carritos de compra creados por los usuarios.
        /// </summary>
        public DbSet<Carrito> Carritos { get; set; } = null!;

        /// <summary>
        /// Líneas que relacionan carritos con productos y cantidades.
        /// </summary>
        public DbSet<CarritoItem> CarritoItems { get; set; } = null!;

        /// <summary>
        /// Configura relaciones, restricciones, índices y datos iniciales del modelo.
        /// </summary>
        /// <param name="modelBuilder">Constructor utilizado para configurar el modelo de EF Core.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Datos iniciales para que la aplicación disponga de roles y productos al crear la base de datos.
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Cliente" },
                new Rol { Id = 2, Nombre = "Administrador" }
            );

            modelBuilder.Entity<Producto>().HasData(
                new Producto { Id = 1, Nombre = "Television", Precio = 1000.99m, Stock = 100 },
                new Producto { Id = 2, Nombre = "Mantequilla", Precio = 4.99m, Stock = 50 },
                new Producto { Id = 3, Nombre = "Cuaderno", Precio = 15.49m, Stock = 75 },
                new Producto { Id = 4, Nombre = "Pollo Roaster", Precio = 49.49m, Stock = 13 }
            );

            // Define dos decimales para evitar pérdidas de precisión en importes monetarios.
            modelBuilder.Entity<Producto>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);


            // Un carrito puede contener muchas líneas; al eliminarlo, se eliminan sus líneas.
            modelBuilder.Entity<CarritoItem>()
                .HasOne(ci => ci.Carrito)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CarritoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Un producto puede aparecer en muchas líneas de carritos diferentes.
            modelBuilder.Entity<CarritoItem>()
                .HasOne(ci => ci.Producto)
                .WithMany()
                .HasForeignKey(ci => ci.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);
            // Un usuario puede tener un carrito; al eliminarlo, también se elimina su carrito.
            modelBuilder.Entity<Carrito>()
                .HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Cada usuario debe estar asociado a un rol.
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany()
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Cascade);
            // Evita repetir el mismo producto en varias líneas del mismo carrito.
            modelBuilder.Entity<CarritoItem>()
                .HasIndex(ci => new { ci.CarritoId, ci.ProductoId })
                .IsUnique();

            // El correo identifica de forma única a cada usuario.
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Evita duplicar nombres de roles.
            modelBuilder.Entity<Rol>()
                .HasIndex(r => r.Nombre)
                .IsUnique();
        }
    }
}
