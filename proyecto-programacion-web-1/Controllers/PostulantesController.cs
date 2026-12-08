using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Gestión de perfil profesional, hoja de vida en PDF y habilidades del postulante.
/// </summary>
[Authorize(Roles = "Postulante")]
public class PostulantesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public PostulantesController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> MiPerfil()
    {
        var postulante = await ObtenerPostulanteActualAsync();
        if (postulante is null) return NotFound();

        return View(new PerfilPostulanteViewModel
        {
            Id = postulante.Id,
            NombreCompleto = postulante.Usuario?.NombreCompleto ?? string.Empty,
            Ci = postulante.Ci,
            Telefono = postulante.Telefono,
            TituloProfesional = postulante.TituloProfesional,
            ResumenProfesional = postulante.ResumenProfesional,
            AniosExperiencia = postulante.AniosExperiencia,
            CvRutaActual = postulante.CvRuta,
            Habilidades = postulante.Habilidades.OrderBy(h => h.Nombre).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MiPerfil(PerfilPostulanteViewModel model)
    {
        var postulante = await ObtenerPostulanteActualAsync();
        if (postulante is null) return NotFound();

        if (model.ArchivoCv is not null)
        {
            var ext = Path.GetExtension(model.ArchivoCv.FileName).ToLowerInvariant();
            if (ext != ".pdf")
            {
                ModelState.AddModelError(nameof(model.ArchivoCv), "Solo se permiten archivos en formato PDF.");
            }
            else if (model.ArchivoCv.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(nameof(model.ArchivoCv), "El archivo PDF no debe superar los 5 MB.");
            }
        }

        if (!ModelState.IsValid)
        {
            model.NombreCompleto = postulante.Usuario?.NombreCompleto ?? string.Empty;
            model.CvRutaActual = postulante.CvRuta;
            model.Habilidades = postulante.Habilidades.OrderBy(h => h.Nombre).ToList();
            return View(model);
        }

        postulante.Ci = model.Ci?.Trim();
        postulante.Telefono = model.Telefono?.Trim();
        postulante.TituloProfesional = model.TituloProfesional.Trim();
        postulante.ResumenProfesional = model.ResumenProfesional?.Trim();
        postulante.AniosExperiencia = model.AniosExperiencia;

        if (model.ArchivoCv is not null && model.ArchivoCv.Length > 0)
        {
            var carpeta = Path.Combine(_env.WebRootPath, "uploads", "cvs");
            Directory.CreateDirectory(carpeta);

            var nombreArchivo = $"cv_{postulante.Id}_{Guid.NewGuid():N}.pdf";
            var rutaFisica = Path.Combine(carpeta, nombreArchivo);

            await using var stream = new FileStream(rutaFisica, FileMode.Create);
            await model.ArchivoCv.CopyToAsync(stream);

            postulante.CvRuta = $"/uploads/cvs/{nombreArchivo}";
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Tu perfil profesional y hoja de vida se actualizaron correctamente.";
        return RedirectToAction(nameof(MiPerfil));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarHabilidad(string nombre, string nivel)
    {
        var postulante = await ObtenerPostulanteActualAsync();
        if (postulante is null) return NotFound();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            TempData["Error"] = "Ingresa el nombre de la habilidad.";
            return RedirectToAction(nameof(MiPerfil));
        }

        var limpio = nombre.Trim();
        var yaExiste = postulante.Habilidades.Any(h => h.Nombre.Equals(limpio, StringComparison.OrdinalIgnoreCase));
        if (!yaExiste)
        {
            _context.Habilidades.Add(new Habilidad
            {
                PostulanteId = postulante.Id,
                Nombre = limpio,
                Nivel = string.IsNullOrWhiteSpace(nivel) ? "Intermedio" : nivel
            });
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Habilidad '{limpio}' agregada.";
        }

        return RedirectToAction(nameof(MiPerfil));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarHabilidad(int habilidadId)
    {
        var postulante = await ObtenerPostulanteActualAsync();
        if (postulante is null) return NotFound();

        var hab = await _context.Habilidades
            .FirstOrDefaultAsync(h => h.Id == habilidadId && h.PostulanteId == postulante.Id);

        if (hab is not null)
        {
            _context.Habilidades.Remove(hab);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Habilidad eliminada.";
        }

        return RedirectToAction(nameof(MiPerfil));
    }

    private async Task<Postulante?> ObtenerPostulanteActualAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await _context.Postulantes
            .Include(p => p.Usuario)
            .Include(p => p.Habilidades)
            .FirstOrDefaultAsync(p => p.UsuarioId == userId);
    }
}
