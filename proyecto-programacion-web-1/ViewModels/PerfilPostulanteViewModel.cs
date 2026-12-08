using System.ComponentModel.DataAnnotations;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.ViewModels;

/// <summary>
/// Edición del perfil profesional del postulante, carga de CV en PDF y habilidades.
/// </summary>
public class PerfilPostulanteViewModel
{
    public int Id { get; set; }

    [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Cédula de Identidad")]
    public string? Ci { get; set; }

    [StringLength(30)]
    [Display(Name = "Teléfono / Celular")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "El título profesional es obligatorio.")]
    [StringLength(120)]
    [Display(Name = "Título / Perfil Profesional")]
    public string TituloProfesional { get; set; } = string.Empty;

    [StringLength(600)]
    [Display(Name = "Resumen Profesional")]
    public string? ResumenProfesional { get; set; }

    [Range(0, 50)]
    [Display(Name = "Años de Experiencia")]
    public int AniosExperiencia { get; set; }

    [Display(Name = "Subir Hoja de Vida (PDF, máx. 5 MB)")]
    public IFormFile? ArchivoCv { get; set; }

    public string? CvRutaActual { get; set; }

    public List<Habilidad> Habilidades { get; set; } = new();
}
