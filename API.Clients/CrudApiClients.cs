using DTOs;

namespace API.Clients
{
    public class UsuarioApiClient
    {
        public Task<List<UsuarioDTO>> GetAllAsync() => ApiClient.GetListAsync<UsuarioDTO>("api/usuarios");
        public Task<UsuarioDTO?> GetByIdAsync(int id) => ApiClient.GetAsync<UsuarioDTO>($"api/usuarios/{id}");
        public Task<UsuarioDTO> CreateAsync(CrearUsuarioDTO dto) => ApiClient.PostAsync<UsuarioDTO>("api/usuarios", dto);
        public Task<bool> UpdateAsync(int id, UsuarioDTO dto) => ApiClient.SendAsync(HttpMethod.Put, $"api/usuarios/{id}", dto);
        public Task<bool> DeleteAsync(int id) => ApiClient.SendAsync(HttpMethod.Delete, $"api/usuarios/{id}");
    }

    public class MesaApiClient
    {
        public Task<List<MesaDTO>> GetAllAsync() => ApiClient.GetListAsync<MesaDTO>("api/mesas");
        public Task<MesaDTO?> GetByIdAsync(int id) => ApiClient.GetAsync<MesaDTO>($"api/mesas/{id}");
        public Task<MesaDTO> CreateAsync(CrearMesaDTO dto) => ApiClient.PostAsync<MesaDTO>("api/mesas", dto);
        public Task<bool> UpdateAsync(int id, MesaDTO dto) => ApiClient.SendAsync(HttpMethod.Put, $"api/mesas/{id}", dto);
        public Task<bool> DeleteAsync(int id) => ApiClient.SendAsync(HttpMethod.Delete, $"api/mesas/{id}");
    }

    public class CategoriaApiClient
    {
        public Task<List<CategoriaDTO>> GetAllAsync() => ApiClient.GetListAsync<CategoriaDTO>("api/categorias");
        public Task<CategoriaDTO?> GetByIdAsync(int id) => ApiClient.GetAsync<CategoriaDTO>($"api/categorias/{id}");
        public Task<CategoriaDTO> CreateAsync(CrearCategoriaDTO dto) => ApiClient.PostAsync<CategoriaDTO>("api/categorias", dto);
        public Task<bool> UpdateAsync(int id, CategoriaDTO dto) => ApiClient.SendAsync(HttpMethod.Put, $"api/categorias/{id}", dto);
        public Task<bool> DeleteAsync(int id) => ApiClient.SendAsync(HttpMethod.Delete, $"api/categorias/{id}");
    }

    public class ProductoApiClient
    {
        public Task<List<ProductoDTO>> GetAllAsync() => ApiClient.GetListAsync<ProductoDTO>("api/productos");

        // Búsqueda con filtros (los parámetros vacíos no se envían)
        public Task<List<ProductoDTO>> BuscarAsync(string? nombre, int? categoriaId, string? tipo)
        {
            var filtros = new List<string>();
            if (!string.IsNullOrWhiteSpace(nombre)) filtros.Add($"nombre={Uri.EscapeDataString(nombre.Trim())}");
            if (categoriaId.HasValue) filtros.Add($"categoriaId={categoriaId}");
            if (!string.IsNullOrWhiteSpace(tipo)) filtros.Add($"tipo={Uri.EscapeDataString(tipo)}");
            var query = filtros.Count > 0 ? "?" + string.Join("&", filtros) : string.Empty;
            return ApiClient.GetListAsync<ProductoDTO>("api/productos" + query);
        }

        public Task<ProductoDTO?> GetByIdAsync(int id) => ApiClient.GetAsync<ProductoDTO>($"api/productos/{id}");
        public Task<ProductoDTO> CreateAsync(CrearProductoDTO dto) => ApiClient.PostAsync<ProductoDTO>("api/productos", dto);
        public Task<bool> UpdateAsync(int id, ProductoDTO dto) => ApiClient.SendAsync(HttpMethod.Put, $"api/productos/{id}", dto);
        public Task<bool> DeleteAsync(int id) => ApiClient.SendAsync(HttpMethod.Delete, $"api/productos/{id}");
    }

    public class ReservaApiClient
    {
        public Task<List<ReservaDTO>> GetAllAsync() => ApiClient.GetListAsync<ReservaDTO>("api/reservas");
        public Task<ReservaDTO?> GetByIdAsync(int id) => ApiClient.GetAsync<ReservaDTO>($"api/reservas/{id}");
        public Task<ReservaDTO> CreateAsync(CrearReservaDTO dto) => ApiClient.PostAsync<ReservaDTO>("api/reservas", dto);
        public Task<bool> UpdateAsync(int id, ReservaDTO dto) => ApiClient.SendAsync(HttpMethod.Put, $"api/reservas/{id}", dto);
        public Task<bool> DeleteAsync(int id) => ApiClient.SendAsync(HttpMethod.Delete, $"api/reservas/{id}");
    }

    public class DashboardApiClient
    {
        public async Task<DashboardResumenDTO> GetResumenDiarioAsync() =>
            await ApiClient.GetAsync<DashboardResumenDTO>("api/dashboard") ?? new DashboardResumenDTO();
    }

    public class ReporteApiClient
    {
        public Task<List<VentaPorDiaDTO>> GetVentasPorDiaAsync(DateTime desde, DateTime hasta) =>
            ApiClient.GetListAsync<VentaPorDiaDTO>($"api/reportes/ventas-por-dia?desde={desde:yyyy-MM-dd}&hasta={hasta:yyyy-MM-dd}");

        public Task<List<ProductoMasVendidoDTO>> GetProductosMasVendidosAsync(DateTime desde, DateTime hasta, int top) =>
            ApiClient.GetListAsync<ProductoMasVendidoDTO>($"api/reportes/productos-mas-vendidos?desde={desde:yyyy-MM-dd}&hasta={hasta:yyyy-MM-dd}&top={top}");
    }
}
