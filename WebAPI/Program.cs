using Application.Services;
using Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebAPI;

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
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Registrar Usuario en el Program.cs
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

// Registro de Repositorios (Capa Data)
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IComandaRepository, ComandaRepository>(); // -- agregado
builder.Services.AddScoped<IDetalleComandaRepository, DetalleComandaRepository>(); // -- agregado
builder.Services.AddSingleton<TokenService>();

// Registro de Servicios (Capa Application.Services)
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IComandaServices, ComandaServices>(); // -- agregado
builder.Services.AddScoped<IDetalleComandaServices, DetalleComandaServices>(); // -- agregado
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Reportes: repositorio con ADO.NET (SqlConnection/SqlCommand) + servicio
builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
builder.Services.AddScoped<IReporteService, ReporteService>();


var jwtKey = builder.Configuration["Jwt:Key"];
if (!string.IsNullOrEmpty(jwtKey))
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
            };
        });
    builder.Services.AddAuthorization();
}
// --------------------------------------------------------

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
app.UseManejoDeErrores(); // validaciones de negocio -> 400 con el mensaje
app.UseAuthentication();
app.UseAuthorization();

// 3. Mapeo de sus rutas (endpoints) de negocio
app.MapMesaEndpoints();
app.MapReservaEndpoints();
app.MapAuthEndpoints(); // Para que aparesca el endpoint de login en Swagger
app.MapUsuarioEndpoints();
app.MapCategoriaEndpoints();
app.MapProductoEndpoints();
app.MapComandaEndpoints();
app.MapReporteEndpoints();
app.MapDashboardEndpoints();

app.Run();
