using API.Clients;
using DTOs;
using RestoFlow.WinForms;

namespace WinFormsApp1
{
    public partial class LoginForm : Form
    {
        private readonly AuthApiClient _authClient;

        // Ya NO inyectamos MainForm acá; cada formulario cumple una sola responsabilidad
        public LoginForm(AuthApiClient authClient)
        {
            InitializeComponent();
            _authClient = authClient;
            this.AcceptButton = btnLogin; // Enter = Ingresar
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

                // La API valida las credenciales y devuelve un token JWT (queda guardado en ApiClient)
                var respuesta = await _authClient.LoginAsync(request);

                if (respuesta?.Usuario != null)
                {
                    // Guardamos la sesión activa global para saber quién opera el sistema
                    SesionActual.UsuarioId = respuesta.Usuario.Id;
                    SesionActual.Nombre = respuesta.Usuario.Nombre;
                    SesionActual.Email = respuesta.Usuario.Email;
                    SesionActual.Rol = respuesta.Usuario.Rol; // Ej: "Administrador", "Mozo", "Cocinero"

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
                lblError.Text = ex.Message;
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
