using Microsoft.Extensions.DependencyInjection;

namespace RestoFlow.WinForms
{
    public partial class MainForm : Form
    {
        private readonly IServiceProvider _serviceProvider;

        // Inyectamos el ServiceProvider para poder abrir cualquier formulario desde el menú [1]
        public MainForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        // Este evento se genera haciendo doble clic sobre el botón "Usuarios" en el menú de navegación
        private void menuUsuarios_Click(object sender, EventArgs e)
        {
            // Resolvemos tu pantalla de usuarios con todas sus dependencias ya inyectadas [1]
            var usuarioForm = _serviceProvider.GetRequiredService<UsuarioForm>();

            // La mostramos de forma flotante o dentro de la pantalla principal
            usuarioForm.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

    }
}