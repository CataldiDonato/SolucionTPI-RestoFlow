using Application.Services;
using DTOs;
using RestoFlow.WinForms;

// ?? CAMBIAMOS ESTA LÍNEA PARA QUE COINCIDA CON TU PROYECTO ACTUAL
namespace WinFormsApp1
{
    public partial class LoginForm : Form // Asegurate de que mantenga el "partial" y el ": Form" [2]
    {
        private readonly IUsuarioService _usuarioService;
        private readonly MainForm _mainForm;

        public LoginForm(IUsuarioService usuarioService, MainForm mainForm)
        {
            InitializeComponent();
            _usuarioService = usuarioService;
            _mainForm = mainForm;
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
                    this.Hide();
                    _mainForm.ShowDialog();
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