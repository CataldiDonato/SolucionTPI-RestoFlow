using Application.Services;
using Domain.Model;
using DTOs;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoFlow.WinForms
{
    public partial class ReservaEditForm : Form
    {
        private readonly IReservaService _reservaService;
        private readonly IMesaService _mesaService;
        public int? ReservaId { get; set; }

        public ReservaEditForm(IReservaService reservaService, IMesaService mesaService)
        {
            InitializeComponent(); // Usamos el InitializeComponent estándar del diseñador
            _reservaService = reservaService;
            _mesaService = mesaService;
        }

        private async void ReservaEditForm_Load(object sender, EventArgs e)
        {
            await ActualizarSelectorMesasAsync();
            await CargarDatosAsync();
        }

        private async void numComensales_ValueChanged(object sender, EventArgs e)
        {
            await ActualizarSelectorMesasAsync();
        }

        private async void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            await ActualizarSelectorMesasAsync();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            await GuardarAsync();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private async Task ActualizarSelectorMesasAsync()
        {
            try
            {
                var mesas = await _mesaService.GetAllAsync();
                var reservasExistentes = await _reservaService.GetAllAsync();

                int comensalesRequeridos = (int)numComensales.Value;
                DateTime fechaSeleccionada = dtpFecha.Value;

                var inicioRango = fechaSeleccionada.AddHours(-2);
                var finRango = fechaSeleccionada.AddHours(2);

                var mesasOcupadasIds = reservasExistentes
                    .Where(r => r.Id != (ReservaId ?? 0) &&
                                r.Estado != "Cancelada" &&
                                r.Fecha >= inicioRango &&
                                r.Fecha <= finRango)
                    .Select(r => r.MesaId)
                    .ToList();

                var mesasDisponibles = mesas
                    .Where(m => m.Capacidad >= comensalesRequeridos && !mesasOcupadasIds.Contains(m.Id))
                    .Select(m => new { Id = m.Id, Display = $"Mesa N° {m.Id} (Capacidad: {m.Capacidad})" })
                    .ToList();

                cbMesa.DataSource = null;
                if (mesasDisponibles.Any())
                {
                    cbMesa.DataSource = mesasDisponibles;
                    cbMesa.DisplayMember = "Display";
                    cbMesa.ValueMember = "Id";
                    btnGuardar.Enabled = true;
                }
                else
                {
                    cbMesa.Items.Clear();
                    cbMesa.Text = "Sin mesas disponibles";
                    btnGuardar.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al calcular mesas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CargarDatosAsync()
        {
            if (ReservaId.HasValue)
            {
                var res = await _reservaService.GetByIdAsync(ReservaId.Value);
                if (res != null)
                {
                    dtpFecha.Value = res.Fecha;
                    txtCliente.Text = res.NombreCliente;
                    txtTelefono.Text = res.TelefonoCliente;
                    numComensales.Value = res.CantidadComensales;
                    cbMesa.SelectedValue = res.MesaId;
                }
            }
        }

        private async Task GuardarAsync()
        {
            if (string.IsNullOrWhiteSpace(txtCliente.Text) || cbMesa.SelectedValue == null)
            {
                MessageBox.Show("Complete los campos obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (ReservaId.HasValue)
                {
                    var dto = new ReservaDTO
                    {
                        Id = ReservaId.Value,
                        Fecha = dtpFecha.Value,
                        NombreCliente = txtCliente.Text,
                        TelefonoCliente = txtTelefono.Text,
                        CantidadComensales = (int)numComensales.Value,
                        MesaId = (int)cbMesa.SelectedValue,
                        Estado = "Confirmada"
                    };
                    await _reservaService.UpdateAsync(ReservaId.Value, dto);
                }
                else
                {
                    var dto = new CrearReservaDTO
                    {
                        Fecha = dtpFecha.Value,
                        NombreCliente = txtCliente.Text,
                        TelefonoCliente = txtTelefono.Text,
                        CantidadComensales = (int)numComensales.Value,
                        MesaId = (int)cbMesa.SelectedValue
                    };
                    await _reservaService.CreateAsync(dto);
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}