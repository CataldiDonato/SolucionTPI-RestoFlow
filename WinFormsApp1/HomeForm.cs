using Application.Services;
using DTOs;

namespace RestoFlow.WinForms
{
    public partial class HomeForm : Form
    {
        private readonly IDashboardService _dashboardService;

        public HomeForm(IDashboardService dashboardService)
        {
            InitializeComponent();
            _dashboardService = dashboardService;
            Load += HomeForm_Load;
        }

        private async void HomeForm_Load(object? sender, EventArgs e)
        {
            await CargarDashboardAsync();
        }

        private async void btnRefrescar_Click(object sender, EventArgs e)
        {
            await CargarDashboardAsync();
        }

        private async Task CargarDashboardAsync()
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                var resumen = await _dashboardService.GetResumenDiarioAsync();

                // 1. Actualizar Tarjetas
                lblMesasEstado.Text = $"{resumen.MesasOcupadas} Ocupadas / {resumen.MesasLibres} Libres";
                lblVentasDia.Text = resumen.VentasDelDia.ToString("C2");
                lblPedidosCocina.Text = $"{resumen.PedidosEnCocina} en espera/prep.";

                // 2. Actualizar Grillas
                dgvMesasActivas.DataSource = resumen.MesasActivas;
                dgvReservasHoy.DataSource = resumen.ReservasDelDia;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar métricas del Dashboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void HomeForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}