
using AD02_MantenimientoAutomotriz.Data;
using AD02_MantenimientoAutomotriz.Services;

var builder = WebApplication.CreateBuilder(args);

// =============================================
// REGISTRO DE SERVICIOS MVC
// =============================================

builder.Services.AddControllersWithViews();

// =============================================
// INYECCION DE DEPENDENCIAS
// =============================================

// Capa de datos
builder.Services.AddScoped<ConexionBD>();
builder.Services.AddScoped<IMantenimientoRepository,
    MantenimientoRepository>();

// Capa de negocio
builder.Services.AddScoped<IMantenimientoService,
    MantenimientoService>();

var app = builder.Build();

// =============================================
// CONFIGURACION DEL PIPELINE HTTP
// =============================================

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
    pattern: "{controller=Mantenimientos}/{action=Index}/{id?}");
app.Run();
