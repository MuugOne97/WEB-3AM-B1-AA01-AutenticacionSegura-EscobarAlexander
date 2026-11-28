using Microsoft.AspNetCore.Identity;
namespace AutenticacionSegura.Models;
public class Usuario : IdentityUser { public string Nombre { get; set; } = ""; public bool Activo { get; set; } = true; }
