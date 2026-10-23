using Domain.Model;
using DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    // Acceso a datos con ADO.NET puro (SqlConnection + SqlCommand + SqlDataReader).
    // Se usa para los reportes porque son consultas de agregación de solo lectura.
    // La cadena de conexión se toma del DbContext para no duplicar la configuración.
    public class ReporteRepository : IReporteRepository
    {
        private readonly string _connectionString;

        public ReporteRepository(RestoFlowDbContext context)
        {
            _connectionString = context.Database.GetConnectionString()
                ?? throw new InvalidOperationException("No hay cadena de conexión configurada.");
        }

        public async Task<IEnumerable<VentaPorDiaDTO>> GetVentasPorDiaAsync(DateTime desde, DateTime hasta)
        {
            const string sql = @"
                SELECT CAST(c.Fecha AS date) AS Dia,
                       COUNT(*)              AS CantidadComandas,
                       SUM(c.Total)          AS Total
                FROM Comandas c
                WHERE c.Estado = @estadoPagada
                  AND c.Fecha >= @desde AND c.Fecha < @hasta
                GROUP BY CAST(c.Fecha AS date)
                ORDER BY Dia";

            var resultado = new List<VentaPorDiaDTO>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@estadoPagada", (int)EstadoComanda.Pagada);
            command.Parameters.AddWithValue("@desde", desde.Date);
            command.Parameters.AddWithValue("@hasta", hasta.Date.AddDays(1)); // hasta inclusive

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                int cantidad = reader.GetInt32(reader.GetOrdinal("CantidadComandas"));
                decimal total = reader.GetDecimal(reader.GetOrdinal("Total"));
                resultado.Add(new VentaPorDiaDTO
                {
                    Dia = reader.GetDateTime(reader.GetOrdinal("Dia")),
                    CantidadComandas = cantidad,
                    Total = total,
                    TicketPromedio = cantidad > 0 ? Math.Round(total / cantidad, 2) : 0
                });
            }

            return resultado;
        }

        public async Task<IEnumerable<ProductoMasVendidoDTO>> GetProductosMasVendidosAsync(DateTime desde, DateTime hasta, int top)
        {
            const string sql = @"
                SELECT TOP (@top)
                       p.Nombre          AS Producto,
                       cat.Nombre        AS Categoria,
                       SUM(d.Cantidad)   AS CantidadVendida,
                       SUM(d.SubTotal)   AS TotalFacturado
                FROM DetallesComandas d
                INNER JOIN Comandas   c   ON c.Id = d.ComandaId
                INNER JOIN Productos  p   ON p.Id = d.ProductoId
                INNER JOIN Categorias cat ON cat.Id = p.CategoriaId
                WHERE c.Estado = @estadoPagada
                  AND c.Fecha >= @desde AND c.Fecha < @hasta
                GROUP BY p.Nombre, cat.Nombre
                ORDER BY CantidadVendida DESC, TotalFacturado DESC";

            var resultado = new List<ProductoMasVendidoDTO>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@top", top);
            command.Parameters.AddWithValue("@estadoPagada", (int)EstadoComanda.Pagada);
            command.Parameters.AddWithValue("@desde", desde.Date);
            command.Parameters.AddWithValue("@hasta", hasta.Date.AddDays(1));

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            int puesto = 1;
            while (await reader.ReadAsync())
            {
                resultado.Add(new ProductoMasVendidoDTO
                {
                    Puesto = puesto++,
                    Producto = reader.GetString(reader.GetOrdinal("Producto")),
                    Categoria = reader.GetString(reader.GetOrdinal("Categoria")),
                    CantidadVendida = reader.GetInt32(reader.GetOrdinal("CantidadVendida")),
                    TotalFacturado = reader.GetDecimal(reader.GetOrdinal("TotalFacturado"))
                });
            }

            return resultado;
        }
    }
}
