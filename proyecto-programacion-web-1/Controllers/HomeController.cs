using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Controlador principal de la bolsa de trabajo pública y filtros AJAX en tiempo real.
/// </summary>
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new BolsaEmpleoViewModel();

        try
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);

            ViewBag.Categorias = new SelectList(
                await _context.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync(),
                "Id", "Nombre");

            vm.Ofertas = await _context.Ofertas
                .Include(o => o.Empresa)
                .Include(o => o.Categoria)
                .Include(o => o.HabilidadesRequeridas)
                .Where(o => o.Activa && o.FechaExpiracion >= hoy && o.Empresa != null && o.Empresa.Activo)
                .OrderByDescending(o => o.FechaPublicacion)
                .ToListAsync();

            vm.TotalOfertasVigentes = vm.Ofertas.Count;
            vm.TotalEmpresas = await _context.Empresas.CountAsync(e => e.Activo);
            vm.TotalPostulaciones = await _context.Postulaciones.CountAsync();

            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Postulante"))
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(userIdStr, out var userId))
                {
                    var ids = await _context.Postulaciones
                        .Where(p => p.Postulante != null && p.Postulante.UsuarioId == userId)
                        .Select(p => p.OfertaId)
                        .ToListAsync();
                    vm.OfertasPostuladasIds = ids.ToHashSet();
                }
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
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var query = _context.Ofertas
            .Include(o => o.Empresa)
            .Include(o => o.Categoria)
            .Include(o => o.HabilidadesRequeridas)
            .Where(o => o.Activa && o.FechaExpiracion >= hoy && o.Empresa != null && o.Empresa.Activo);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(o =>
                o.Titulo.ToLower().Contains(term) ||
                o.Descripcion.ToLower().Contains(term) ||
                o.Empresa!.RazonSocial.ToLower().Contains(term) ||
                o.HabilidadesRequeridas.Any(h => h.Nombre.ToLower().Contains(term)));
        }

        if (categoriaId.HasValue)
        {
            query = query.Where(o => o.CategoriaId == categoriaId.Value);
        }

        if (!string.IsNullOrWhiteSpace(modalidad))
        {
            query = query.Where(o => o.Modalidad == modalidad);
        }

        if (salarioMin.HasValue && salarioMin.Value > 0)
        {
            query = query.Where(o => o.SalarioMax >= salarioMin.Value);
        }

        var ofertas = await query.OrderByDescending(o => o.FechaPublicacion).ToListAsync();

        var postuladas = new HashSet<int>();
        if (User.Identity?.IsAuthenticated == true && User.IsInRole("Postulante") &&
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            var ids = await _context.Postulaciones
                .Where(p => p.Postulante != null && p.Postulante.UsuarioId == userId)
                .Select(p => p.OfertaId)
                .ToListAsync();
            postuladas = ids.ToHashSet();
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
