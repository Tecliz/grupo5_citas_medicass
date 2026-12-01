using System.Text.Json.Serialization;
using ClinicaElBuenPastor.Api.Middleware;
using ClinicaElBuenPastor.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Singleton: las listas en memoria deben vivir mientras corre la app
builder.Services.AddSingleton<IPacienteService, PacienteService>();
builder.Services.AddSingleton<IMedicoService, MedicoService>();
builder.Services.AddSingleton<ICitaService, CitaService>();

var app = builder.Build();

app.UseExceptionHandler();
app.MapControllers();

app.Run();