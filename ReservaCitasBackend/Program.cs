using Aplicacion.Interfaces;
using Aplicacion.Services;
using Infraestructura.Persistencia.BaseDatos;
using Infraestructura.Persistencia.Repositorios;
using ReservaCitasBackend.Controllers;
using ReservaCitasBackend.Repositorios.Interfaces;
using ReservaCitasBackend.Services;
using ReservaCitasBackend.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Añadir la conexion con la base de datos cuando se este creando la aplicacion
builder.Services.AddSqlServer<BD>(builder.Configuration.GetConnectionString("AppConnection"));

//Se da a conocer los servicio y las interfaz que implementa para llamar a la interfaz desde el controlador y asi ejecutar el metodo **Faltan par**
builder.Services.AddScoped<IAccounts, AccountsServices>();
builder.Services.AddScoped<IRepoAcc, RepoAcc>();

builder.Services.AddScoped<IAdminServices, AdmCitasServices>();
builder.Services.AddScoped<IRepoCitas, RepoCitas>();

builder.Services.AddScoped<IReservar, ReservarServices>();
builder.Services.AddSingleton<ICitasAuto, AutoCitasServices>();

builder.Services.AddScoped<IEmail, SendEmailService>();
builder.Services.AddSingleton<ILog, Log>();

//PERMITIR CORS PARA QUE EL FETCH PUEDA ACCEDER A LA API

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        builder => builder
            .WithOrigins("http://127.0.0.1:5500")
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

//PERMITIR CORS PARA QUE EL FETCH PUEDA ACCEDER A LA API
app.UseCors("AllowFrontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
