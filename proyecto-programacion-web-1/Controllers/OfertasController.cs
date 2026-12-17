using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.Services;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

public class OfertasController : Controller
{
    private readonly IOfertaRepository _ofertaRepository;
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly IEmpresaRepository _empresaRepository;
    private readonly IPostulanteRepository _postulanteRepository;
    private readonly IPostulacionRepository _postulacionRepository;

    public OfertasController(
        IOfertaRepository ofertaRepository,
        ICategoriaRepository categoriaRepository,
        IEmpresaRepository empresaRepository,
        IPostulanteRepository postulanteRepository,
        IPostulacionRepository postulacionRepository)
    {
        _ofertaRepository = ofertaRepository;
        _categoriaRepository = categoriaRepository;
        _empresaRepository = empresaRepository;
        _postulanteRepository = postulanteRepository;
        _postulacionRepository = postulacionRepository;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var oferta = await _ofertaRepository.GetByIdDetalleAsync(id);
        if (oferta is null) return NotFound();

        if (User.Identity?.IsAuthenticated == true && User.IsInRole("Postulante") &&
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            var postulante = await _postulanteRepository.GetByUsuarioIdConDetallesAsync(userId);
            if (postulante is not null)
            {
                ViewBag.AfinidadEstimada = AfinidadService.CalcularAfinidad(oferta, postulante);
                ViewBag.YaPostulo = await _postulacionRepository.ExistePostulacionAsync(id, postulante.Id);
            }
        }

        return View(oferta);
    }

    [Authorize(Roles = "Administrador,Reclutador")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        int? usuarioReclutadorId = User.IsInRole("Reclutador")
            ? int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
            : null;

        var ofertas = (await _ofertaRepository.GetParaGestionAsync(usuarioReclutadorId)).ToList();
        var vigentes = ofertas.Count(o => o.EstaVigente);
        var totalPostulaciones = ofertas.Sum(o => o.Postulaciones.Count);

        var vm = new OfertasGestionViewModel
        {
            Ofertas = ofertas,
            Resumen =
            [
                new ResumenBoxViewModel { Titulo = "Total Vacantes", Valor = ofertas.Count.ToString(), Subtitulo = "Publicadas en el sistema", ColorClase = "primary" },
                new ResumenBoxViewModel { Titulo = "Vacantes Vigentes", Valor = vigentes.ToString(), Subtitulo = "Abiertas a postulación", ColorClase = "success" },
                new ResumenBoxViewModel { Titulo = "Postulaciones Recibidas", Valor = totalPostulaciones.ToString(), Subtitulo = "Candidatos en seguimiento", ColorClase = "info" }
            ]
        };

        return View(vm);
    }

    [Authorize(Roles = "Administrador,Reclutador")]
    [HttpGet]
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
            var empresa = await _empresaRepository.GetByUsuarioIdAsync(userId);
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

        await _ofertaRepository.AddAsync(oferta);
        await _ofertaRepository.SaveChangesAsync();
        await _ofertaRepository.SincronizarHabilidadesAsync(oferta.Id, model.HabilidadesTexto);

        TempData["Success"] = "Oferta laboral publicada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador,Reclutador")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var oferta = await _ofertaRepository.GetByIdConEmpresaAsync(id);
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

        var oferta = await _ofertaRepository.GetByIdConEmpresaAsync(id);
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

        _ofertaRepository.Update(oferta);
        await _ofertaRepository.SaveChangesAsync();
        await _ofertaRepository.SincronizarHabilidadesAsync(oferta.Id, model.HabilidadesTexto);

        TempData["Success"] = "Oferta laboral actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Administrador,Reclutador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        var oferta = await _ofertaRepository.GetByIdConEmpresaAsync(id);
        if (oferta is null) return NotFound();
        if (!PuedeGestionarOferta(oferta)) return Forbid();

        oferta.Activa = !oferta.Activa;
        _ofertaRepository.Update(oferta);
        await _ofertaRepository.SaveChangesAsync();

        TempData["Success"] = $"Oferta '{oferta.Titulo}' actualizada.";
        return RedirectToAction(nameof(Index));
    }

    private bool PuedeGestionarOferta(Oferta oferta)
    {
        if (User.IsInRole("Administrador")) return true;
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return oferta.Empresa?.UsuarioId == userId;
    }

    private async Task CargarCombosAsync(int? categoriaId = null, int? empresaId = null)
    {
        ViewBag.Categorias = new SelectList(
            await _categoriaRepository.GetActivasOrdenadasAsync(),
            "Id", "Nombre", categoriaId);

        if (User.IsInRole("Administrador"))
        {
            ViewBag.Empresas = new SelectList(
                await _empresaRepository.GetActivasOrdenadasAsync(),
                "Id", "RazonSocial", empresaId);
        }
    }
}
