using Application.Services;
using Domain.Model;
using DTOs;

namespace RestoFlow.WinForms
{
    public partial class CocinaForm : Form
    {
        private readonly IDetalleComandaServices _detalleComandaService;

        public CocinaForm(IDetalleComandaServices detalleComandaService)
        {
            InitializeComponent();
            _detalleComandaService = detalleComandaService;
            this.Load += CocinaForm_Load;
            this.FormClosing += CocinaForm_FormClosing;
        }

        private async void CocinaForm_Load(object? sender, EventArgs e)
        {
            lblCocinero.Text = $"Cocinero de Turno: {SesionActual.Nombre} ({SesionActual.Rol})";
            await CargarPlatosCocinaAsync();

            // Arrancamos el timer para que auto-actualice cada 10 segundos
            tmrActualizar.Start();
        }

        private void CocinaForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            tmrActualizar.Stop(); // Apagamos el timer al salir
        }

        private async void tmrActualizar_Tick(object? sender, EventArgs e)
        {
            await CargarPlatosCocinaAsync();
        }

        private async void btnRefrescar_Click(object? sender, EventArgs e)
        {
            await CargarPlatosCocinaAsync();
        }

        private async Task CargarPlatosCocinaAsync()
        {
            try
            {
                var todosLosDetalles = await _detalleComandaService.GetAllAsync();

                // En la pantalla de cocina solo mostramos los platos que están Pendientes o En Preparación
                var pedidosCocina = todosLosDetalles
                    .Where(d => d.Estado == EstadoDetalleComanda.Pendiente || d.Estado == EstadoDetalleComanda.En_Preparacion)
                    .ToList();

                dgvCocina.DataSource = pedidosCocina;
            }
            catch (Exception ex)
            {
                // Silencioso en auto-refresco para no molestar si hay microcorte
            }
        }

        // 👨‍🍳 TOMAR PEDIDO (Pasa a EnPreparacion y asigna al cocinero actual)
        private async void btnPreparar_Click(object? sender, EventArgs e)
        {
            if (dgvCocina.CurrentRow?.DataBoundItem is not DetalleComandaDTO item)
            {
                MessageBox.Show("Por favor, seleccione un plato de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int cocineroId = SesionActual.UsuarioId > 0 ? SesionActual.UsuarioId : 1;

            try
            {
                var actualizado = await _detalleComandaService.CambiarEstadoPlatoAsync(
                    item.IdComanda,
                    item.IdProducto,
                    EstadoDetalleComanda.En_Preparacion,
                    cocineroId);

                if (actualizado)
                {
                    await CargarPlatosCocinaAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar plato: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async void btnListo_Click(object? sender, EventArgs e)
        {
            if (dgvCocina.CurrentRow?.DataBoundItem is not DetalleComandaDTO item)
            {
                MessageBox.Show("Por favor, seleccione un plato de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int cocineroId = SesionActual.UsuarioId > 0 ? SesionActual.UsuarioId : 1;

            try
            {
                // Si en tu enum se llama 'Listo' o 'Entregado':
                var actualizado = await _detalleComandaService.CambiarEstadoPlatoAsync(
                    item.IdComanda,
                    item.IdProducto,
                    EstadoDetalleComanda.Finalizada,
                    cocineroId);

                if (actualizado)
                {
                    await CargarPlatosCocinaAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al finalizar plato: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CocinaForm_Load_1(object sender, EventArgs e)
        {

        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}