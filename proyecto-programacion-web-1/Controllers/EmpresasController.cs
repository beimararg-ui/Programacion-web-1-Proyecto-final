using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Gestión y auditoría de empresas reclutadoras.
/// </summary>
[Authorize]
public class EmpresasController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmpresasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Index()
    {
        var empresas = await _context.Empresas
            .Include(e => e.Usuario)
            .Include(e => e.Ofertas)
            .OrderBy(e => e.RazonSocial)
            .ToListAsync();
        return View(empresas);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        var empresa = await _context.Empresas.FindAsync(id);
        if (empresa is null) return NotFound();

        empresa.Activo = !empresa.Activo;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Estado de '{empresa.RazonSocial}' actualizado.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleVerificada(int id)
    {
        var empresa = await _context.Empresas.FindAsync(id);
        if (empresa is null) return NotFound();

        empresa.Verificada = !empresa.Verificada;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Verificación de '{empresa.RazonSocial}' actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Reclutador")]
    [HttpGet]
    public async Task<IActionResult> MiEmpresa()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var empresa = await _context.Empresas.FirstOrDefaultAsync(e => e.UsuarioId == userId);
        if (empresa is null) return NotFound();
        return View(empresa);
    }

    [Authorize(Roles = "Reclutador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MiEmpresa(Empresa model)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var empresa = await _context.Empresas.FirstOrDefaultAsync(e => e.UsuarioId == userId);
        if (empresa is null) return NotFound();

        ModelState.Remove(nameof(Empresa.UsuarioId));
        if (!ModelState.IsValid) return View(model);

        empresa.RazonSocial = model.RazonSocial.Trim();
        empresa.Nit = model.Nit?.Trim();
        empresa.Sector = model.Sector.Trim();
        empresa.Telefono = model.Telefono?.Trim();
        empresa.Direccion = model.Direccion?.Trim();
        empresa.Descripcion = model.Descripcion?.Trim();

        await _context.SaveChangesAsync();
        TempData["Success"] = "Perfil empresarial actualizado correctamente.";
        return RedirectToAction(nameof(MiEmpresa));
    }
}
