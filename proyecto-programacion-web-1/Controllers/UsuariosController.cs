using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Auditoría y activación/desactivación de usuarios por el Administrador.
/// </summary>
[Authorize(Roles = "Administrador")]
public class UsuariosController : Controller
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly UserManager<Usuario> _userManager;

    public UsuariosController(
        IUsuarioRepository usuarioRepository,
        UserManager<Usuario> userManager)
    {
        _usuarioRepository = usuarioRepository;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var usuarios = await _usuarioRepository.GetAllOrdenadosAsync();
        var listado = new List<UsuarioListadoViewModel>();

        foreach (var u in usuarios)
        {
            var roles = await _userManager.GetRolesAsync(u);
            listado.Add(new UsuarioListadoViewModel
            {
                Id = u.Id,
                NombreCompleto = u.NombreCompleto,
                Email = u.Email ?? string.Empty,
                Rol = roles.Count > 0 ? string.Join(", ", roles) : "Sin rol",
                FechaCreacion = u.FechaCreacion,
                Activo = u.Activo
            });
        }

        return View(listado
            .OrderBy(u => u.Rol)
            .ThenBy(u => u.NombreCompleto)
            .ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        var usuario = await _userManager.FindByIdAsync(id.ToString());
        if (usuario is null) return NotFound();

        usuario.Activo = !usuario.Activo;
        await _userManager.UpdateAsync(usuario);

        TempData["Success"] = $"Estado de {usuario.NombreCompleto} actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
