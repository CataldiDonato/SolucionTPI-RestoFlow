using Application.Services;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using WinFormsApp1;

namespace RestoFlow.WinForms
{
    static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        [STAThread]
        static void Main()
        {
            // 1. Inicialización de estilos (Va SIN prefijo de System.Windows.Forms)
            ApplicationConfiguration.Initialize();

            // Configurar el contenedor de servicios
            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            // 2. Resolver el formulario de Login desde la Inyección de Dependencias
            var loginForm = ServiceProvider.GetRequiredService<LoginForm>();

            // 3. Arrancar la aplicación (Va CON el prefijo para evitar choques de namespaces)
            System.Windows.Forms.Application.Run(loginForm);
        }

        private static void ConfigureServices(ServiceCollection services)
        {
            // Registrar DbContext (SQL Server)
            services.AddDbContext<RestoFlowDbContext>(options =>
                options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RestoFlowDB;Trusted_Connection=True;MultipleActiveResultSets=true"));

            // Registrar Repositorios (Capa Data)
            services.AddScoped<IMesaRepository, MesaRepository>();
            services.AddScoped<IReservaRepository, ReservaRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();

            // Registrar Servicios (Capa Application.Services)
            services.AddScoped<IMesaService, MesaService>();
            services.AddScoped<IReservaService, ReservaService>();
            services.AddScoped<IUsuarioService, UsuarioService>();

            // Registrar los Formularios para que puedan recibir dependencias [1]
            services.AddTransient<LoginForm>();
            services.AddTransient<MainForm>();
            services.AddTransient<UsuarioForm>();
            services.AddTransient<MesaForm>();
            services.AddTransient<ReservaForm>();

            // para el home form y el dashboard
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddTransient<HomeForm>();
        }
    }
}