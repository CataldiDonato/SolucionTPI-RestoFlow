using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class RestoFlowDbContext : DbContext
    {
        public RestoFlowDbContext(DbContextOptions<RestoFlowDbContext> options) : base(options)
        {
        }

        // Definición de las tablas físicas en SQL Server
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<MedioDePago> MediosDePago { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<Comanda> Comandas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<PrecioProducto> PreciosProductos { get; set; }
        public DbSet<DetalleComanda> DetallesComandas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Configuración de Clave Compuesta para DetalleComanda (ComandaId + ProductoId)
            modelBuilder.Entity<DetalleComanda>()
                .HasKey(dc => new { dc.ComandaId, dc.ProductoId });

            // 2. Configuración de Clave Compuesta para PrecioProducto (ProductoId + FechaDesde)
            modelBuilder.Entity<PrecioProducto>()
                .HasKey(pp => new { pp.ProductoId, pp.FechaDesde });

            // 3. Relación Muchos a Muchos entre Mesa y Reserva
            modelBuilder.Entity<Mesa>()
                .HasMany(m => m.Reservas)
                .WithMany(r => r.Mesas)
                .UsingEntity(j => j.ToTable("MesaReserva"));

            // 4. Reglas de borrado para evitar conflictos en SQL Server
            modelBuilder.Entity<Comanda>()
                .HasOne(c => c.Mesa)
                .WithMany(m => m.Comandas)
                .HasForeignKey(c => c.MesaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleComanda>()
                .HasOne(dc => dc.Comanda)
                .WithMany(c => c.DetallesComandas)
                .HasForeignKey(dc => dc.ComandaId)
                .OnDelete(DeleteBehavior.Cascade);

            // 5. --- SEMBRADO DE DATOS (SEED DATA) --- [1]

            // Usuarios (Admin y Mozo para cumplir el requisito de 2 roles)
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = 1,
                    Nombre = "Administrador RestoFlow",
                    Email = "admin@restoflow.com",
                    Contrasenia = PasswordHasher.Hash("admin123"),
                    Rol = RolUsuario.Administrador
                },
                new Usuario
                {
                    Id = 2,
                    Nombre = "Mozo Salón",
                    Email = "mozo@restoflow.com",
                    Contrasenia = PasswordHasher.Hash("mozo123"),
                    Rol = RolUsuario.Mozo
                }
            );

            // Mesas iniciales para el salón
            modelBuilder.Entity<Mesa>().HasData(
                new { Id = 1, Capacidad = 2 },
                new { Id = 2, Capacidad = 4 },
                new { Id = 3, Capacidad = 4 },
                new { Id = 4, Capacidad = 6 }
            );
        }
    }
}