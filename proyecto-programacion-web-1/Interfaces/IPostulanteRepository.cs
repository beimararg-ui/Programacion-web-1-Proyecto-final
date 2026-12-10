using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Interfaces;

/// <summary>
/// Repositorio específico para perfiles de postulantes y sus habilidades.
/// </summary>
public interface IPostulanteRepository : IRepository<Postulante>
{
    Task<Postulante?> GetByUsuarioIdConDetallesAsync(int usuarioId);
    Task AgregarHabilidadAsync(int postulanteId, string nombre, string nivel);
    Task<bool> EliminarHabilidadAsync(int postulanteId, int habilidadId);
}
