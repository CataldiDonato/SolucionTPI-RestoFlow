using Application.Services;
using DTOs;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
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
            this.Size = new System.Drawing.Size(620, 420);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Grilla de Mesas
            dgvMesas = new DataGridView
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(400, 330),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvMesas);

            // Botones laterales
            btnNueva = new Button { Text = "Nueva Mesa", Location = new System.Drawing.Point(440, 20), Width = 135, Height = 40 };
            btnEditar = new Button { Text = "Editar Capacidad", Location = new System.Drawing.Point(440, 75), Width = 135, Height = 40 };
            btnEliminar = new Button { Text = "Eliminar Mesa", Location = new System.Drawing.Point(440, 130), Width = 135, Height = 40 };

            this.Controls.AddRange(new Control[] { btnNueva, btnEditar, btnEliminar });

            // Suscribir eventos
            btnNueva.Click += async (s, e) => await AbrirMesaModalAsync(null);
            btnEditar.Click += async (s, e) => {
                var mesaId = ObtenerSeleccionadoId();
                if (mesaId.HasValue)
                    await AbrirMesaModalAsync(mesaId.Value);
                else
                    MessageBox.Show("Por favor, seleccione una mesa de la grilla para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            btnEliminar.Click += async (s, e) => await EliminarMesaAsync();

            // Atajo: doble clic en la grilla para editar
            dgvMesas.CellDoubleClick += async (s, e) => {
                var mesaId = ObtenerSeleccionadoId();
                if (mesaId.HasValue) await AbrirMesaModalAsync(mesaId.Value);
            };
        }

        private async Task CargarMesasAsync()
        {
            try
            {
                var mesas = await _mesaService.GetAllAsync();
                dgvMesas.DataSource = null;
                // 👉 ESTO ES LO QUE HACE APARECER LAS MESAS:
                dgvMesas.DataSource = mesas.ToList();
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Error al cargar mesas: {msg}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            var form = _serviceProvider.GetRequiredService<MesaEditForm>();
            form.MesaId = id;

            if (form.ShowDialog() == DialogResult.OK)
            {
                await CargarMesasAsync();
            }
        }

        private async Task EliminarMesaAsync()
        {
            var id = ObtenerSeleccionadoId();
            if (!id.HasValue)
            {
                MessageBox.Show("Por favor, seleccione una mesa para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show($"¿Está seguro de eliminar la Mesa N° {id}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    await _mesaService.DeleteAsync(id.Value);
                    await CargarMesasAsync();
                }
                catch (Exception ex)
                {
                    string msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show($"Error al eliminar: {msg}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}