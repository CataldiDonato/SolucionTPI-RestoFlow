using Domain.Model;
using DTOs;

namespace API.Clients
{
    public class ComandaApiClient
    {
        // --- Maestro ---
        public Task<List<ComandaDTO>> GetAllAsync() => ApiClient.GetListAsync<ComandaDTO>("api/comandas");
        public Task<ComandaDTO?> GetByIdAsync(int id) => ApiClient.GetAsync<ComandaDTO>($"api/comandas/{id}");
        public Task<ComandaDTO> CreateAsync(CrearComandaDTO dto) => ApiClient.PostAsync<ComandaDTO>("api/comandas", dto);
        public Task<bool> UpdateAsync(int id, ComandaDTO dto) => ApiClient.SendAsync(HttpMethod.Put, $"api/comandas/{id}", dto);
        public Task<bool> DeleteAsync(int id) => ApiClient.SendAsync(HttpMethod.Delete, $"api/comandas/{id}");

        public Task<bool> CerrarAsync(int id, int idMedioDePago) =>
            ApiClient.SendAsync(HttpMethod.Put, $"api/comandas/{id}/cerrar", new CerrarComandaDTO { IdComanda = id, IdMedioDePago = idMedioDePago });

        public Task<bool> CancelarAsync(int id) => ApiClient.SendAsync(HttpMethod.Put, $"api/comandas/{id}/cancelar");

        public Task<List<MedioDePagoDTO>> GetMediosDePagoAsync() => ApiClient.GetListAsync<MedioDePagoDTO>("api/comandas/medios-de-pago");

        // --- Detalle ---
        public Task<List<DetalleComandaDTO>> GetDetallesByComandaIdAsync(int id) =>
            ApiClient.GetListAsync<DetalleComandaDTO>($"api/comandas/{id}/detalles");

        public Task<bool> AgregarProductoAsync(int id, int idProducto, int cantidad) =>
            ApiClient.SendAsync(HttpMethod.Post, $"api/comandas/{id}/detalles", new AgregarDetalleDTO { IdProducto = idProducto, Cantidad = cantidad });

        public Task<bool> ModificarCantidadAsync(int id, int idProducto, int cantidad) =>
            ApiClient.SendAsync(HttpMethod.Put, $"api/comandas/{id}/detalles/{idProducto}", new ModificarCantidadDTO { Cantidad = cantidad });

        public Task<bool> QuitarProductoAsync(int id, int idProducto) =>
            ApiClient.SendAsync(HttpMethod.Delete, $"api/comandas/{id}/detalles/{idProducto}");

        // --- Cocina ---
        public Task<List<ComandaCocinaDTO>> GetComandasCocinaAsync() => ApiClient.GetListAsync<ComandaCocinaDTO>("api/comandas/cocina");

        public Task<bool> CambiarEstadoPlatoAsync(int idComanda, int idProducto, EstadoDetalleComanda nuevoEstado) =>
            ApiClient.SendAsync(HttpMethod.Put, $"api/comandas/{idComanda}/detalles/{idProducto}/estado",
                new CambiarEstadoDetalleDTO { IdComanda = idComanda, IdProducto = idProducto, NuevoEstado = nuevoEstado });
    }
}
