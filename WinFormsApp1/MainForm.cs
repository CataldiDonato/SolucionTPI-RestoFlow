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
            // 1. Mostramos quién inició sesión
            this.Text = $"RestoFlow - Menú Principal";


            // 2. REQUISITO CÁTEDRA: Autorización por Roles
            // Si NO es Administrador, ocultamos el acceso a la gestión de usuarios
            if (SesionActual.Rol != "Administrador")
            {
                if (menuUsuarios != null)
                {
                    menuUsuarios.Visible = false; // El Mozo o Cocinero no ve este botón
                }
            }
        }

        // Evento botón Usuarios
        private void menuUsuarios_Click(object sender, EventArgs e)
        {
            var usuarioForm = _serviceProvider.GetRequiredService<UsuarioForm>();
            usuarioForm.ShowDialog();
        }

        // Evento botón Mesas
        private void menuMesas_Click_1(object sender, EventArgs e)
        {
            var mesaForm = _serviceProvider.GetRequiredService<MesaForm>();
            mesaForm.ShowDialog();
        }

        // Evento botón Reservas
        private void menuReservas_Click_1(object sender, EventArgs e)
        {
            var reservaForm = _serviceProvider.GetRequiredService<ReservaForm>();
            reservaForm.ShowDialog();
        }

        // REQUISITO CÁTEDRA: Funcionalidad de Logout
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