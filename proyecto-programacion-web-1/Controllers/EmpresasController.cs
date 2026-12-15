using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Gestión y auditoría de empresas reclutadoras desacoplada mediante IEmpresaRepository.
/// </summary>
[Authorize]
public class EmpresasController : Controller
{
    private readonly IEmpresaRepository _empresaRepository;

    public EmpresasController(IEmpresaRepository empresaRepository)
    {
        _empresaRepository = empresaRepository;
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var empresas = await _empresaRepository.GetAllConDetallesAsync();
        return View(empresas);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        var empresa = await _empresaRepository.GetByIdAsync(id);
        if (empresa is null) return NotFound();

        empresa.Activo = !empresa.Activo;
        _empresaRepository.Update(empresa);
        await _empresaRepository.SaveChangesAsync();

        TempData["Success"] = $"Estado de '{empresa.RazonSocial}' actualizado.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleVerificada(int id)
    {
        var empresa = await _empresaRepository.GetByIdAsync(id);
        if (empresa is null) return NotFound();

        empresa.Verificada = !empresa.Verificada;
        _empresaRepository.Update(empresa);
        await _empresaRepository.SaveChangesAsync();

        TempData["Success"] = $"Verificación de '{empresa.RazonSocial}' actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Reclutador")]
    [HttpGet]
    public async Task<IActionResult> MiEmpresa()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var empresa = await _empresaRepository.GetByUsuarioIdAsync(userId);
        if (empresa is null) return NotFound();
        return View(empresa);
    }

    [Authorize(Roles = "Reclutador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MiEmpresa(Empresa model)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var empresa = await _empresaRepository.GetByUsuarioIdAsync(userId);
        if (empresa is null) return NotFound();

        ModelState.Remove(nameof(Empresa.UsuarioId));
        if (!ModelState.IsValid) return View(model);

        empresa.RazonSocial = model.RazonSocial.Trim();
        empresa.Nit = model.Nit?.Trim();
        empresa.Sector = model.Sector.Trim();
        empresa.Telefono = model.Telefono?.Trim();
        empresa.Direccion = model.Direccion?.Trim();
        empresa.Descripcion = model.Descripcion?.Trim();

        _empresaRepository.Update(empresa);
        await _empresaRepository.SaveChangesAsync();

        TempData["Success"] = "Perfil empresarial actualizado correctamente.";
        return RedirectToAction(nameof(MiEmpresa));
    }
}
