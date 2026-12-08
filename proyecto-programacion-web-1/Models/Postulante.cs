using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace proyecto_programacion_web_1.Models;

/// <summary>
/// Perfil profesional de un postulante, incluyendo su hoja de vida en PDF y habilidades.
/// </summary>
[Table("Postulantes")]
public class Postulante
{
    public int Id { get; set; }

    [Required]
    public int UsuarioId { get; set; }
    public virtual Usuario? Usuario { get; set; }

    [StringLength(30)]
    [Display(Name = "Cédula de Identidad")]
    public string? Ci { get; set; }

    [StringLength(30)]
    [Display(Name = "Teléfono / Celular")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "El título o perfil profesional es obligatorio.")]
    [StringLength(120)]
    [Display(Name = "Título / Perfil Profesional")]
    public string TituloProfesional { get; set; } = string.Empty;

    [StringLength(600)]
    [Display(Name = "Resumen Profesional")]
    public string? ResumenProfesional { get; set; }

    [Range(0, 50, ErrorMessage = "Ingrese años de experiencia válidos (0 a 50).")]
    [Display(Name = "Años de Experiencia")]
    public int AniosExperiencia { get; set; }

    [StringLength(300)]
    [Display(Name = "Hoja de Vida (PDF)")]
    public string? CvRuta { get; set; }

    public bool Activo { get; set; } = true;

    public virtual ICollection<Habilidad> Habilidades { get; set; } = new HashSet<Habilidad>();
    public virtual ICollection<Postulacion> Postulaciones { get; set; } = new HashSet<Postulacion>();
}
