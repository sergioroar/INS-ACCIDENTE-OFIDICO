using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using INS.AccidenteOfidico.Aplicacion.Avisos;
using INS.AccidenteOfidico.Aplicacion.Ayuda;
using INS.AccidenteOfidico.Aplicacion.Catalogo;
using INS.AccidenteOfidico.Aplicacion.Contenido;
using INS.AccidenteOfidico.Aplicacion.Cuentas;
using INS.AccidenteOfidico.Aplicacion.Geografia;
using INS.AccidenteOfidico.Aplicacion.Reportes;
using INS.AccidenteOfidico.Aplicacion.Hospitales;
using INS.AccidenteOfidico.Datos;
using INS.AccidenteOfidico.Datos.Identidad;
using INS.AccidenteOfidico.Datos.Repositorios;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using INS.AccidenteOfidico.Web.Infraestructura;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.WebEncoders;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Todo POST exige token antifalsificación (RNF-09).
builder.Services.AddControllersWithViews(o =>
    {
        o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
        // Formularios con cultura invariante: el punto decimal de las coordenadas no depende de es-CO.
        var indice = o.ValueProviderFactories.IndexOf(o.ValueProviderFactories.OfType<FormValueProviderFactory>().Single());
        o.ValueProviderFactories[indice] = new FormularioInvarianteFactory();
    })
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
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
builder.Services.AddScoped<IRepositorioCuentas, RepositorioCuentas>();
builder.Services.AddScoped<ICuentaService, CuentaService>();
builder.Services.AddScoped<IReporteRepositorio, ReporteRepositorio>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddScoped<IGeografiaRepositorio, GeografiaRepositorio>();
builder.Services.AddScoped<IGeografiaService, GeografiaService>();
builder.Services.AddSingleton(TimeProvider.System);

// Cuentas de reportantes (RNF-03 a RNF-05): frase de al menos 10 caracteres y bloqueo tras 5 fallos.
builder.Services.AddIdentity<Usuario, IdentityRole<int>>(o =>
    {
        o.Password.RequiredLength = 10;
        o.Password.RequireDigit = false;
        o.Password.RequireLowercase = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireNonAlphanumeric = false;
        o.Password.RequiredUniqueChars = 1;
        o.User.RequireUniqueEmail = false;
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        o.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<AplicativoDbContext>()
    .AddErrorDescriber<DescriptorErroresIdentidad>()
    .AddPasswordValidator<ValidadorContrasenaGenerica>()
    .AddDefaultTokenProviders();
// La sesión dura 30 días deslizantes: el reportante vuelve a la vereda sin señal y necesita la sesión para sincronizar.
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Cuenta/Ingreso";
    o.AccessDeniedPath = "/Cuenta/Ingreso";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    // El script local (herramientas/local/iniciar-mac.command) sirve por http://localhost.
    o.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    o.ExpireTimeSpan = TimeSpan.FromDays(30);
    o.SlidingExpiration = true;
    // La API responde 401/403 en vez de redirigir a la página de ingreso: el teléfono necesita saber que perdió la sesión.
    o.Events.OnRedirectToLogin = c => RedirigirOCodigo(c, StatusCodes.Status401Unauthorized);
    o.Events.OnRedirectToAccessDenied = c => RedirigirOCodigo(c, StatusCodes.Status403Forbidden);
});
// La sincronización desde reporte.js envía el token en esta cabecera.
builder.Services.AddAntiforgery(o => o.HeaderName = "RequestVerificationToken");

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
app.UseStaticFiles(new StaticFileOptions
{
    // El navegador revisa el service worker en cada visita: una versión nueva se instala sin esperar la caché HTTP.
    OnPrepareResponse = c =>
    {
        if (c.Context.Request.Path.Equals("/sw.js", StringComparison.OrdinalIgnoreCase))
            c.Context.Response.Headers.CacheControl = "no-cache";
    },
});
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inicio}/{action=Index}/{id?}");

app.Run();

static Task RedirigirOCodigo(Microsoft.AspNetCore.Authentication.RedirectContext<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions> c, int codigo)
{
    if (c.Request.Path.StartsWithSegments("/api"))
    {
        c.Response.StatusCode = codigo;
        // Sin página HTML de error: el cliente de la API lee solo el código.
        var paginas = c.HttpContext.Features.Get<Microsoft.AspNetCore.Diagnostics.IStatusCodePagesFeature>();
        if (paginas is not null) paginas.Enabled = false;
    }
    else
        c.Response.Redirect(c.RedirectUri);
    return Task.CompletedTask;
}

/// <summary>Expuesta para las pruebas de integración.</summary>
public partial class Program;
