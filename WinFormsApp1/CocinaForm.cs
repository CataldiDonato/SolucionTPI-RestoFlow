using API.Clients;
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
        private readonly ComandaApiClient _comandaClient;

        // Fila que se muestra en el monitor de cocina (un plato de una comanda abierta)
        private class PlatoCocina
        {
            public int IdComanda { get; set; }
            public int IdProducto { get; set; }
            public int Mesa { get; set; }
            public DateTime Hora { get; set; }
            public string Producto { get; set; } = string.Empty;
            public int Cantidad { get; set; }
            public EstadoDetalleComanda Estado { get; set; }
        }

        public CocinaForm(ComandaApiClient comandaClient)
        {
            InitializeComponent();
            _comandaClient = comandaClient;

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
            await CargarPlatosCocinaAsync(silencioso: true);
        }

        private async void btnRefrescar_Click(object? sender, EventArgs e)
        {
            await CargarPlatosCocinaAsync();
        }

        private async Task CargarPlatosCocinaAsync(bool silencioso = false)
        {
            try
            {
                var comandas = await _comandaClient.GetComandasCocinaAsync();

                // Mostramos únicamente los platos que están Pendientes o En Preparación
                var pedidosCocina = comandas
                    .SelectMany(c => c.Detalles.Select(d => new PlatoCocina
                    {
                        IdComanda = c.Id,
                        IdProducto = d.IdProducto,
                        Mesa = c.IdMesa,
                        Hora = c.Fecha,
                        Producto = d.ProductoNombre,
                        Cantidad = d.Cantidad,
                        Estado = d.Estado
                    }))
                    .Where(p => p.Estado == EstadoDetalleComanda.Pendiente || p.Estado == EstadoDetalleComanda.En_Preparacion)
                    .OrderBy(p => p.Hora)
                    .ToList();

                dgvCocina.DataSource = null;
                dgvCocina.DataSource = pedidosCocina;
                GridHelper.Configurar(dgvCocina,
                    ("IdComanda", "Comanda", null),
                    ("Mesa", "Mesa", null),
                    ("Hora", "Hora", "HH:mm"),
                    ("Producto", "Plato", null),
                    ("Cantidad", "Cant.", null),
                    ("Estado", "Estado", null));
            }
            catch (Exception ex)
            {
                // Silencioso en auto-refresco para evitar alertas constantes si se pierde conexión
                if (!silencioso)
                    MessageBox.Show($"Error al cargar los pedidos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CambiarEstadoAsync(Button boton, EstadoDetalleComanda nuevoEstado, string? mensajeOk)
        {
            if (dgvCocina.CurrentRow?.DataBoundItem is not PlatoCocina item)
            {
                MessageBox.Show("Por favor, seleccione un plato de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            boton.Enabled = false; // evita el doble clic
            try
            {
                // El cocinero se toma del token en la API
                var actualizado = await _comandaClient.CambiarEstadoPlatoAsync(item.IdComanda, item.IdProducto, nuevoEstado);
                if (actualizado)
                {
                    if (mensajeOk != null)
                        MessageBox.Show(mensajeOk, "Cocina", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await CargarPlatosCocinaAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el plato: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                boton.Enabled = true;
            }
        }

        // 👨‍🍳 TOMAR PEDIDO (Pasa a En Preparación)
        private async void btnPreparar_Click(object? sender, EventArgs e)
        {
            await CambiarEstadoAsync(btnPreparar, EstadoDetalleComanda.En_Preparacion, null);
        }

        // ✅ FINALIZAR PEDIDO (Pasa a Finalizada y sale del monitor)
        private async void btnListo_Click(object? sender, EventArgs e)
        {
            await CambiarEstadoAsync(btnListo, EstadoDetalleComanda.Finalizada, "¡Plato marcado como LISTO para servir!");
        }

        // 🎨 Pintar filas dinámicamente según el estado
        private void DgvCocina_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCocina.Rows[e.RowIndex].DataBoundItem is PlatoCocina item)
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
