using API.Clients;
using Domain.Model;
using DTOs;

namespace RestoFlow.WinForms
{
    public partial class UsuarioEditForm : Form
    {
        private readonly UsuarioApiClient _usuarioService;
        private int? _usuarioId = null; // Si es null es "Alta", si tiene valor es "Edición"

        public UsuarioEditForm(UsuarioApiClient usuarioService)
        {
            InitializeComponent();
            _usuarioService = usuarioService;
        }

        // Método para abrir el formulario en modo EDICIÓN
        public async void SetUsuario(int id)
        {
            _usuarioId = id;
            lblId.Text = $"ID: {id}";
            txtPassword.Enabled = false; // Deshabilitamos cambiar la contraseña en la edición simple
            txtPassword.Text = "********";

            var usuario = await _usuarioService.GetByIdAsync(id);
            if (usuario != null)
            {
                txtNombre.Text = usuario.Nombre;
                txtEmail.Text = usuario.Email;
                cmbRol.SelectedItem = usuario.Rol;
            }
        }

        private void UsuarioEditForm_Load(object sender, EventArgs e)
        {
            cmbRol.Items.Clear();
            cmbRol.Items.Add("Administrador");
            cmbRol.Items.Add("Mozo");
            cmbRol.Items.Add("Cocinero");

            if (_usuarioId == null)
            {
                lblId.Text = "ID: (Autogenerado)";
                txtPassword.Enabled = true;
                cmbRol.SelectedIndex = 1; // "Mozo" por defecto
            }
        }

        private async void btnAceptar_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblError.Text = "El nombre y el email son obligatorios.";
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblError.Text = "El email no tiene un formato válido (ej: nombre@restoflow.com).";
                return;
            }

            if (_usuarioId == null && txtPassword.Text.Length < 6)
            {
                lblError.Text = "La contraseña debe tener al menos 6 caracteres.";
                return;
            }

            try
            {
                if (_usuarioId == null)
                {
                    // --- ALTA ---
                    var nuevoDto = new CrearUsuarioDTO
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Contrasenia = txtPassword.Text,
                        Rol = cmbRol.SelectedItem?.ToString() ?? "Mozo"
                    };

                    await _usuarioService.CreateAsync(nuevoDto);
                }
                else
                {
                    // --- MODIFICACIÓN ---
                    var editDto = new UsuarioDTO
                    {
                        Id = _usuarioId.Value,
                        Nombre = txtNombre.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Rol = cmbRol.SelectedItem?.ToString() ?? "Mozo"
                    };

                    await _usuarioService.UpdateAsync(_usuarioId.Value, editDto);
                }

                this.DialogResult = DialogResult.OK; // Indica éxito al formulario padre para que refresque la grilla
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = $"Error al guardar: {ex.Message}";
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void lblId_Click(object sender, EventArgs e)
        {

        }

       
    }
}