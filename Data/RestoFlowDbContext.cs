using Domain.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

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

            // 2. Configuración     de Clave Compuesta para PrecioProducto (ProductoId + FechaDesde)
            modelBuilder.Entity<PrecioProducto>()
                .HasKey(pp => new { pp.ProductoId, pp.FechaDesde });

            // 3. Configuración de la Relación Muchos a Muchos entre Mesa y Reserva
            modelBuilder.Entity<Mesa>()
                .HasMany(m => m.Reservas)
                .WithMany(r => r.Mesas)
                .UsingEntity(j => j.ToTable("MesaReserva")); // Nombre de la tabla intermedia

            // 4. Reglas de borrado (Cascade/Restrict) para evitar conflictos en SQL Server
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

            // 5. --- SEMBRADO DE DATOS (SEED DATA) ---
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                Id = 1, // IMPORTANTE: Al sembrar datos iniciales, EF Core exige definir el ID manualmente [1]
                Nombre = "Administrador RestoFlow",
                Email = "admin@restoflow.com",
                Contrasenia = PasswordHasher.Hash("admin123"), // Guardamos la contraseña encriptada [1.1.9]
                Rol = RolUsuario.Administrador
            });
        }


    }
}