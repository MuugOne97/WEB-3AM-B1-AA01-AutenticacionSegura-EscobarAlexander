using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutenticacionSegura.Services;

namespace AutenticacionSegura.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminController(AdminService servicio) : Controller
{
    // Listar los usuarios registrados
    public async Task<IActionResult> Index()
    {
        return View(await servicio.Listar());
    }

    // Actualizar el rol y estado del usuario
    [HttpPost]
    public async Task<IActionResult> Actualizar(
        string id, string rol, bool activo)
    {
        TempData["Mensaje"] = await servicio.Actualizar(id, rol, activo);

        return RedirectToAction("Index");
    }
}