using Application.Services;
using Domain.Model;
using DTOs;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoFlow.WinForms
{
    public partial class CocinaForm : Form
    {
        private readonly IDetalleComandaServices _detalleComandaService;

        public CocinaForm(IDetalleComandaServices detalleComandaService)
        {
            InitializeComponent();
            _detalleComandaService = detalleComandaService;

            // Aseguramos eventos y botones por código
            this.Load += CocinaForm_Load;
            this.FormClosing += CocinaForm_FormClosing;

          

            // Evento para pintar las filas según el estado
            dgvCocina.CellFormatting += DgvCocina_CellFormatting;
        }

        private async void CocinaForm_Load(object? sender, EventArgs e)
        {
            lblCocinero.Text = $"Cocinero de Turno: {SesionActual.Nombre} ({SesionActual.Rol})";
            await CargarPlatosCocinaAsync();

            // Arrancamos el timer para que auto-actualice cada 10 segundos
            tmrActualizar.Interval = 10000;
            tmrActualizar.Start();
        }

        private void CocinaForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            tmrActualizar.Stop();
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

                // Mostramos únicamente los platos que están Pendientes o En Preparación
                var pedidosCocina = todosLosDetalles
                    .Where(d => d.Estado == EstadoDetalleComanda.Pendiente || d.Estado == EstadoDetalleComanda.En_Preparacion)
                    .ToList();

                dgvCocina.DataSource = null;
                dgvCocina.DataSource = pedidosCocina;
            }
            catch (Exception)
            {
                // Silencioso en auto-refresco para evitar alertas constantes si se pierde conexión
            }
        }

        // 👨‍🍳 TOMAR PEDIDO (Pasa a En Preparación)
        // 👨‍🍳 TOMAR PEDIDO (Pasa a En Preparación)
        private async void btnPreparar_Click(object? sender, EventArgs e)
        {
            if (dgvCocina.CurrentRow?.DataBoundItem is not DetalleComandaDTO item)
            {
                MessageBox.Show("Por favor, seleccione un plato de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnPreparar.Enabled = false; // Bloquea el botón un segundo para evitar doble clic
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
            finally
            {
                btnPreparar.Enabled = true; // Vuelve a habilitar
            }
        }

        // ✅ FINALIZAR PEDIDO (Pasa a Finalizada y sale del monitor)
        private async void btnListo_Click(object? sender, EventArgs e)
        {
            if (dgvCocina.CurrentRow?.DataBoundItem is not DetalleComandaDTO item)
            {
                MessageBox.Show("Por favor, seleccione un plato de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnListo.Enabled = false; // Bloquea el botón un segundo para evitar doble clic
            int cocineroId = SesionActual.UsuarioId > 0 ? SesionActual.UsuarioId : 1;

            try
            {
                var actualizado = await _detalleComandaService.CambiarEstadoPlatoAsync(
                    item.IdComanda,
                    item.IdProducto,
                    EstadoDetalleComanda.Finalizada,
                    cocineroId);

                if (actualizado)
                {
                    MessageBox.Show("¡Plato marcado como LISTO para servir!", "Cocina", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await CargarPlatosCocinaAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al finalizar plato: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnListo.Enabled = true; // Vuelve a habilitar
            }
        }

        // 🎨 Pintar filas dinámicamente según el estado
        private void DgvCocina_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCocina.Rows[e.RowIndex].DataBoundItem is DetalleComandaDTO item)
            {
                if (item.Estado == EstadoDetalleComanda.En_Preparacion)
                {
                    dgvCocina.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 204); // Naranja suave
                    dgvCocina.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 179, 102);
                }
                else if (item.Estado == EstadoDetalleComanda.Pendiente)
                {
                    dgvCocina.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                }
            }
        }
    }
}