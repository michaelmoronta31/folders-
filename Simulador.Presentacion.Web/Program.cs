using Microsoft.EntityFrameworkCore;
using Simulador.Aplicacion.Servicios;
using Simulador.Dominio.Interfaces;
using Simulador.Infraestructura.Datos.Contexto;
using Simulador.Infraestructura.Datos.Repositorios;

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar conexión a base de datos
builder.Services.AddDbContext<SimuladorDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexionSimulador")));

// 2. Inyección de dependencias
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<IAccionRepositorio, AccionRepositorio>();
builder.Services.AddScoped<IInversionRepositorio, InversionRepositorio>();

builder.Services.AddScoped<UsuarioServicio>();
builder.Services.AddScoped<AccionServicio>();
builder.Services.AddScoped<InversionServicio>();

// 3. Servicios MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 4. Middleware de ASP.NET
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
