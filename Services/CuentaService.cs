using Microsoft.AspNetCore.Identity;
using AutenticacionSegura.Models;
using System.Security.Claims;

namespace AutenticacionSegura.Services;

public enum ResultadoRecuperacion
{
    UsuarioNoEncontrado,
    UsuarioInactivo,
    CorreoEnviado
}

public class CuentaService(
    UserManager<Usuario> users,
    SignInManager<Usuario> sign,
    IEmailService email)
{
    // Registrar un nuevo cliente
    public async Task<IdentityResult> Registrar(RegistroForm f)
    {
        var u = new Usuario
        {
            Nombre = f.Nombre,
            Email = f.Correo,
            UserName = f.Correo
        };

        var r = await users.CreateAsync(u, f.Clave);

        if (!r.Succeeded)
        {
            return r;
        }

        // Asignar el rol Cliente
        r = await users.AddToRoleAsync(u, "Cliente");

        if (!r.Succeeded)
        {
            await users.DeleteAsync(u);
        }

        return r;
    }

    // Iniciar sesión
    public async Task<bool> Login(LoginForm f)
    {
        var u = await users.FindByEmailAsync(f.Correo);

        if (u == null || !u.Activo)
        {
            return false;
        }

        var resultado = await sign.PasswordSignInAsync(
            u, f.Clave, f.Recordarme, true);

        return resultado.Succeeded;
    }

    // Cerrar sesión
    public Task Salir()
    {
        return sign.SignOutAsync();
    }

    // Consultar el perfil del usuario
    public Task<Usuario?> Perfil(ClaimsPrincipal p)
    {
        return users.GetUserAsync(p);
    }

    // Cambiar contraseña
    public async Task<IdentityResult> Cambiar(
        ClaimsPrincipal p, CambioForm f)
    {
        var u = await users.GetUserAsync(p);

        if (u == null)
        {
            return Error();
        }

        var r = await users.ChangePasswordAsync(
            u, f.Actual, f.Clave);

        if (r.Succeeded)
        {
            await sign.RefreshSignInAsync(u);
        }

        return r;
    }

    // Recuperar contraseña mediante correo
    public async Task<ResultadoRecuperacion> Recuperar(
        string correo, Func<string, string> enlace)
    {
        var u = await users.FindByEmailAsync(correo);

        if (u == null)
        {
            Console.WriteLine("El usuario no existe.");
            return ResultadoRecuperacion.UsuarioNoEncontrado;
        }

        if (!u.Activo)
        {
            Console.WriteLine("El usuario está deshabilitado.");
            return ResultadoRecuperacion.UsuarioInactivo;
        }

        // Generar token de recuperación
        var token = await users.GeneratePasswordResetTokenAsync(u);

        Console.WriteLine("Token generado correctamente.");
        Console.WriteLine("Enviando correo...");

        // Enviar correo electrónico
        await email.Enviar(correo, enlace(token));

        Console.WriteLine("Envío SMTP completado.");
        return ResultadoRecuperacion.CorreoEnviado;
    }

    // Restablecer contraseña mediante token
    public async Task<IdentityResult> Restablecer(NuevaClaveForm f)
    {
        var u = await users.FindByEmailAsync(f.Correo);

        if (u == null || !u.Activo)
        {
            return Error();
        }

        return await users.ResetPasswordAsync(
            u, f.Token, f.Clave);
    }

    // Generar mensaje de error
    private static IdentityResult Error()
    {
        return IdentityResult.Failed(new IdentityError
        {
            Description = "Operación no válida."
        });
    }
}