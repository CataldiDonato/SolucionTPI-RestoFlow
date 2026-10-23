using API.Clients;
using Microsoft.Extensions.DependencyInjection;

namespace RestoFlow.WinForms
{
    public partial class MainForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly AuthApiClient _authClient;

        public MainForm(IServiceProvider serviceProvider, AuthApiClient authClient)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _authClient = authClient;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 1. Título con nombre y rol de quién inició sesión
            this.Text = $"RestoFlow - Usuario: {SesionActual.Nombre} ({SesionActual.Rol})";
            lblBienvenida.Text = $"¡Bienvenido/a, {SesionActual.Nombre}!\n\nPerfil: {SesionActual.Rol}\n" +
                                 "Usá el menú superior para acceder a los módulos habilitados para tu perfil.";

            // 2. REQUISITO CÁTEDRA: Autorización por Roles
            //    (la API vuelve a controlar el rol con el token, esto solo oculta lo que no corresponde)
            bool esAdmin = SesionActual.Rol == "Administrador";
            bool esMozo = SesionActual.Rol == "Mozo";
            bool esCocinero = SesionActual.Rol == "Cocinero";

            menuUsuarios.Visible = esAdmin;
            menuProductos.Visible = esAdmin;
            menuReportes.Visible = esAdmin;
            menuMesas.Visible = esAdmin || esMozo;
            menuReservas.Visible = esAdmin || esMozo;
            menuComandas.Visible = esAdmin || esMozo;
            menuDashboard.Visible = esAdmin || esMozo;
            menuCocina.Visible = esAdmin || esCocinero;

            // 3. Reacomodamos los botones visibles para que no queden huecos
            var botones = new[] { menuUsuarios, menuMesas, menuReservas, menuProductos, menuComandas, menuCocina, menuDashboard, menuReportes };
            int x = 20;
            foreach (var boton in botones.Where(b => b.Visible))
            {
                boton.Left = x;
                x += boton.Width + 10;
            }
        }

        // --- NAVEGACIÓN DE FORMULARIOS ---

        private void Abrir<T>() where T : Form
        {
            using var form = _serviceProvider.GetRequiredService<T>();
            form.ShowDialog(this);
        }

        private void menuUsuarios_Click(object sender, EventArgs e) => Abrir<UsuarioForm>();
        private void menuMesas_Click_1(object sender, EventArgs e) => Abrir<MesaForm>();
        private void menuReservas_Click_1(object sender, EventArgs e) => Abrir<ReservaForm>();
        private void menuProductos_Click(object sender, EventArgs e) => Abrir<ProductoForm>();
        private void menuComandas_Click(object sender, EventArgs e) => Abrir<ComandaForm>();
        private void menuDashboard_Click(object sender, EventArgs e) => Abrir<HomeForm>();
        private void menuCocina_Click(object sender, EventArgs e) => Abrir<CocinaForm>();
        private void menuReportes_Click(object sender, EventArgs e) => Abrir<ReportesForm>();

        // Por si en el diseñador quedó nombrado como menuComanda_Click (en singular)
        private void menuComanda_Click(object sender, EventArgs e) => menuComandas_Click(sender, e);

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
                _authClient.Logout(); // descarta el token JWT
                SesionActual.CerrarSesion();
                this.Close(); // Al cerrarse, Program.cs relanza el LoginForm automáticamente
            }
        }
    }
}
