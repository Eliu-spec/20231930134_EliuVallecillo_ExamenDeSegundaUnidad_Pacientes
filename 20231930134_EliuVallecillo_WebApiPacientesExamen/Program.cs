using _20231930134_EliuVallecillo_WebApiPacientesExamen.Databases;
using _20231930134_EliuVallecillo_WebApiPacientesExamen.Repositories;
using _20231930134_EliuVallecillo_WebApiPacientesExamen.Services.AppService;
using _20231930134_EliuVallecillo_WebApiPacientesExamen.Services.DomainService;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controladores
builder.Services.AddControllers();

// Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Inyección de dependencias
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<IPacienteAppService, PacienteAppService>();
builder.Services.AddScoped<PacienteDomainService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();