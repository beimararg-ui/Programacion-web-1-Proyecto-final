using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Auditoría y activación/desactivación de usuarios por el Administrador.
/// </summary>
[Authorize(Roles = "Administrador")]
public class UsuariosController : Controller
{
    private readonly ApplicationDbContext _context;

    public UsuariosController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = await _context.Usuarios
            .Include(u => u.Rol)
            .OrderBy(u => u.Rol!.Nombre)
            .ThenBy(u => u.NombreCompleto)
            .ToListAsync();

        return View(usuarios);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound();

        usuario.Activo = !usuario.Activo;
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Estado de {usuario.NombreCompleto} actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
