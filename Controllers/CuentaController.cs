using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using AutenticacionSegura.Models;
using AutenticacionSegura.Services;

namespace AutenticacionSegura.Controllers;

public class CuentaController(
    CuentaService servicio,
    IConfiguration config,
    ILogger<CuentaController> logger) : Controller
{
    // Mostrar formulario de inicio de sesión
    public IActionResult Login()
    {
        return View();
    }

    // Procesar inicio de sesión
    [HttpPost]
    public async Task<IActionResult> Login(LoginForm f)
    {
        if (ModelState.IsValid && await servicio.Login(f))
        {
            return RedirectToAction("Perfil");
        }

        ModelState.AddModelError("",
            "Correo o contraseña incorrectos, o cuenta no disponible.");

        return View(f);
    }

    // Mostrar formulario de registro
    public IActionResult Registro()
    {
        return View();
    }

    // Registrar un nuevo cliente
    [HttpPost]
    public async Task<IActionResult> Registro(RegistroForm f)
    {
        if (!ModelState.IsValid)
        {
            return View(f);
        }

        var r = await servicio.Registrar(f);

        if (r.Succeeded)
        {
            return RedirectToAction("Login");
        }

        Errores(r);

        return View(f);
    }

    // Cerrar sesión
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Salir()
    {
        await servicio.Salir();

        return RedirectToAction("Login");
    }

    // Mostrar perfil del usuario
    [Authorize]
    public async Task<IActionResult> Perfil()
    {
        return View(await servicio.Perfil(User));
    }

    // Mostrar formulario de cambio de contraseña
    [Authorize]
    public IActionResult Cambiar()
    {
        return View();
    }

    // Cambiar contraseña
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Cambiar(CambioForm f)
    {
        if (!ModelState.IsValid)
        {
            return View(f);
        }

        var r = await servicio.Cambiar(User, f);

        if (r.Succeeded)
        {
            return RedirectToAction("Perfil");
        }

        Errores(r);

        return View(f);
    }

    // Mostrar formulario de recuperación
    public IActionResult Recuperar()
    {
        return View();
    }

    // Solicitar recuperación de contraseña
    [HttpPost]
    public async Task<IActionResult> Recuperar(CorreoForm f)
    {
        if (!ModelState.IsValid)
        {
            return View(f);
        }

        try
        {
            await servicio.Recuperar(f.Correo, t =>
                (config["App:Url"] ?? "https://localhost:7240")
                + Url.Action("Restablecer", new
                {
                    correo = f.Correo,
                    token = t
                })
            );
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                "Error de correo: {Tipo}",
                ex.GetType().Name
            );
        }

        // Mensaje genérico por seguridad
        ViewBag.Mensaje =
            "Si la cuenta existe, se solicitará el envío del enlace.";

        return View(f);
    }

    // Mostrar formulario de nueva contraseña
    public IActionResult Restablecer(string correo, string token)
    {
        return View(new NuevaClaveForm
        {
            Correo = correo,
            Token = token
        });
    }

    // Restablecer contraseña
    [HttpPost]
    public async Task<IActionResult> Restablecer(NuevaClaveForm f)
    {
        if (!ModelState.IsValid)
        {
            return View(f);
        }

        var r = await servicio.Restablecer(f);

        if (r.Succeeded)
        {
            return RedirectToAction("Login");
        }

        Errores(r);

        return View(f);
    }

    // Mostrar acceso denegado
    public IActionResult Denegado()
    {
        return View();
    }

    // Mostrar errores de Identity
    private void Errores(IdentityResult r)
    {
        foreach (var e in r.Errors)
        {
            ModelState.AddModelError("", e.Description);
        }
    }
}