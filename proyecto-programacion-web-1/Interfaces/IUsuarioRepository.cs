using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Interfaces;

/// <summary>
/// Repositorio específico para usuarios y roles del sistema.
/// </summary>
public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<IEnumerable<Usuario>> GetAllConRolAsync();
    Task<Usuario?> GetByEmailConRolAsync(string emailNormalizado);
    Task<bool> ExisteEmailAsync(string emailNormalizado);
    Task<Rol?> GetRolPorNombreAsync(string nombreRol);
}
