using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace proyecto_programacion_web_1.Models;

/// <summary>
/// Rol de acceso dentro de TarijaEmplea (Administrador, Reclutador, Postulante).
/// </summary>
[Table("Roles")]
public class Rol
{
    public int Id { get; set; }

    [Required]
    [StringLength(40)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Descripcion { get; set; }

    public virtual ICollection<Usuario> Usuarios { get; set; } = new HashSet<Usuario>();
}
