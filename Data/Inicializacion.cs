using Microsoft.AspNetCore.Identity;
using AutenticacionSegura.Models;

namespace AutenticacionSegura.Data;

public static class Inicializacion
{
    public static async Task Crear(IServiceProvider sp, IConfiguration config)
    {
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<Usuario>>();

        // Crear los roles del sistema
        foreach (var rol in new[] { "Cliente", "Administrador" })
        {
            if (!await roles.RoleExistsAsync(rol))
            {
                var resultado = await roles.CreateAsync(new IdentityRole(rol));

                if (!resultado.Succeeded)
                {
                    throw new Exception("No se pudo crear el rol");
                }
            }
        }

        // Verificar si ya existe un administrador
        if ((await users.GetUsersInRoleAsync("Administrador")).Count > 0)
        {
            return;
        }

        // Obtener las credenciales desde User Secrets
        var correo = config["Admin:Correo"];
        var clave = config["Admin:Clave"];

        // Validar las credenciales
        if (string.IsNullOrWhiteSpace(correo) ||
            string.IsNullOrWhiteSpace(clave))
        {
            throw new Exception("Configure Admin:Correo y Admin:Clave en User Secrets.");
        }

        // Verificar si el correo ya existe
        if (await users.FindByEmailAsync(correo) != null)
        {
            throw new Exception("El correo inicial ya existe.");
        }

        // Preparar el usuario administrador
        var u = new Usuario
        {
            Nombre = "Administrador",
            Email = correo,
            UserName = correo,
            Activo = true
        };

        // Crear el usuario y validar la contraseña
        var resultadoUsuario = await users.CreateAsync(u, clave);

        if (!resultadoUsuario.Succeeded)
        {
            throw new Exception(string.Join("; ",
                resultadoUsuario.Errors.Select(e => e.Description)));
        }

        // Asignar el rol Administrador
        var resultadoRol = await users.AddToRoleAsync(u, "Administrador");

        if (!resultadoRol.Succeeded)
        {
            throw new Exception("Error al asignar rol inicial");
        }
    }
}