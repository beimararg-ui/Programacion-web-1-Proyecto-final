using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Controlador principal de la bolsa de trabajo pública y filtros AJAX en tiempo real.
/// </summary>
public class HomeController : Controller
{
    private readonly IOfertaRepository _ofertaRepository;
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly IEmpresaRepository _empresaRepository;
    private readonly IPostulacionRepository _postulacionRepository;

    public HomeController(
        IOfertaRepository ofertaRepository,
        ICategoriaRepository categoriaRepository,
        IEmpresaRepository empresaRepository,
        IPostulacionRepository postulacionRepository)
    {
        _ofertaRepository = ofertaRepository;
        _categoriaRepository = categoriaRepository;
        _empresaRepository = empresaRepository;
        _postulacionRepository = postulacionRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var vm = new BolsaEmpleoViewModel();

        try
        {
            var categorias = await _categoriaRepository.GetActivasOrdenadasAsync();
            ViewBag.Categorias = new SelectList(categorias, "Id", "Nombre");

            vm.Ofertas = (await _ofertaRepository.BuscarVigentesAsync()).ToList();
            vm.TotalOfertasVigentes = vm.Ofertas.Count;
            vm.TotalEmpresas = await _empresaRepository.CountActivasAsync();
            vm.TotalPostulaciones = await _postulacionRepository.CountTotalAsync();
            vm.Resumen =
            [
                new ResumenBoxViewModel { Titulo = "Vacantes Vigentes", Valor = vm.TotalOfertasVigentes.ToString(), Subtitulo = "Empleos activos en Tarija", ColorClase = "primary" },
                new ResumenBoxViewModel { Titulo = "Empresas Verificadas", Valor = vm.TotalEmpresas.ToString(), Subtitulo = "Reclutadores registrados", ColorClase = "success" },
                new ResumenBoxViewModel { Titulo = "Postulaciones", Valor = vm.TotalPostulaciones.ToString(), Subtitulo = "Procesos en curso", ColorClase = "info" }
            ];

            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Postulante") &&
                int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                vm.OfertasPostuladasIds = await _postulacionRepository.GetOfertasPostuladasIdsPorUsuarioAsync(userId);
            }
        }
        catch
        {
            vm.BaseDatosDisponible = false;
            ViewBag.Categorias = new SelectList(Array.Empty<Categoria>(), "Id", "Nombre");
        }

        return View(vm);
    }

    /// <summary>
    /// Endpoint AJAX que devuelve tarjetas de vacantes filtradas sin recargar la página.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> BuscarOfertasAjax(string? q, int? categoriaId, string? modalidad, decimal? salarioMin)
    {
        var ofertas = await _ofertaRepository.BuscarVigentesAsync(q, categoriaId, modalidad, salarioMin);

        var postuladas = new HashSet<int>();
        if (User.Identity?.IsAuthenticated == true && User.IsInRole("Postulante") &&
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            postuladas = await _postulacionRepository.GetOfertasPostuladasIdsPorUsuarioAsync(userId);
        }

        ViewBag.OfertasPostuladasIds = postuladas;
        return PartialView("_ListaOfertasPartial", ofertas);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
