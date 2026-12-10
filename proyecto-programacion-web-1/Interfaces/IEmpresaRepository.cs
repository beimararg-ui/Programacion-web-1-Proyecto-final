using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Interfaces;

/// <summary>
/// Repositorio específico para empresas reclutadoras.
/// </summary>
public interface IEmpresaRepository : IRepository<Empresa>
{
    Task<IEnumerable<Empresa>> GetAllConDetallesAsync();
    Task<IEnumerable<Empresa>> GetActivasOrdenadasAsync();
    Task<Empresa?> GetByUsuarioIdAsync(int usuarioId);
    Task<int> CountActivasAsync();
}
