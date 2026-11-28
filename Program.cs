using AutenticacionSegura.Data;
using AutenticacionSegura.Models;
using AutenticacionSegura.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Configurar MVC y protección de formularios
builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Conexión con SQL Server
builder.Services.AddDbContext<AppDbContext>(o =>
{
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

// Configuración de Identity
builder.Services.AddIdentity<Usuario, IdentityRole>(o =>
{
    // Correo único
    o.User.RequireUniqueEmail = true;

    // Seguridad de contraseñas
    o.Password.RequiredLength = 8;
    o.Password.RequireNonAlphanumeric = true;
    o.Password.RequireUppercase = true;
    o.Password.RequireLowercase = true;
    o.Password.RequireDigit = true;

    // Bloqueo temporal por intentos fallidos
    o.Lockout.MaxFailedAccessAttempts = 3;
    o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);

})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders()
.AddErrorDescriber<DescripcionesIdentity>();

// Configuración de cookies
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Cuenta/Login";
    o.AccessDeniedPath = "/Cuenta/Denegado";

    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    o.Cookie.SameSite = SameSiteMode.Lax;

    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = false;
});

// Validar la seguridad de la sesión
builder.Services.Configure<SecurityStampValidatorOptions>(o =>
{
    o.ValidationInterval = TimeSpan.Zero;
});

// Duración del token de recuperación
builder.Services.Configure<DataProtectionTokenProviderOptions>(o =>
{
    o.TokenLifespan = TimeSpan.FromMinutes(1);
});

// Registrar los servicios
builder.Services.AddScoped<CuentaService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<IEmailService, EmailService>();

var app = builder.Build();

// Configuración de la aplicación
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Ruta de administración
app.MapControllerRoute(
    name: "admin",
    pattern: "Admin/{action=Index}/{id?}",
    defaults: new { controller = "Admin" }
);

// Ruta principal
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}"
);

// Crear roles y administrador inicial
using (var scope = app.Services.CreateScope())
{
    await Inicializacion.Crear(
        scope.ServiceProvider,
        app.Configuration
    );
}

app.Run();