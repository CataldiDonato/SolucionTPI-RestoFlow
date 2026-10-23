using API.Clients;
using Microsoft.Extensions.DependencyInjection;
using WinFormsApp1;

namespace RestoFlow.WinForms
{
    // Clase global para saber quién inició sesión y qué rol tiene.
    // El token JWT lo guarda API.Clients.ApiClient y viaja en cada pedido a la API.
    public static class SesionActual
    {
        public static int UsuarioId { get; set; }
        public static string Nombre { get; set; } = string.Empty;
        public static string Email { get; set; } = string.Empty;
        public static string Rol { get; set; } = string.Empty; // "Administrador", "Mozo", "Cocinero"

        public static void CerrarSesion()
        {
            UsuarioId = 0;
            Nombre = string.Empty;
            Email = string.Empty;
            Rol = string.Empty;
        }
    }

    static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Montos y fechas con formato argentino ($ 1.234,50 - dd/MM/yyyy)
            var cultura = new System.Globalization.CultureInfo("es-AR");
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = cultura;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = cultura;
            Thread.CurrentThread.CurrentCulture = cultura;
            Thread.CurrentThread.CurrentUICulture = cultura;

            // Configurar Inyección de Dependencias
            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            // La aplicación de escritorio ya no accede a la base de datos: todo pasa por la WebAPI
            // (que es la que crea la base si no existe). Bucle de Login / Logout continuo:
            while (true)
            {
                using (var loginForm = ServiceProvider.GetRequiredService<LoginForm>())
                {
                    // Si canceló o cerró la ventanita de login sin autenticarse, salimos de la app
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }

                // Si el login fue exitoso, abrimos el MainForm
                var mainForm = ServiceProvider.GetRequiredService<MainForm>();
                System.Windows.Forms.Application.Run(mainForm);

                // Si al cerrar MainForm no hay sesión activa, el bucle vuelve a mostrar el LoginForm (Logout)
                if (!string.IsNullOrEmpty(SesionActual.Email))
                {
                    break; // Se cerró la app definitivamente
                }
            }
        }

        private static void ConfigureServices(ServiceCollection services)
        {
            // --- CLIENTES DE LA API (HttpClient + JWT) ---
            services.AddSingleton<AuthApiClient>();
            services.AddSingleton<UsuarioApiClient>();
            services.AddSingleton<MesaApiClient>();
            services.AddSingleton<ReservaApiClient>();
            services.AddSingleton<CategoriaApiClient>();
            services.AddSingleton<ProductoApiClient>();
            services.AddSingleton<ComandaApiClient>();
            services.AddSingleton<DashboardApiClient>();
            services.AddSingleton<ReporteApiClient>();

            // --- FORMULARIOS (Capa WinForms) ---
            services.AddTransient<LoginForm>();
            services.AddTransient<MainForm>();
            services.AddTransient<HomeForm>(); // Dashboard
            services.AddTransient<UsuarioForm>();
            services.AddTransient<UsuarioEditForm>();
            services.AddTransient<MesaForm>();
            services.AddTransient<MesaEditForm>();
            services.AddTransient<ReservaForm>();
            services.AddTransient<ReservaEditForm>();
            services.AddTransient<ProductoForm>();
            services.AddTransient<ProductoEditForm>();
            services.AddTransient<CategoriaEditForm>();
            services.AddTransient<ComandaForm>();
            services.AddTransient<ComandaEditForm>();
            services.AddTransient<CocinaForm>();
            services.AddTransient<ReportesForm>();
        }
    }
}
