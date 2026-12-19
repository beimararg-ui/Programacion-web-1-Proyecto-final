using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Interfaces;

/// <summary>
/// Repositorio específico para operaciones de consulta sobre usuarios de ASP.NET Core Identity.
/// </summary>
public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<IEnumerable<Usuario>> GetAllOrdenadosAsync();
    Task<Usuario?> GetByEmailAsync(string emailNormalizado);
    Task<bool> ExisteEmailAsync(string emailNormalizado);
}
