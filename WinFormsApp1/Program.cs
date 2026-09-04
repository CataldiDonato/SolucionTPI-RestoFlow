using Application.Services;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WinFormsApp1;

namespace RestoFlow.WinForms
{
    // Clase global para saber quién inició sesión y qué rol tiene [1]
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

            // Configurar Inyección de Dependencias
            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            // 1. REQUISITO CÁTEDRA: Autogenerar la base de datos si no existe al arrancar
            using (var scope = ServiceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<RestoFlowDbContext>();
                dbContext.Database.EnsureCreated();
            }

            // 2. Bucle de Login / Logout continuo
            while (true)
            {
                using (var loginForm = ServiceProvider.GetRequiredService<LoginForm>())
                {
                    // Mostramos el Login como ventana modal
                    var resultadoLogin = loginForm.ShowDialog();

                    // Si canceló o cerró la ventanita de login sin autenticarse, salimos de la app
                    if (resultadoLogin != DialogResult.OK)
                    {
                        break;
                    }
                }

                // 3. Si el login fue exitoso, abrimos el MainForm
                var mainForm = ServiceProvider.GetRequiredService<MainForm>();
                System.Windows.Forms.Application.Run(mainForm);

                // Si al cerrar MainForm no hay sesión activa, el bucle vuelve a mostrar el LoginForm (Logout)
                if (string.IsNullOrEmpty(SesionActual.Email))
                {
                    continue;
                }
                else
                {
                    break; // Se cerró la app definitivamente
                }
            }
        }

        private static void ConfigureServices(ServiceCollection services)
        {
            // Registrar DbContext (SQL Server)
            services.AddDbContext<RestoFlowDbContext>(options =>
                options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RestoFlowDB_v2;Trusted_Connection=True;MultipleActiveResultSets=true"));

            // Registrar Repositorios (Capa Data)
            services.AddScoped<IMesaRepository, MesaRepository>();
            services.AddScoped<IReservaRepository, ReservaRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IProductoRepository, ProductoRepository>();

            // Registrar Servicios (Capa Application.Services)
            services.AddScoped<IMesaService, MesaService>();
            services.AddScoped<IReservaService, ReservaService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IProductoService, ProductoService>();

            // Registrar Formularios en el Contenedor [1]
            services.AddTransient<LoginForm>();
            services.AddTransient<MainForm>();
            services.AddTransient<UsuarioForm>();
            services.AddTransient<UsuarioEditForm>();
            services.AddTransient<MesaForm>();
            services.AddTransient<ReservaForm>();

            // para el home form y el dashboard
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddTransient<HomeForm>();
        }
    }
}