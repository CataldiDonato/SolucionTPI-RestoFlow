using Data;
using Application.Services;
using WebAPI;

var builder = WebApplication.CreateBuilder(args);

// 1. Control de Dependencias (Registros en el contenedor de .NET)
// Usamos Singleton para los repositorios en memoria para que no se borren los datos al navegar
builder.Services.AddSingleton<IMesaRepository, MesaRepository>();
builder.Services.AddSingleton<IReservaRepository, ReservaRepository>();

// Usamos Scoped para la lógica de los servicios
builder.Services.AddScoped<IMesaService, MesaService>();
builder.Services.AddScoped<IReservaService, ReservaService>();

// Configuración básica de Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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