using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using proyecto_programacion_web_1.Interfaces;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Auditoría y activación/desactivación de usuarios por el Administrador.
/// </summary>
[Authorize(Roles = "Administrador")]
public class UsuariosController : Controller
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuariosController(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var usuarios = await _usuarioRepository.GetAllConRolAsync();
        return View(usuarios);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(id);
        if (usuario is null) return NotFound();

        usuario.Activo = !usuario.Activo;
        _usuarioRepository.Update(usuario);
        await _usuarioRepository.SaveChangesAsync();

        TempData["Success"] = $"Estado de {usuario.NombreCompleto} actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
