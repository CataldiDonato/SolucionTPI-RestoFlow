using Application.Services;
using DTOs;

namespace RestoFlow.WinForms
{
    public partial class MesaForm : Form
    {
        private readonly IMesaService _mesaService;

        public MesaForm(IMesaService mesaService)
        {
            InitializeComponent();
            _mesaService = mesaService;
        }

        private async void MesaForm_Load(object sender, EventArgs e)
        {
            await CargarMesasAsync();
        }

        private async Task CargarMesasAsync()
        {
            try
            {
                var mesas = await _mesaService.GetAllAsync();
                dgvMesas.DataSource = mesas.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar mesas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAgregar_Click_1(object sender, EventArgs e)
        {
            int capacidad = (int)numCapacidad.Value;

            if (capacidad <= 0)
            {
                MessageBox.Show("La capacidad debe ser mayor a 0.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var nuevaMesa = new CrearMesaDTO
                {
                    Capacidad = capacidad
                };

                await _mesaService.CreateAsync(nuevaMesa);
                MessageBox.Show("Mesa creada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refrescamos la grilla
                await CargarMesasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear la mesa: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMesas.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione una mesa de la grilla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var mesaSeleccionada = (MesaDTO)dgvMesas.CurrentRow.DataBoundItem;

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea eliminar la Mesa #{mesaSeleccionada.Id} (Capacidad para {mesaSeleccionada.Capacidad} personas)?",
                "Confirmación de Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    var eliminado = await _mesaService.DeleteAsync(mesaSeleccionada.Id);
                    if (eliminado)
                    {
                        MessageBox.Show("Mesa eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await CargarMesasAsync();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar mesa: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvMesas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
    }
}