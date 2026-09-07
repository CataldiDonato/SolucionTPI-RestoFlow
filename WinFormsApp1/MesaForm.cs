using Application.Services;
using DTOs;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoFlow.WinForms
{
    public partial class MesaForm : Form
    {
        private readonly IMesaService _mesaService;
        private readonly IServiceProvider _serviceProvider;
        private DataGridView dgvMesas;
        private Button btnNueva;
        private Button btnEditar;
        private Button btnEliminar;

        public MesaForm(IMesaService mesaService, IServiceProvider serviceProvider)
        {
            InitializeComponentCustom();
            _mesaService = mesaService;
            _serviceProvider = serviceProvider;

            this.Load += async (s, e) => await CargarMesasAsync();
        }

        private void InitializeComponentCustom()
        {
            this.Text = "Administración de Mesas";
            this.Size = new System.Drawing.Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Grilla de Mesas
            dgvMesas = new DataGridView
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(400, 320),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvMesas);

            // Botones laterales
            btnNueva = new Button { Text = "Nueva Mesa", Location = new System.Drawing.Point(440, 20), Width = 120, Height = 40 };
            btnEditar = new Button { Text = "Editar Capacidad", Location = new System.Drawing.Point(440, 75), Width = 120, Height = 40 };
            btnEliminar = new Button { Text = "Eliminar Mesa", Location = new System.Drawing.Point(440, 130), Width = 120, Height = 40 };

            this.Controls.AddRange(new Control[] { btnNueva, btnEditar, btnEliminar });

            // Suscribir eventos asíncronos
            btnNueva.Click += async (s, e) => await AbrirMesaModalAsync(null);
            btnEditar.Click += async (s, e) => {
                var mesaId = ObtenerSeleccionadoId();
                if (mesaId.HasValue) await AbrirMesaModalAsync(mesaId.Value);
            };
            btnEliminar.Click += async (s, e) => await EliminarMesaAsync();
        }

        private async Task CargarMesasAsync()
        {
            try
            {
                var mesas = await _mesaService.GetAllAsync();
                dgvMesas.DataSource = null;
                dgvMesas.DataSource = mesas;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar mesas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? ObtenerSeleccionadoId()
        {
            if (dgvMesas.SelectedRows.Count == 0) return null;
            var fila = dgvMesas.SelectedRows[0];
            return (int)fila.Cells["Id"].Value;
        }

        private async Task AbrirMesaModalAsync(int? id)
        {
            // Usamos el service provider para resolver el formulario con inyección de dependencias
            var form = (MesaEditForm)_serviceProvider.GetService(typeof(MesaEditForm));
            form.MesaId = id;

            if (form.ShowDialog() == DialogResult.OK)
            {
                await CargarMesasAsync();
            }
        }

        private async Task EliminarMesaAsync()
        {
            var id = ObtenerSeleccionadoId();
            if (!id.HasValue) return;

            var result = MessageBox.Show($"¿Está seguro de eliminar la Mesa N° {id}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    await _mesaService.DeleteAsync(id.Value);
                    await CargarMesasAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}