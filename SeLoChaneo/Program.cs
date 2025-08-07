using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SeLoChaneo.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Servicios sin BaseAddress (cada uno lo define internamente)
builder.Services.AddHttpClient<ClienteService>();
builder.Services.AddHttpClient<EmpleadoService>();
builder.Services.AddHttpClient<VehiculoService>();
builder.Services.AddHttpClient<LavadoService>();
builder.Services.AddHttpClient<ReporteService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

// Ruta por defecto
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ClientesWeb}/{action=Index}/{id?}");

app.Run();

