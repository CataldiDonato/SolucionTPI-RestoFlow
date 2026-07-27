using Data;
using Application.Services;
using WebAPI;

var builder = WebApplication.CreateBuilder(args);

// Usamos Singleton para los repositorios en memoria para que no se borren los datos al navegar
builder.Services.AddSingleton<IMesaRepository, MesaRepository>();
builder.Services.AddSingleton<IReservaRepository, ReservaRepository>();

// Scoped para la lógica
builder.Services.AddScoped<IMesaService, MesaService>();
builder.Services.AddScoped<IReservaService, ReservaService>();

// Swagger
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