using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AutenticacionSegura.Models;
namespace AutenticacionSegura.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<Usuario>(options) { }
