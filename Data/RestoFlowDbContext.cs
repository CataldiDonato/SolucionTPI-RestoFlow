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

            // Importes en pesos con 2 decimales
            modelBuilder.Entity<Comanda>().Property(c => c.Total).HasPrecision(18, 2);
            modelBuilder.Entity<DetalleComanda>().Property(d => d.SubTotal).HasPrecision(18, 2);
            modelBuilder.Entity<PrecioProducto>().Property(p => p.Precio).HasPrecision(18, 2);

            // 3. Relación Muchos a Muchos entre Mesa y Reserva (con las mesas asignadas a las reservas de prueba)
            modelBuilder.Entity<Mesa>()
                .HasMany(m => m.Reservas)
                .WithMany(r => r.Mesas)
                .UsingEntity(j =>
                {
                    j.ToTable("MesaReserva");
                    j.HasData(
                        new { MesasId = 4, ReservasId = 1 },
                        new { MesasId = 1, ReservasId = 2 },
                        new { MesasId = 5, ReservasId = 3 },
                        new { MesasId = 2, ReservasId = 4 },
                        new { MesasId = 6, ReservasId = 5 },
                        new { MesasId = 9, ReservasId = 6 },
                        new { MesasId = 3, ReservasId = 7 }
                    );
                });

            // 4. Reglas de borrado: nada que tenga historial (ventas) se borra en cascada.
            //    Si se intenta, el servicio avisa con un mensaje en vez de perder datos.
            modelBuilder.Entity<Comanda>()
                .HasOne(c => c.Mesa)
                .WithMany(m => m.Comandas)
                .HasForeignKey(c => c.MesaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Comanda>()
                .HasOne(c => c.Mozo)
                .WithMany(u => u.Comandas)
                .HasForeignKey(c => c.MozoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Comanda>()
                .HasOne(c => c.MedioDePago)
                .WithMany(m => m.Comandas)
                .HasForeignKey(c => c.MedioDePagoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleComanda>()
                .HasOne(dc => dc.Comanda)
                .WithMany(c => c.DetallesComandas)
                .HasForeignKey(dc => dc.ComandaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetalleComanda>()
                .HasOne(dc => dc.Producto)
                .WithMany(p => p.DetallesComandas)
                .HasForeignKey(dc => dc.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleComanda>()
                .HasOne(dc => dc.Cocinero)
                .WithMany(u => u.DetallesComanda)
                .HasForeignKey(dc => dc.CocineroId)
                .OnDelete(DeleteBehavior.Restrict);

            // Borrar una categoría ya no borra sus productos
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // 5. --- SEMBRADO DE DATOS (SEED DATA) ---
            SembrarDatos(modelBuilder);
        }

        private static void SembrarDatos(ModelBuilder modelBuilder)
        {
            // Usuarios: un administrador, dos mozos y dos cocineros
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { Id = 1, Nombre = "Administrador RestoFlow", Email = "admin@restoflow.com", Contrasenia = PasswordHasher.Hash("admin123"), Rol = RolUsuario.Administrador },
                new Usuario { Id = 2, Nombre = "Juan Pérez", Email = "mozo@restoflow.com", Contrasenia = PasswordHasher.Hash("mozo123"), Rol = RolUsuario.Mozo },
                new Usuario { Id = 3, Nombre = "Marta Gómez", Email = "cocinero@restoflow.com", Contrasenia = PasswordHasher.Hash("cocinero123"), Rol = RolUsuario.Cocinero },
                new Usuario { Id = 4, Nombre = "Lucía Fernández", Email = "lucia@restoflow.com", Contrasenia = PasswordHasher.Hash("mozo123"), Rol = RolUsuario.Mozo },
                new Usuario { Id = 5, Nombre = "Diego Romero", Email = "diego@restoflow.com", Contrasenia = PasswordHasher.Hash("cocinero123"), Rol = RolUsuario.Cocinero }
            );

            modelBuilder.Entity<MedioDePago>().HasData(
                new { Id = 1, Tipo = TipoPago.Efectivo },
                new { Id = 2, Tipo = TipoPago.Transferencia },
                new { Id = 3, Tipo = TipoPago.Tarjeta }
            );

            int[] capacidades = { 2, 4, 4, 6, 8, 2, 4, 4, 6, 2 };
            modelBuilder.Entity<Mesa>().HasData(
                capacidades.Select((cap, i) => (object)new { Id = i + 1, Capacidad = cap }).ToArray()
            );

            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Platos Principales" },
                new Categoria { Id = 2, Nombre = "Bebidas" },
                new Categoria { Id = 3, Nombre = "Postres" },
                new Categoria { Id = 4, Nombre = "Entradas" },
                new Categoria { Id = 5, Nombre = "Pastas" }
            );

            // (Id, Nombre, Descripción, Tipo, Categoría, Precio actual)
            var productos = new (int Id, string Nombre, string Descripcion, TipoProducto Tipo, int CategoriaId, decimal Precio)[]
            {
                (1,  "Milanesa Napolitana con Fritas", "Carne de ternera con salsa de tomate, jamón, queso y guarnición de papas fritas", TipoProducto.Plato, 1, 8500m),
                (2,  "Hamburguesa Doble Cheddar", "Doble medallón de carne, queso cheddar fundido, bacon crocante y papas", TipoProducto.Plato, 1, 7200m),
                (3,  "Coca-Cola 500ml", "Bebida gaseosa en botella", TipoProducto.Bebida, 2, 2000m),
                (4,  "Cerveza IPA 500ml", "Cerveza artesanal rubia con notas cítricas", TipoProducto.Bebida, 2, 3500m),
                (5,  "Flan Casero Mixto", "Flan de huevo con dulce de leche y crema", TipoProducto.Plato, 3, 2800m),
                (6,  "Bife de Chorizo con Ensalada", "Bife de 400g a la parrilla con ensalada mixta", TipoProducto.Plato, 1, 11500m),
                (7,  "Agua Mineral 500ml", "Agua con o sin gas", TipoProducto.Bebida, 2, 1500m),
                (8,  "Copa de Vino Malbec", "Malbec mendocino, copa de 200ml", TipoProducto.Bebida, 2, 3200m),
                (9,  "Tiramisú", "Bizcochos con café, mascarpone y cacao", TipoProducto.Plato, 3, 3900m),
                (10, "Empanadas de Carne (x3)", "Empanadas de carne cortada a cuchillo, al horno", TipoProducto.Plato, 4, 4200m),
                (11, "Provoleta", "Provolone a la parrilla con orégano y aceite de oliva", TipoProducto.Plato, 4, 4800m),
                (12, "Ñoquis con Bolognesa", "Ñoquis de papa caseros con salsa bolognesa", TipoProducto.Plato, 5, 7800m),
                (13, "Sorrentinos de Jamón y Queso", "Pasta rellena con salsa a elección", TipoProducto.Plato, 5, 8200m),
                (14, "Helado (2 bochas)", "Sabores a elección", TipoProducto.Plato, 3, 3000m)
            };

            modelBuilder.Entity<Producto>().HasData(
                productos.Select(p => (object)new
                {
                    p.Id,
                    p.Nombre,
                    p.Descripcion,
                    p.Tipo,
                    p.CategoriaId,
                    PrecioInicial = (float)Math.Round(p.Precio * 0.85m)
                }).ToArray()
            );

            // Historial de precios: el precio de enero y el aumento de julio (el vigente)
            var fechaInicial = new DateTime(2026, 1, 1);
            var fechaAumento = new DateTime(2026, 7, 1);
            modelBuilder.Entity<PrecioProducto>().HasData(
                productos.SelectMany(p => new object[]
                {
                    new { ProductoId = p.Id, FechaDesde = fechaInicial, Precio = Math.Round(p.Precio * 0.85m, 0) },
                    new { ProductoId = p.Id, FechaDesde = fechaAumento, Precio = p.Precio }
                }).ToArray()
            );

            var hoy = DateTime.Today;
            modelBuilder.Entity<Reserva>().HasData(
                new { Id = 1, Fecha = hoy.AddHours(21), NombreCliente = "Carlos Tevez", TelefonoCliente = "11-4567-8901", Estado = EstadoReserva.Confirmada, CantidadComensales = 4, MotivoCancelacion = (string?)null },
                new { Id = 2, Fecha = hoy.AddHours(22).AddMinutes(30), NombreCliente = "Lucía Méndez", TelefonoCliente = "11-9876-5432", Estado = EstadoReserva.Pendiente, CantidadComensales = 2, MotivoCancelacion = (string?)null },
                new { Id = 3, Fecha = hoy.AddDays(1).AddHours(21).AddMinutes(30), NombreCliente = "Martín Palermo", TelefonoCliente = "11-3322-1100", Estado = EstadoReserva.Confirmada, CantidadComensales = 6, MotivoCancelacion = (string?)null },
                new { Id = 4, Fecha = hoy.AddDays(2).AddHours(13), NombreCliente = "Ana Torres", TelefonoCliente = "341-555-1234", Estado = EstadoReserva.Pendiente, CantidadComensales = 3, MotivoCancelacion = (string?)null },
                new { Id = 5, Fecha = hoy.AddDays(-3).AddHours(21), NombreCliente = "Federico López", TelefonoCliente = "341-555-9876", Estado = EstadoReserva.Cancelada, CantidadComensales = 2, MotivoCancelacion = (string?)"El cliente avisó que no podía asistir" },
                new { Id = 6, Fecha = hoy.AddDays(4).AddHours(20).AddMinutes(30), NombreCliente = "Sofía Ramírez", TelefonoCliente = "341-444-2211", Estado = EstadoReserva.Confirmada, CantidadComensales = 5, MotivoCancelacion = (string?)null },
                new { Id = 7, Fecha = hoy.AddDays(-1).AddHours(21).AddMinutes(30), NombreCliente = "Pablo Aimar", TelefonoCliente = "341-666-7788", Estado = EstadoReserva.Confirmada, CantidadComensales = 4, MotivoCancelacion = (string?)null }
            );

            SembrarComandas(modelBuilder, productos.ToDictionary(p => p.Id, p => p.Precio));
        }

        // Comandas de las últimas 4 semanas (para que los reportes tengan datos) y algunas abiertas hoy (para la cocina).
        // Se generan con una semilla fija, así los datos son siempre los mismos.
        private static void SembrarComandas(ModelBuilder modelBuilder, Dictionary<int, decimal> precios)
        {
            var random = new Random(2026);
            var hoy = DateTime.Today;
            var comandas = new List<object>();
            var detalles = new List<object>();
            int idComanda = 1;
            int[] mozos = { 2, 4 };
            int[] cocineros = { 3, 5 };
            int[] productosPopulares = { 1, 1, 2, 2, 3, 3, 3, 4, 4, 6, 7, 8, 10, 12, 13, 5, 9, 11, 14 };

            void AgregarComanda(DateTime fecha, EstadoComanda estado, EstadoDetalleComanda estadoPlatos, int? mesa = null)
            {
                var productosElegidos = new HashSet<int>();
                int cantidadLineas = random.Next(2, 6);
                while (productosElegidos.Count < cantidadLineas)
                    productosElegidos.Add(productosPopulares[random.Next(productosPopulares.Length)]);

                decimal total = 0;
                foreach (var idProducto in productosElegidos)
                {
                    int cantidad = random.Next(1, 4);
                    decimal subTotal = cantidad * precios[idProducto];
                    total += subTotal;
                    detalles.Add(new
                    {
                        ComandaId = idComanda,
                        ProductoId = idProducto,
                        Cantidad = cantidad,
                        SubTotal = subTotal,
                        Estado = estadoPlatos,
                        CocineroId = estadoPlatos == EstadoDetalleComanda.Pendiente ? (int?)null : cocineros[random.Next(cocineros.Length)]
                    });
                }

                comandas.Add(new
                {
                    Id = idComanda,
                    Fecha = fecha,
                    Estado = estado,
                    Total = total,
                    MesaId = mesa ?? random.Next(1, 11),
                    MozoId = mozos[random.Next(mozos.Length)],
                    MedioDePagoId = estado == EstadoComanda.Pagada ? (int?)random.Next(1, 4) : null
                });
                idComanda++;
            }

            // Historial: entre 3 y 7 comandas por día (más los viernes y sábados)
            for (int dia = 28; dia >= 1; dia--)
            {
                var fecha = hoy.AddDays(-dia);
                bool finDeSemana = fecha.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday;
                int cantidad = random.Next(3, 6) + (finDeSemana ? 3 : 0);
                for (int i = 0; i < cantidad; i++)
                {
                    var hora = fecha.AddHours(random.Next(12, 24)).AddMinutes(random.Next(0, 60));
                    var estado = random.Next(0, 15) == 0 ? EstadoComanda.Cancelada : EstadoComanda.Pagada;
                    AgregarComanda(hora, estado, EstadoDetalleComanda.Finalizada);
                }
            }

            // Hoy: un almuerzo ya cobrado y dos mesas trabajando (una pendiente y otra en preparación)
            AgregarComanda(hoy.AddHours(13), EstadoComanda.Pagada, EstadoDetalleComanda.Finalizada);
            AgregarComanda(hoy.AddHours(20).AddMinutes(15), EstadoComanda.Abierta, EstadoDetalleComanda.En_Preparacion, mesa: 2);
            AgregarComanda(hoy.AddHours(20).AddMinutes(40), EstadoComanda.Abierta, EstadoDetalleComanda.Pendiente, mesa: 7);

            modelBuilder.Entity<Comanda>().HasData(comandas.ToArray());
            modelBuilder.Entity<DetalleComanda>().HasData(detalles.ToArray());
        }
    }
}
