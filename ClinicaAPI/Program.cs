using ClinicaAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Añadir controladores
builder.Services.AddControllers();

// Aquí estamos "inyectando" el DbContext que creamos
builder.Services.AddDbContext<ClinicaContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("MySQLConnection"),
    ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("MySQLConnection"))));

// Configurar Swagger (la interfaz de pruebas)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Asegurarse de que Swagger se vea siempre (para pruebas)
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();