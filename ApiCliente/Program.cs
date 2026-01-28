using Consul;
using ApiCliente.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Consul
builder.Services.AddSingleton<IConsulClient>(_ =>
    new ConsulClient(cfg =>
    {
        cfg.Address = new Uri("http://consul:8500");
    }));

// Base de datos (opcional)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddControllers();
builder.Services.AddHttpClient();  // ← AGREGAR ESTA LÍNEA
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Registrar servicio en Consul
var consul = app.Services.GetRequiredService<IConsulClient>();

var registration = new AgentServiceRegistration()
{
    ID = "cliente-service-1",
    Name = "cliente-service",
    Address = "apicliente",
    Port = 5082
};

await consul.Agent.ServiceRegister(registration);

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();

app.Run("http://0.0.0.0:5082");