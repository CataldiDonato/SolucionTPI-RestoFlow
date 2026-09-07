using Microsoft.Extensions.DependencyInjection;

namespace RestoFlow.WinForms
{
    public partial class MainForm : Form
    {
        private readonly IServiceProvider _serviceProvider;

        public MainForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 1. Título con nombre y rol de quién inició sesión
            this.Text = $"RestoFlow - Usuario: {SesionActual.Nombre} ({SesionActual.Rol})";

            // 2. REQUISITO CÁTEDRA: Autorización por Roles
            if (SesionActual.Rol == "Mozo")
            {
                if (menuUsuarios != null) menuUsuarios.Visible = false; // Mozo no gestiona usuarios
                if (menuCocina != null) menuCocina.Visible = false;     // Mozo no cocina
            }
            else if (SesionActual.Rol == "Cocinero")
            {
                if (menuUsuarios != null) menuUsuarios.Visible = false; // Cocinero no gestiona usuarios
                if (menuMesas != null) menuMesas.Visible = false;       // Cocinero no atiende mesas
                if (menuReservas != null) menuReservas.Visible = false; // Cocinero no toma reservas
                if (menuProductos != null) menuProductos.Visible = false;
                if (menuCocina != null) menuCocina.Visible = true;
            }
            // Si es "Administrador", ve absolutamente todos los botones
        }

        // --- NAVEGACIÓN DE FORMULARIOS ---

        // Usuarios
        private void menuUsuarios_Click(object sender, EventArgs e)
        {
            var usuarioForm = _serviceProvider.GetRequiredService<UsuarioForm>();
            usuarioForm.ShowDialog();
        }

        // Mesas
        private void menuMesas_Click_1(object sender, EventArgs e)
        {
            var mesaForm = _serviceProvider.GetRequiredService<MesaForm>();
            mesaForm.ShowDialog();
        }

        // Reservas
        private void menuReservas_Click_1(object sender, EventArgs e)
        {
            var reservaForm = _serviceProvider.GetRequiredService<ReservaForm>();
            reservaForm.ShowDialog();
        }

        // Productos (¡Este te faltaba!)
        private void menuProductos_Click(object sender, EventArgs e)
        {
            var productoForm = _serviceProvider.GetRequiredService<ProductoForm>();
            productoForm.ShowDialog();
        }

        // Comandas (Toma de pedidos)
        private void menuComandas_Click(object sender, EventArgs e)
        {
            var comandaForm = _serviceProvider.GetRequiredService<ComandaForm>();
            comandaForm.ShowDialog();
        }

        // Por si en el diseñador quedó nombrado como menuComanda_Click (en singular)
        private void menuComanda_Click(object sender, EventArgs e)
        {
            menuComandas_Click(sender, e);
        }

        // Dashboard (Métricas)
        private void menuDashboard_Click(object sender, EventArgs e)
        {
            var homeForm = _serviceProvider.GetRequiredService<HomeForm>();
            homeForm.ShowDialog();
        }

        // Cocina (Monitoreo de pedidos)
        private void menuCocina_Click(object sender, EventArgs e)
        {
            var cocinaForm = _serviceProvider.GetRequiredService<CocinaForm>();
            cocinaForm.ShowDialog();
        }

        // --- REQUISITO CÁTEDRA: LOGOUT ---
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            var confirmacion = MessageBox.Show(
                "¿Está seguro de que desea cerrar sesión?",
                "Cerrar Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                SesionActual.CerrarSesion();
                this.Close(); // Al cerrarse, Program.cs relanza el LoginForm automáticamente
            }
        }
    }
}