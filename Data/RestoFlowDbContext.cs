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

            // Usuarios (Admin y Mozo para cumplir el requisito de 2 roles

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
                },
                new Usuario
                {
                    Id = 3,
                    Nombre = "Cocinero Principal",
                    Email = "Cocinero@restoflow.com",
                    Contrasenia = PasswordHasher.Hash("cocinero123"),
                    Rol = RolUsuario.Cocinero
                }
            );

            modelBuilder.Entity<Mesa>().HasData(
               new { Id = 1, Capacidad = 2 },
               new { Id = 2, Capacidad = 4 },
               new { Id = 3, Capacidad = 4 },
               new { Id = 4, Capacidad = 6 },
               new { Id = 5, Capacidad = 8 }
           );

            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Platos Principales" },
                new Categoria { Id = 2, Nombre = "Bebidas" },
                new Categoria { Id = 3, Nombre = "Postres" }
            );

            modelBuilder.Entity<Producto>().HasData(
                new
                {
                    Id = 1,
                    Nombre = "Milanesa Napolitana con Fritas",
                    Descripcion = "Carne de ternera con salsa de tomate, jamón, queso y guarnición de papas fritas",
                    Tipo = TipoProducto.Plato,
                    CategoriaId = 1,
                    PrecioInicial = 8500f
                },
                new
                {
                    Id = 2,
                    Nombre = "Hamburguesa Doble Cheddar",
                    Descripcion = "Doble medallón de carne, queso cheddar fundido, bacon crocante y papas",
                    Tipo = TipoProducto.Plato,
                    CategoriaId = 1,
                    PrecioInicial = 7200f
                },
                new
                {
                    Id = 3,
                    Nombre = "Coca-Cola 500ml",
                    Descripcion = "Bebida gaseosa en botella",
                    Tipo = TipoProducto.Bebida,
                    CategoriaId = 2,
                    PrecioInicial = 2000f
                },
                new
                {
                    Id = 4,
                    Nombre = "Cerveza IPA 500ml",
                    Descripcion = "Cerveza artesanal rubia con notas cítricas",
                    Tipo = TipoProducto.Bebida,
                    CategoriaId = 2,
                    PrecioInicial = 3500f
                },
                new
                {
                    Id = 5,
                    Nombre = "Flan Casero Mixto",
                    Descripcion = "Flan de huevo con dulce de leche y crema",
                    Tipo = TipoProducto.Plato,
                    CategoriaId = 3,
                    PrecioInicial = 2800f
                }
            );

            modelBuilder.Entity<PrecioProducto>().HasData(
                new { ProductoId = 1, FechaDesde = new DateTime(2026, 1, 1), Precio = 8500m },
                new { ProductoId = 2, FechaDesde = new DateTime(2026, 1, 1), Precio = 7200m },
                new { ProductoId = 3, FechaDesde = new DateTime(2026, 1, 1), Precio = 2000m },
                new { ProductoId = 4, FechaDesde = new DateTime(2026, 1, 1), Precio = 3500m },
                new { ProductoId = 5, FechaDesde = new DateTime(2026, 1, 1), Precio = 2800m }
            );

            modelBuilder.Entity<Reserva>().HasData(
                new
                {
                    Id = 1,
                    Fecha = DateTime.Today.AddHours(21),
                    NombreCliente = "Carlos Tevez",
                    TelefonoCliente = "11-4567-8901",
                    Estado = EstadoReserva.Confirmada,
                    CantidadComensales = 4,
                    MotivoCancelacion = (string?)null
                },
                new
                {
                    Id = 2,
                    Fecha = DateTime.Today.AddHours(22).AddMinutes(30),
                    NombreCliente = "Lucía Méndez",
                    TelefonoCliente = "11-9876-5432",
                    Estado = EstadoReserva.Pendiente,
                    CantidadComensales = 2,
                    MotivoCancelacion = (string?)null
                },
                new
                {
                    Id = 3,
                    Fecha = DateTime.Today.AddDays(1).AddHours(21).AddMinutes(30),
                    NombreCliente = "Martín Palermo",
                    TelefonoCliente = "11-3322-1100",
                    Estado = EstadoReserva.Confirmada,
                    CantidadComensales = 6,
                    MotivoCancelacion = (string?)null
                }
            );
        }
    }
}