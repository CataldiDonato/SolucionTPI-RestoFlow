using Microsoft.Extensions.DependencyInjection;
using Application.Services;
using DTOs;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoFlow.WinForms
{
    public partial class ReservaForm : Form
    {
        private readonly IReservaService _reservaService;
        private readonly IServiceProvider _serviceProvider;

        public ReservaForm(IReservaService reservaService, IServiceProvider serviceProvider)
        {
            InitializeComponent(); // Corre mediante el estándar corregido del diseñador
            _reservaService = reservaService;
            _serviceProvider = serviceProvider;
        }

        private async void ReservaForm_Load(object sender, EventArgs e)
        {
            await CargarReservasAsync();
        }

        private async void btnNueva_Click(object sender, EventArgs e)
        {
            await AbrirReservaModalAsync(null);
        }

        private async void btnCancelar_Click(object sender, EventArgs e)
        {
            await CancelarReservaAsync();
        }

        private async Task CargarReservasAsync()
        {
            try
            {
                var reservas = await _reservaService.GetAllAsync();
                dgvReservas.DataSource = null;

                var listaReservas = reservas.ToList();
                dgvReservas.DataSource = listaReservas;

                // --- CONFIGURACIÓN DE COLUMNAS (Coincide con su boceto de Miro) ---
                if (dgvReservas.Columns.Count > 0)
                {
                    // Ocultamos las columnas técnicas de IDs que no debe ver el mozo
                    if (dgvReservas.Columns["Id"] != null) dgvReservas.Columns["Id"].Visible = false;
                    if (dgvReservas.Columns["MesaId"] != null) dgvReservas.Columns["MesaId"].Visible = false;

                    // Renombramos las cabeceras para que queden prolijas
                    if (dgvReservas.Columns["NombreCliente"] != null) dgvReservas.Columns["NombreCliente"].HeaderText = "Nombre cliente";
                    if (dgvReservas.Columns["Fecha"] != null) dgvReservas.Columns["Fecha"].HeaderText = "Fecha";
                    if (dgvReservas.Columns["TelefonoCliente"] != null) dgvReservas.Columns["TelefonoCliente"].HeaderText = "Teléfono";
                    if (dgvReservas.Columns["Estado"] != null) dgvReservas.Columns["Estado"].HeaderText = "Estado";
                    if (dgvReservas.Columns["MesaDisplay"] != null) dgvReservas.Columns["MesaDisplay"].HeaderText = "Mesa";
                    if (dgvReservas.Columns["CantidadComensales"] != null) dgvReservas.Columns["CantidadComensales"].HeaderText = "Comensales";

                    // Ocultamos columnas innecesarias de auditoría
                    if (dgvReservas.Columns["MotivoCancelacion"] != null) dgvReservas.Columns["MotivoCancelacion"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar reservas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? ObtenerSeleccionadoId()
        {
            if (dgvReservas.SelectedRows.Count == 0) return null;
            var fila = dgvReservas.SelectedRows[0];
            return (int)fila.Cells["Id"].Value;
        }

        private async Task AbrirReservaModalAsync(int? id)
        {
            var form = _serviceProvider.GetRequiredService<ReservaEditForm>();
            form.ReservaId = id;

            if (form.ShowDialog() == DialogResult.OK)
            {
                await CargarReservasAsync();
            }
        }

        private async Task CancelarReservaAsync()
        {
            var id = ObtenerSeleccionadoId();
            if (!id.HasValue) return;

            var result = MessageBox.Show($"¿Desea cancelar de forma definitiva la Reserva N° {id}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    await _reservaService.DeleteAsync(id.Value);
                    await CargarReservasAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cancelar la reserva: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}