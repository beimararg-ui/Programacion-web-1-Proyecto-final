using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.Services;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Gestión de postulaciones en un clic, cálculo de afinidad y seguimiento de etapas vía AJAX.
/// </summary>
[Authorize]
public class PostulacionesController : Controller
{
    private static readonly string[] EstadosValidos =
        ["Recibido", "En revisión", "Entrevista", "Seleccionado", "Descartado"];

    private readonly ApplicationDbContext _context;

    public PostulacionesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Postulante")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Postular(int ofertaId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var postulante = await _context.Postulantes
            .Include(p => p.Habilidades)
            .FirstOrDefaultAsync(p => p.UsuarioId == userId);

        if (postulante is null)
        {
            TempData["Error"] = "Completa tu perfil antes de postular.";
            return RedirectToAction("MiPerfil", "Postulantes");
        }

        var oferta = await _context.Ofertas
            .Include(o => o.HabilidadesRequeridas)
            .FirstOrDefaultAsync(o => o.Id == ofertaId);

        if (oferta is null || !oferta.EstaVigente)
        {
            TempData["Error"] = "La oferta seleccionada no está disponible.";
            return RedirectToAction("Index", "Home");
        }

        var yaExiste = await _context.Postulaciones
            .AnyAsync(p => p.OfertaId == ofertaId && p.PostulanteId == postulante.Id);

        if (yaExiste)
        {
            TempData["Error"] = "Ya te postulaste anteriormente a esta vacante.";
            return RedirectToAction(nameof(MisPostulaciones));
        }

        var afinidad = AfinidadService.CalcularAfinidad(oferta, postulante);

        _context.Postulaciones.Add(new Postulacion
        {
            OfertaId = ofertaId,
            PostulanteId = postulante.Id,
            FechaPostulacion = DateTime.UtcNow,
            Estado = "Recibido",
            PorcentajeAfinidad = afinidad
        });

        await _context.SaveChangesAsync();
        TempData["Success"] = $"¡Postulación enviada con éxito! Afinidad calculada: {afinidad}%.";
        return RedirectToAction(nameof(MisPostulaciones));
    }

    [Authorize(Roles = "Postulante")]
    public async Task<IActionResult> MisPostulaciones()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var lista = await _context.Postulaciones
            .Include(p => p.Oferta)!.ThenInclude(o => o!.Empresa)
            .Include(p => p.Oferta)!.ThenInclude(o => o!.Categoria)
            .Where(p => p.Postulante != null && p.Postulante.UsuarioId == userId)
            .OrderByDescending(p => p.FechaPostulacion)
            .ToListAsync();

        return View(lista);
    }

    [Authorize(Roles = "Administrador,Reclutador")]
    public async Task<IActionResult> PorOferta(int ofertaId)
    {
        var oferta = await _context.Ofertas
            .Include(o => o.Empresa)
            .Include(o => o.Categoria)
            .Include(o => o.Postulaciones)
                .ThenInclude(p => p.Postulante)!.ThenInclude(c => c!.Usuario)
            .Include(o => o.Postulaciones)
                .ThenInclude(p => p.Postulante)!.ThenInclude(c => c!.Habilidades)
            .FirstOrDefaultAsync(o => o.Id == ofertaId);

        if (oferta is null) return NotFound();

        if (User.IsInRole("Reclutador"))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (oferta.Empresa?.UsuarioId != userId) return Forbid();
        }

        ViewBag.EstadosValidos = EstadosValidos;
        return View(oferta);
    }

    /// <summary>
    /// Actualización asíncrona del estado y observación de una postulación.
    /// </summary>
    [Authorize(Roles = "Administrador,Reclutador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActualizarEstadoAjax(int postulacionId, string estado, string? notaReclutador)
    {
        if (!EstadosValidos.Contains(estado))
        {
            return BadRequest(new { ok = false, mensaje = "Estado inválido." });
        }

        var postulacion = await _context.Postulaciones
            .Include(p => p.Oferta)!.ThenInclude(o => o!.Empresa)
            .FirstOrDefaultAsync(p => p.Id == postulacionId);

        if (postulacion is null)
        {
            return NotFound(new { ok = false, mensaje = "Postulación no encontrada." });
        }

        if (User.IsInRole("Reclutador"))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (postulacion.Oferta?.Empresa?.UsuarioId != userId)
            {
                return Forbid();
            }
        }

        postulacion.Estado = estado;
        postulacion.NotaReclutador = string.IsNullOrWhiteSpace(notaReclutador) ? null : notaReclutador.Trim();
        await _context.SaveChangesAsync();

        return Json(new { ok = true, mensaje = "Estado actualizado.", estado = postulacion.Estado });
    }
}
