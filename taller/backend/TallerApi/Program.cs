using Microsoft.EntityFrameworkCore;
using TallerApi.Data;
using TallerApi.Services;

var builder = WebApplication.CreateBuilder(args);

// La cadena de conexión viene de User Secrets (desarrollo) o variable de entorno ConnectionStrings__Default
builder.Services.AddDbContext<TallerDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
     .UseSnakeCaseNamingConvention());

builder.Services.AddScoped<IEstatusService, EstatusService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IAutoService, AutoService>();
builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
builder.Services.AddScoped<IServicioService, ServicioService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(o => o.AddPolicy("front", p =>
    p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("front");
app.MapControllers();
app.Run();
