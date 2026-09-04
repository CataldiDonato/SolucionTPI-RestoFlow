using Application.Services;
using DTOs;
using Microsoft.Extensions.DependencyInjection;

namespace RestoFlow.WinForms

{
    public partial class UsuarioForm : Form
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IServiceProvider _serviceProvider;

        public UsuarioForm(IUsuarioService usuarioService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _usuarioService = usuarioService;
            _serviceProvider = serviceProvider;
        }

        private async void UsuarioForm_Load(object sender, EventArgs e)
        {
            await CargarUsuariosAsync();
        }

        private async Task CargarUsuariosAsync()
        {
            try
            {
                var usuarios = await _usuarioService.GetAllAsync();
                dgvUsuarios.DataSource = usuarios.ToList(); // Carga los usuarios en la grilla [1]
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la lista: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnNuevo_Click(object sender, EventArgs e)
        {
            // Resolvemos el formulario de edición desde el contenedor de dependencias [1]
            var editForm = _serviceProvider.GetRequiredService<UsuarioEditForm>();

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                await CargarUsuariosAsync(); // Refrescamos la grilla si se creó un usuario
            }
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un usuario de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Obtenemos el objeto DTO vinculado a la fila seleccionada de la grilla
            var seleccionado = (UsuarioDTO)dgvUsuarios.CurrentRow.DataBoundItem;

            var editForm = _serviceProvider.GetRequiredService<UsuarioEditForm>();
            editForm.SetUsuario(seleccionado.Id); // Cargamos los datos del usuario en la ventana

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                await CargarUsuariosAsync(); // Refrescamos al volver
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un usuario para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var seleccionado = (UsuarioDTO)dgvUsuarios.CurrentRow.DataBoundItem;

            var confirmacion = MessageBox.Show($"¿Está seguro que desea eliminar a {seleccionado.Nombre}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    var eliminado = await _usuarioService.DeleteAsync(seleccionado.Id);
                    if (eliminado)
                    {
                        MessageBox.Show("Usuario eliminado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await CargarUsuariosAsync();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            try
            {
                var usuarios = await _usuarioService.GetAllAsync();

                if (string.IsNullOrEmpty(filtro))
                {
                    dgvUsuarios.DataSource = usuarios.ToList();
                }
                else
                {
                    // Filtra en tiempo real por Nombre o por Email
                    dgvUsuarios.DataSource = usuarios
                        .Where(u => u.Nombre.ToLower().Contains(filtro) || u.Email.ToLower().Contains(filtro))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}