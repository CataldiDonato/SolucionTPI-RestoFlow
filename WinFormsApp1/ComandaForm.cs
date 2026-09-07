using Application.Services;
using Domain.Model;
using DTOs;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace RestoFlow.WinForms
{
    public partial class ComandaForm : Form
    {
        private readonly IComandaServices _comandaService;
        private readonly IServiceProvider _serviceProvider;
        private List<ComandaDTO> _todasLasComandas = new();

        public ComandaForm(IComandaServices comandaService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _comandaService = comandaService;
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

        private async Task CargarComandasAsync()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                var comandas = await _comandaService.GetAllAsync();
                _todasLasComandas = comandas.ToList();

                AplicarFiltro();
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
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            IEnumerable<ComandaDTO> filtradas = _todasLasComandas;

            if (rbActivas.Checked)
            {
                // Activas son aquellas que no estén Cerradas ni Canceladas
                filtradas = _todasLasComandas.Where(c => c.Estado != EstadoComanda.Pagada && c.Estado != EstadoComanda.Cancelada);
            }
            else if (rbCerradas.Checked)
            {
                // Historial de comandas ya cobradas/cerradas
                filtradas = _todasLasComandas.Where(c => c.Estado == EstadoComanda.Pagada);
            }

            dgvComandas.DataSource = filtradas.ToList();

            // Si la grilla quedó vacía, limpiamos el detalle
            if (!filtradas.Any())
            {
                dgvDetalles.DataSource = null;
                lblTotalComanda.Text = "Total Comanda: $ 0.00";
            }
        }

        // PATRÓN MAESTRO / DETALLE: Al cambiar de fila arriba, carga los productos abajo
        private async void dgvComandas_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvComandas.CurrentRow?.DataBoundItem is ComandaDTO comandaSeleccionada)
            {
                lblTotalComanda.Text = $"Total Comanda #{comandaSeleccionada.Id}: {comandaSeleccionada.Total:C2}";

                try
                {
                    var detalles = await _comandaService.GetDetallesByComandaIdAsync(comandaSeleccionada.Id);
                    dgvDetalles.DataSource = detalles.ToList();
                }
                catch (Exception ex)
                {
                    dgvDetalles.DataSource = null;
                }
            }
        }
        private void btnNuevaComanda_Click(object? sender, EventArgs e)
        {
            var editForm = _serviceProvider.GetRequiredService<ComandaEditForm>();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
               CargarComandasAsync(); 
            }
        }
    }
}
