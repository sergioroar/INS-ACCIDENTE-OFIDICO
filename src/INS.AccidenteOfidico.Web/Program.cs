using System.Globalization;
using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Datos;
using INS.AccidenteOfidico.Datos.Repositorios;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AplicativoDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Aplicativo")));
builder.Services.AddScoped<IEspecieRepositorio, EspecieRepositorio>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();

var app = builder.Build();

var cultura = new CultureInfo("es-CO");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = [cultura],
    SupportedUICultures = [cultura],
});

if (!app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Pruebas"))
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Error/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inicio}/{action=Index}/{id?}");

app.Run();

/// <summary>Expuesta para las pruebas de integración.</summary>
public partial class Program;
