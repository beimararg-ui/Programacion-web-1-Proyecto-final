using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Interfaces;

/// <summary>
/// Repositorio específico para gestión y consulta de postulaciones.
/// </summary>
public interface IPostulacionRepository : IRepository<Postulacion>
{
    Task<HashSet<int>> GetOfertasPostuladasIdsPorUsuarioAsync(int usuarioId);
    Task<int> CountTotalAsync();
    Task<bool> ExistePostulacionAsync(int ofertaId, int postulanteId);
    Task<IEnumerable<Postulacion>> GetByPostulanteUsuarioAsync(int usuarioId);
    Task<Postulacion?> GetByIdConEmpresaAsync(int postulacionId);
}
