using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.Services;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Gestión de ofertas laborales para empresas reclutadoras/administradores y vista pública de detalle.
/// </summary>
public class OfertasController : Controller
{
    private readonly ApplicationDbContext _context;

    public OfertasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Detalle(int id)
    {
        var oferta = await _context.Ofertas
            .Include(o => o.Empresa)
            .Include(o => o.Categoria)
            .Include(o => o.HabilidadesRequeridas)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (oferta is null) return NotFound();

        if (User.Identity?.IsAuthenticated == true && User.IsInRole("Postulante") &&
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            var postulante = await _context.Postulantes
                .Include(p => p.Habilidades)
                .FirstOrDefaultAsync(p => p.UsuarioId == userId);

            if (postulante is not null)
            {
                ViewBag.AfinidadEstimada = AfinidadService.CalcularAfinidad(oferta, postulante);
                ViewBag.YaPostulo = await _context.Postulaciones
                    .AnyAsync(p => p.OfertaId == id && p.PostulanteId == postulante.Id);
            }
        }

        return View(oferta);
    }

    [Authorize(Roles = "Administrador,Reclutador")]
    public async Task<IActionResult> Index()
    {
        var query = _context.Ofertas
            .Include(o => o.Empresa)
            .Include(o => o.Categoria)
            .Include(o => o.Postulaciones)
            .AsQueryable();

        if (User.IsInRole("Reclutador"))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            query = query.Where(o => o.Empresa != null && o.Empresa.UsuarioId == userId);
        }

        var ofertas = await query.OrderByDescending(o => o.FechaPublicacion).ToListAsync();
        return View(ofertas);
    }

    [Authorize(Roles = "Administrador,Reclutador")]
    public async Task<IActionResult> Create()
    {
        await CargarCombosAsync();
        return View(new OfertaFormViewModel
        {
            FechaExpiracion = DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
            Activa = true
        });
    }

    [HttpPost]
    [Authorize(Roles = "Administrador,Reclutador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OfertaFormViewModel model)
    {
        int empresaId;
        if (User.IsInRole("Reclutador"))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var empresa = await _context.Empresas.FirstOrDefaultAsync(e => e.UsuarioId == userId);
            if (empresa is null)
            {
                ModelState.AddModelError(string.Empty, "No se encontró el perfil empresarial asociado.");
                await CargarCombosAsync(model.CategoriaId, model.EmpresaId);
                return View(model);
            }
            empresaId = empresa.Id;
        }
        else
        {
            empresaId = model.EmpresaId;
            if (empresaId <= 0)
            {
                ModelState.AddModelError(nameof(model.EmpresaId), "Seleccione una empresa.");
            }
        }

        if (model.SalarioMax > 0 && model.SalarioMax < model.SalarioMin)
        {
            ModelState.AddModelError(nameof(model.SalarioMax), "El salario máximo no puede ser menor al mínimo.");
        }

        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(model.CategoriaId, model.EmpresaId);
            return View(model);
        }

        var oferta = new Oferta
        {
            EmpresaId = empresaId,
            CategoriaId = model.CategoriaId,
            Titulo = model.Titulo.Trim(),
            Descripcion = model.Descripcion.Trim(),
            Modalidad = model.Modalidad,
            Ubicacion = model.Ubicacion.Trim(),
            SalarioMin = model.SalarioMin,
            SalarioMax = model.SalarioMax,
            ExperienciaMinimaAnios = model.ExperienciaMinimaAnios,
            FechaPublicacion = DateOnly.FromDateTime(DateTime.Today),
            FechaExpiracion = model.FechaExpiracion,
            Activa = model.Activa
        };

        _context.Ofertas.Add(oferta);
        await _context.SaveChangesAsync();

        await SincronizarHabilidadesOfertaAsync(oferta.Id, model.HabilidadesTexto);

        TempData["Success"] = "Oferta laboral publicada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador,Reclutador")]
    public async Task<IActionResult> Edit(int id)
    {
        var oferta = await _context.Ofertas
            .Include(o => o.Empresa)
            .Include(o => o.HabilidadesRequeridas)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (oferta is null) return NotFound();
        if (!PuedeGestionarOferta(oferta)) return Forbid();

        await CargarCombosAsync(oferta.CategoriaId, oferta.EmpresaId);
        return View(new OfertaFormViewModel
        {
            Id = oferta.Id,
            EmpresaId = oferta.EmpresaId,
            CategoriaId = oferta.CategoriaId,
            Titulo = oferta.Titulo,
            Descripcion = oferta.Descripcion,
            Modalidad = oferta.Modalidad,
            Ubicacion = oferta.Ubicacion,
            SalarioMin = oferta.SalarioMin,
            SalarioMax = oferta.SalarioMax,
            ExperienciaMinimaAnios = oferta.ExperienciaMinimaAnios,
            FechaExpiracion = oferta.FechaExpiracion,
            HabilidadesTexto = string.Join(", ", oferta.HabilidadesRequeridas.Select(h => h.Nombre)),
            Activa = oferta.Activa
        });
    }

    [HttpPost]
    [Authorize(Roles = "Administrador,Reclutador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OfertaFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var oferta = await _context.Ofertas
            .Include(o => o.Empresa)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (oferta is null) return NotFound();
        if (!PuedeGestionarOferta(oferta)) return Forbid();

        if (model.SalarioMax > 0 && model.SalarioMax < model.SalarioMin)
        {
            ModelState.AddModelError(nameof(model.SalarioMax), "El salario máximo no puede ser menor al mínimo.");
        }

        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(model.CategoriaId, model.EmpresaId);
            return View(model);
        }

        if (User.IsInRole("Administrador") && model.EmpresaId > 0)
        {
            oferta.EmpresaId = model.EmpresaId;
        }

        oferta.CategoriaId = model.CategoriaId;
        oferta.Titulo = model.Titulo.Trim();
        oferta.Descripcion = model.Descripcion.Trim();
        oferta.Modalidad = model.Modalidad;
        oferta.Ubicacion = model.Ubicacion.Trim();
        oferta.SalarioMin = model.SalarioMin;
        oferta.SalarioMax = model.SalarioMax;
        oferta.ExperienciaMinimaAnios = model.ExperienciaMinimaAnios;
        oferta.FechaExpiracion = model.FechaExpiracion;
        oferta.Activa = model.Activa;

        await _context.SaveChangesAsync();
        await SincronizarHabilidadesOfertaAsync(oferta.Id, model.HabilidadesTexto);

        TempData["Success"] = "Oferta laboral actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Administrador,Reclutador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        var oferta = await _context.Ofertas.Include(o => o.Empresa).FirstOrDefaultAsync(o => o.Id == id);
        if (oferta is null) return NotFound();
        if (!PuedeGestionarOferta(oferta)) return Forbid();

        oferta.Activa = !oferta.Activa;
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Oferta '{oferta.Titulo}' actualizada.";
        return RedirectToAction(nameof(Index));
    }

    private bool PuedeGestionarOferta(Oferta oferta)
    {
        if (User.IsInRole("Administrador")) return true;
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return oferta.Empresa?.UsuarioId == userId;
    }

    private async Task SincronizarHabilidadesOfertaAsync(int ofertaId, string? texto)
    {
        var anteriores = await _context.Habilidades.Where(h => h.OfertaId == ofertaId).ToListAsync();
        _context.Habilidades.RemoveRange(anteriores);

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var nombres = texto.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(15);

            foreach (var nombre in nombres)
            {
                _context.Habilidades.Add(new Habilidad
                {
                    OfertaId = ofertaId,
                    Nombre = nombre,
                    Nivel = "Intermedio"
                });
            }
        }

        await _context.SaveChangesAsync();
    }

    private async Task CargarCombosAsync(int? categoriaId = null, int? empresaId = null)
    {
        ViewBag.Categorias = new SelectList(
            await _context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync(),
            "Id", "Nombre", categoriaId);

        if (User.IsInRole("Administrador"))
        {
            ViewBag.Empresas = new SelectList(
                await _context.Empresas.Where(e => e.Activo).OrderBy(e => e.RazonSocial).ToListAsync(),
                "Id", "RazonSocial", empresaId);
        }
    }
}
