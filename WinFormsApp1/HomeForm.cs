using API.Clients;
using DTOs;

namespace RestoFlow.WinForms
{
    public partial class HomeForm : Form
    {
        private readonly DashboardApiClient _dashboardService;

        public HomeForm(DashboardApiClient dashboardService)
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
                GridHelper.Configurar(dgvMesasActivas,
                    ("MesaNumero", "Mesa", null),
                    ("Capacidad", "Capacidad", null),
                    ("TotalActual", "Total actual", "C2"));
                dgvReservasHoy.DataSource = resumen.ReservasDelDia;
                GridHelper.Configurar(dgvReservasHoy,
                    ("Hora", "Hora", "HH:mm"),
                    ("Cliente", "Cliente", null),
                    ("Telefono", "Teléfono", null),
                    ("Estado", "Estado", null));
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