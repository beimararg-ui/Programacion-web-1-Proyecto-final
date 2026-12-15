using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Interfaces;

/// <summary>
/// Repositorio específico para ofertas laborales, filtros, habilidades requeridas y reportes LINQ.
/// </summary>
public interface IOfertaRepository : IRepository<Oferta>
{
    Task<IEnumerable<Oferta>> BuscarVigentesAsync(string? q = null, int? categoriaId = null, string? modalidad = null, decimal? salarioMin = null);
    Task<Oferta?> GetByIdDetalleAsync(int id);
    Task<Oferta?> GetByIdConEmpresaAsync(int id);
    Task<Oferta?> GetConPostulantesAsync(int ofertaId);
    Task<IEnumerable<Oferta>> GetParaGestionAsync(int? usuarioReclutadorId = null);
    Task<IEnumerable<Oferta>> GetParaReportesAsync(int? usuarioReclutadorId = null);
    Task SincronizarHabilidadesAsync(int ofertaId, string? habilidadesTexto);

    // Consultas LINQ to Entities (Filtrado, Proyección con Include y Agrupación)
    Task<List<OfertaPorVencerDto>> GetOfertasProximasACerrarAsync(int diasLimite = 25, int? usuarioReclutadorId = null);
    Task<List<OfertaProyeccionDto>> GetOfertasProyectadasAsync(decimal salarioTope = 5000m, int? usuarioReclutadorId = null);
    Task<List<ResumenCategoriaDto>> GetResumenPorCategoriaAsync(int? usuarioReclutadorId = null);
}
