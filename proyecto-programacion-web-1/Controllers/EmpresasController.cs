using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Gestión y auditoría de empresas reclutadoras desacoplada mediante IEmpresaRepository y ViewModels.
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

        return View(new EmpresaPerfilViewModel
        {
            RazonSocial = empresa.RazonSocial,
            Nit = empresa.Nit,
            Sector = empresa.Sector,
            Telefono = empresa.Telefono,
            Direccion = empresa.Direccion,
            Descripcion = empresa.Descripcion
        });
    }

    [Authorize(Roles = "Reclutador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MiEmpresa(EmpresaPerfilViewModel vm)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var empresa = await _empresaRepository.GetByUsuarioIdAsync(userId);
        if (empresa is null) return NotFound();

        if (!ModelState.IsValid) return View(vm);

        // Mapeo explícito: campos sensibles (Verificada, Activo, UsuarioId) nunca son modificables por el formulario
        empresa.RazonSocial = vm.RazonSocial.Trim();
        empresa.Nit = vm.Nit?.Trim();
        empresa.Sector = vm.Sector.Trim();
        empresa.Telefono = vm.Telefono?.Trim();
        empresa.Direccion = vm.Direccion?.Trim();
        empresa.Descripcion = vm.Descripcion?.Trim();

        _empresaRepository.Update(empresa);
        await _empresaRepository.SaveChangesAsync();

        TempData["Success"] = "Perfil empresarial actualizado correctamente.";
        return RedirectToAction(nameof(MiEmpresa));
    }
}
