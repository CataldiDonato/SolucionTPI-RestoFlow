using Data;
using Application.Services;
using WebAPI;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Registrar el DbContext leyendo la Connection String del appsettings.json
builder.Services.AddDbContext<RestoFlowDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registrar los Repositorios como SCOPED (ahora que usamos Base de Datos física)
builder.Services.AddScoped<IMesaRepository, MesaRepository>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();

// Scoped para la lógica
builder.Services.AddScoped<IMesaService, MesaService>();
builder.Services.AddScoped<IReservaService, ReservaService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar Usuario en el Program.cs
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

// Registro de Repositorios (Capa Data)
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();

// Registro de Servicios (Capa Application.Services)
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();

var app = builder.Build();

// --- AUTOGENERACIÓN DE BASE DE DATOS ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<RestoFlowDbContext>();
        // context.Database.EnsureDeleted(); // Borra la base de datos vieja físicamente
        context.Database.EnsureCreated(); // Si la DB no existe, la crea con todas las tablas mapeadas [1]
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al asegurar la creación de la base de datos.");
    }
}
// ---------------------------------------

// 2. Configurar el pipeline HTTP (Middlewares)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 3. Mapeo de sus rutas (endpoints) de negocio
app.MapMesaEndpoints();
app.MapReservaEndpoints();

app.Run();