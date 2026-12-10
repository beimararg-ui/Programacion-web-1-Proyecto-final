using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Interfaces;

/// <summary>
/// Repositorio específico para ofertas laborales, filtros y habilidades requeridas.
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
}
