using API.Clients;
using Domain.Model;
using DTOs;
using Microsoft.Extensions.DependencyInjection;

namespace RestoFlow.WinForms
{
    public partial class ComandaForm : Form
    {
        private readonly ComandaApiClient _comandaClient;
        private readonly IServiceProvider _serviceProvider;
        private List<ComandaDTO> _todasLasComandas = new();

        public ComandaForm(ComandaApiClient comandaClient, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _comandaClient = comandaClient;
            _serviceProvider = serviceProvider;
            this.Load += ComandaForm_Load;
        }

        private async void ComandaForm_Load(object? sender, EventArgs e)
        {
            await CargarComandasAsync();
        }

        private async void btnRefrescar_Click(object? sender, EventArgs e)
        {
            await CargarComandasAsync();
        }

        private async Task CargarComandasAsync(int? seleccionarId = null)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                _todasLasComandas = await _comandaClient.GetAllAsync();
                AplicarFiltro(seleccionarId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar comandas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // Filtro de Activas vs Cerradas vs Todas
        private void Filtro_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton rb && !rb.Checked) return; // se dispara también al desmarcar
            AplicarFiltro();
        }

        private void AplicarFiltro(int? seleccionarId = null)
        {
            IEnumerable<ComandaDTO> filtradas = _todasLasComandas;

            if (rbActivas.Checked)
                filtradas = _todasLasComandas.Where(c => c.Estado == EstadoComanda.Abierta);
            else if (rbCerradas.Checked)
                filtradas = _todasLasComandas.Where(c => c.Estado != EstadoComanda.Abierta);

            var lista = filtradas.ToList();
            dgvComandas.DataSource = lista;
            GridHelper.Configurar(dgvComandas,
                ("Id", "N°", null),
                ("IdMesa", "Mesa", null),
                ("Fecha", "Fecha", "dd/MM/yyyy HH:mm"),
                ("MozoNombre", "Mozo", null),
                ("CantidadItems", "Ítems", null),
                ("Total", "Total", "C2"),
                ("Estado", "Estado", null),
                ("MedioDePago", "Medio de pago", null));

            if (seleccionarId.HasValue)
            {
                foreach (DataGridViewRow fila in dgvComandas.Rows)
                {
                    if (fila.DataBoundItem is ComandaDTO c && c.Id == seleccionarId.Value)
                    {
                        fila.Selected = true;
                        dgvComandas.CurrentCell = fila.Cells.Cast<DataGridViewCell>().First(cell => cell.Visible);
                        break;
                    }
                }
            }

            // Si la grilla quedó vacía, limpiamos el detalle; si no, mostramos el de la fila actual
            if (!lista.Any())
            {
                dgvDetalles.DataSource = null;
                lblTotalComanda.Text = "Total Comanda: $ 0,00";
                ActualizarBotones();
            }
            else
            {
                if (dgvComandas.CurrentCell == null)
                    dgvComandas.CurrentCell = dgvComandas.Rows[0].Cells["Id"];
                dgvComandas_SelectionChanged(dgvComandas, EventArgs.Empty);
            }
        }

        private ComandaDTO? ComandaSeleccionada => dgvComandas.CurrentRow?.DataBoundItem as ComandaDTO;

        private void ActualizarBotones()
        {
            bool abierta = ComandaSeleccionada?.Estado == EstadoComanda.Abierta;
            btnEditarComanda.Enabled = abierta;
            btnCobrar.Enabled = abierta;
            btnCancelarComanda.Enabled = abierta;
            btnEliminarComanda.Enabled = ComandaSeleccionada != null && ComandaSeleccionada.Estado != EstadoComanda.Pagada;
        }

        // PATRÓN MAESTRO / DETALLE: Al cambiar de fila arriba, carga los productos abajo
        private async void dgvComandas_SelectionChanged(object? sender, EventArgs e)
        {
            ActualizarBotones();
            if (ComandaSeleccionada is not ComandaDTO comandaSeleccionada) return;

            lblTotalComanda.Text = $"Total Comanda #{comandaSeleccionada.Id}: {comandaSeleccionada.Total:C2}";
            try
            {
                var detalles = await _comandaClient.GetDetallesByComandaIdAsync(comandaSeleccionada.Id);

                // Si mientras se esperaba la respuesta el usuario eligió otra comanda, se descarta esta
                if (ComandaSeleccionada?.Id != comandaSeleccionada.Id || dgvDetalles.IsDisposed) return;

                dgvDetalles.DataSource = detalles;
                GridHelper.Configurar(dgvDetalles,
                    ("ProductoNombre", "Producto", null),
                    ("Cantidad", "Cantidad", null),
                    ("PrecioUnitario", "Precio unit.", "C2"),
                    ("SubTotal", "Subtotal", "C2"),
                    ("Estado", "Estado en cocina", null));
            }
            catch (Exception)
            {
                dgvDetalles.DataSource = null;
            }
        }

        private async void btnNuevaComanda_Click(object? sender, EventArgs e)
        {
            using var editForm = _serviceProvider.GetRequiredService<ComandaEditForm>();
            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                rbActivas.Checked = true;
                await CargarComandasAsync(editForm.ComandaGuardadaId);
            }
        }

        // Modificación del maestro (mesa) y del detalle (agregar / cambiar / quitar productos)
        private async void btnEditarComanda_Click(object? sender, EventArgs e)
        {
            if (ComandaSeleccionada is not ComandaDTO comanda) return;

            using var editForm = _serviceProvider.GetRequiredService<ComandaEditForm>();
            editForm.ComandaId = comanda.Id;
            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                await CargarComandasAsync(comanda.Id);
            }
        }

        private async void btnCobrar_Click(object? sender, EventArgs e)
        {
            if (ComandaSeleccionada is not ComandaDTO comanda) return;

            try
            {
                var medios = await _comandaClient.GetMediosDePagoAsync();
                var medio = ElegirMedioDePago(comanda, medios);
                if (medio == null) return;

                await _comandaClient.CerrarAsync(comanda.Id, medio.Id);
                MessageBox.Show($"Comanda #{comanda.Id} cobrada con {medio.Nombre}.", "Cobro registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await CargarComandasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo cobrar la comanda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Pequeño diálogo para elegir el medio de pago
        private MedioDePagoDTO? ElegirMedioDePago(ComandaDTO comanda, List<MedioDePagoDTO> medios)
        {
            using var dialogo = new Form
            {
                Text = $"Cobrar comanda #{comanda.Id}",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(340, 170)
            };
            var lblTotal = new Label { Text = $"Total a cobrar: {comanda.Total:C2}", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true };
            var lblMedio = new Label { Text = "Medio de pago:", Location = new Point(20, 60), AutoSize = true };
            var cbo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(140, 56), Width = 175, DataSource = medios, DisplayMember = "Nombre", ValueMember = "Id" };
            var btnOk = new Button { Text = "Cobrar", DialogResult = DialogResult.OK, Location = new Point(130, 115), Size = new Size(90, 32) };
            var btnCancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(225, 115), Size = new Size(90, 32) };
            dialogo.Controls.AddRange(new Control[] { lblTotal, lblMedio, cbo, btnOk, btnCancel });
            dialogo.AcceptButton = btnOk;
            dialogo.CancelButton = btnCancel;

            return dialogo.ShowDialog(this) == DialogResult.OK ? cbo.SelectedItem as MedioDePagoDTO : null;
        }

        private async void btnCancelarComanda_Click(object? sender, EventArgs e)
        {
            if (ComandaSeleccionada is not ComandaDTO comanda) return;

            if (MessageBox.Show($"¿Cancelar la comanda #{comanda.Id} de la mesa {comanda.IdMesa}?", "Cancelar comanda",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _comandaClient.CancelarAsync(comanda.Id);
                await CargarComandasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo cancelar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEliminarComanda_Click(object? sender, EventArgs e)
        {
            if (ComandaSeleccionada is not ComandaDTO comanda) return;

            if (MessageBox.Show($"¿Eliminar definitivamente la comanda #{comanda.Id} y todos sus ítems?", "Eliminar comanda",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                await _comandaClient.DeleteAsync(comanda.Id);
                await CargarComandasAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
