using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Aplicacion.Contenido;
using INS.AccidenteOfidico.Aplicacion.Hospitales;
using INS.AccidenteOfidico.Datos;
using INS.AccidenteOfidico.Datos.Repositorios;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.WebEncoders;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
// Las tildes y eñes se escriben tal cual en el HTML, no como entidades numéricas.
builder.Services.Configure<WebEncoderOptions>(o => o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
builder.Services.AddDbContext<AplicativoDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Aplicativo")));
builder.Services.AddScoped<IEspecieRepositorio, EspecieRepositorio>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<IContenidoRepositorio, ContenidoRepositorio>();
builder.Services.AddScoped<IContenidoService, ContenidoService>();
builder.Services.AddScoped<IHospitalRepositorio, HospitalRepositorio>();
builder.Services.AddScoped<IHospitalService, HospitalService>();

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
