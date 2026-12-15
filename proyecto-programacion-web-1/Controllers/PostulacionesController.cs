using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.Services;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Gestión de postulaciones en un clic, cálculo de afinidad y seguimiento vía AJAX.
/// </summary>
[Authorize]
public class PostulacionesController : Controller
{
    private static readonly string[] EstadosValidos =
        ["Recibido", "En revisión", "Entrevista", "Seleccionado", "Descartado"];

    private readonly IPostulacionRepository _postulacionRepository;
    private readonly IOfertaRepository _ofertaRepository;
    private readonly IPostulanteRepository _postulanteRepository;

    public PostulacionesController(
        IPostulacionRepository postulacionRepository,
        IOfertaRepository ofertaRepository,
        IPostulanteRepository postulanteRepository)
    {
        _postulacionRepository = postulacionRepository;
        _ofertaRepository = ofertaRepository;
        _postulanteRepository = postulanteRepository;
    }

    [Authorize(Roles = "Postulante")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Postular(int ofertaId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var postulante = await _postulanteRepository.GetByUsuarioIdConDetallesAsync(userId);

        if (postulante is null)
        {
            TempData["Error"] = "Completa tu perfil antes de postular.";
            return RedirectToAction("MiPerfil", "Postulantes");
        }

        var oferta = await _ofertaRepository.GetByIdDetalleAsync(ofertaId);
        if (oferta is null || !oferta.EstaVigente)
        {
            TempData["Error"] = "La oferta seleccionada no está disponible.";
            return RedirectToAction("Index", "Home");
        }

        if (await _postulacionRepository.ExistePostulacionAsync(ofertaId, postulante.Id))
        {
            TempData["Error"] = "Ya te postulaste anteriormente a esta vacante.";
            return RedirectToAction(nameof(MisPostulaciones));
        }

        var afinidad = AfinidadService.CalcularAfinidad(oferta, postulante);

        await _postulacionRepository.AddAsync(new Postulacion
        {
            OfertaId = ofertaId,
            PostulanteId = postulante.Id,
            FechaPostulacion = DateTime.UtcNow,
            Estado = "Recibido",
            PorcentajeAfinidad = afinidad
        });
        await _postulacionRepository.SaveChangesAsync();

        TempData["Success"] = $"¡Postulación enviada con éxito! Afinidad calculada: {afinidad}%.";
        return RedirectToAction(nameof(MisPostulaciones));
    }

    [Authorize(Roles = "Postulante")]
    [HttpGet]
    public async Task<IActionResult> MisPostulaciones()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var lista = await _postulacionRepository.GetByPostulanteUsuarioAsync(userId);
        return View(lista);
    }

    [Authorize(Roles = "Administrador,Reclutador")]
    [HttpGet]
    public async Task<IActionResult> PorOferta(int ofertaId)
    {
        var oferta = await _ofertaRepository.GetConPostulantesAsync(ofertaId);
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

        var postulacion = await _postulacionRepository.GetByIdConEmpresaAsync(postulacionId);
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
        _postulacionRepository.Update(postulacion);
        await _postulacionRepository.SaveChangesAsync();

        return Json(new { ok = true, mensaje = "Estado actualizado.", estado = postulacion.Estado });
    }
}
