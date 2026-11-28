using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AutenticacionSegura.Models;
using AutenticacionSegura.Data;
namespace AutenticacionSegura.Services;
public class AdminService(UserManager<Usuario> users, AppDbContext db) {
 public async Task<List<FilaUsuario>> Listar() { var lista=new List<FilaUsuario>(); foreach(var u in await users.Users.ToListAsync()) lista.Add(new FilaUsuario{Id=u.Id,Nombre=u.Nombre,Correo=u.Email??"",Activo=u.Activo,Rol=(await users.GetRolesAsync(u)).FirstOrDefault()??""}); return lista; }
 public async Task<string> Actualizar(string id,string rol,bool activo) {
  if(rol!="Cliente" && rol!="Administrador") return "Rol inválido";
  await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
  var u=await users.FindByIdAsync(id); if(u==null) return "Usuario no encontrado";
  var anterior=await users.GetRolesAsync(u);
  if(u.Activo && anterior.Contains("Administrador") && (!activo || rol!="Administrador") && (await users.GetUsersInRoleAsync("Administrador")).Count(x=>x.Activo)<=1) return "Debe existir un administrador activo";
  if(!anterior.Contains(rol)) { var r=await users.RemoveFromRolesAsync(u,anterior); if(!r.Succeeded) return "Error al quitar rol"; r=await users.AddToRoleAsync(u,rol); if(!r.Succeeded) return "Error al asignar rol"; }
  u.Activo=activo; if(!(await users.UpdateAsync(u)).Succeeded) return "Error al actualizar";
  if(!(await users.UpdateSecurityStampAsync(u)).Succeeded) return "Error al invalidar sesión";
  await tx.CommitAsync(); return "Usuario actualizado";
 }
}
