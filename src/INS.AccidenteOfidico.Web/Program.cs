using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using INS.AccidenteOfidico.Aplicacion.Avisos;
using INS.AccidenteOfidico.Aplicacion.Ayuda;
using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Aplicacion.Contenido;
using INS.AccidenteOfidico.Aplicacion.Hospitales;
using INS.AccidenteOfidico.Datos;
using INS.AccidenteOfidico.Datos.Repositorios;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.WebEncoders;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Todo POST exige token antifalsificación (RNF-09).
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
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
builder.Services.AddScoped<IAyudaRepositorio, AyudaRepositorio>();
builder.Services.AddScoped<IAyudaService, AyudaService>();
builder.Services.AddScoped<IAvisoRepositorio, AvisoRepositorio>();
builder.Services.AddScoped<IAvisoService, AvisoService>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

// Despliegue: `dotnet INS.AccidenteOfidico.Web.dll --inicializar-bd` aplica migraciones y semilla, y termina.
if (args.Contains("--inicializar-bd"))
{
    using var alcance = app.Services.CreateScope();
    var db = alcance.ServiceProvider.GetRequiredService<AplicativoDbContext>();
    var rutaSemilla = app.Configuration["Semilla:Ruta"] ?? Path.Combine(AppContext.BaseDirectory, "Semilla");
    await InicializadorBaseDatos.InicializarAsync(db, rutaSemilla, CancellationToken.None);
    app.Logger.LogInformation("Base de datos inicializada con la semilla de {Ruta}", rutaSemilla);
    return;
}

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
