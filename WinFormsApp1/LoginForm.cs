using Application.Services;
using DTOs;
using Microsoft.Data.SqlClient;
using RestoFlow.WinForms;

namespace WinFormsApp1
{
    public partial class LoginForm : Form
    {
        private readonly IUsuarioService _usuarioService;

        // Ya NO inyectamos MainForm acá; cada formulario cumple una sola responsabilidad [1]
        public LoginForm(IUsuarioService usuarioService)
        {
            InitializeComponent();
            _usuarioService = usuarioService;
        }

        private async void btnLogin_Click_1(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }

            btnLogin.Enabled = false;

            try
            {
                var request = new LoginRequestDTO
                {
                    Email = txtEmail.Text.Trim(),
                    Contrasenia = txtPassword.Text
                };

                var usuarioLogueado = await _usuarioService.LoginAsync(request);

                if (usuarioLogueado != null)
                {
                    // 1. Guardamos la sesión activa global para saber quién opera el sistema [1]
                    SesionActual.UsuarioId = usuarioLogueado.Id;
                    SesionActual.Nombre = usuarioLogueado.Nombre;
                    SesionActual.Email = usuarioLogueado.Email;
                    SesionActual.Rol = usuarioLogueado.Rol; // Ej: "Administrador", "Mozo", "Cocinero"

                    // 2. Marcamos éxito y cerramos la ventanita modal de login
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    lblError.Text = "Email o contraseña incorrectos.";
                }
            }
            catch (Exception ex)
            {
                lblError.Text = $"Error de conexión con la base de datos: {ex.Message}";
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}