using System.ComponentModel.DataAnnotations;

namespace proyecto_programacion_web_1.ViewModels;

/// <summary>
/// Formulario de creación/edición de oferta laboral con habilidades requeridas.
/// </summary>
public class OfertaFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Empresa")]
    public int EmpresaId { get; set; }

    [Required(ErrorMessage = "Seleccione una categoría.")]
    [Display(Name = "Categoría Profesional")]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El título del puesto es obligatorio.")]
    [StringLength(140)]
    [Display(Name = "Título del Puesto")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(1500)]
    [Display(Name = "Descripción y Responsabilidades")]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Modalidad")]
    public string Modalidad { get; set; } = "Presencial";

    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    [StringLength(100)]
    [Display(Name = "Ubicación")]
    public string Ubicacion { get; set; } = "Tarija - Cercado";

    [Range(0, 100000)]
    [Display(Name = "Salario Mínimo (Bs.)")]
    public decimal SalarioMin { get; set; }

    [Range(0, 100000)]
    [Display(Name = "Salario Máximo (Bs.)")]
    public decimal SalarioMax { get; set; }

    [Range(0, 30)]
    [Display(Name = "Experiencia Mínima (años)")]
    public int ExperienciaMinimaAnios { get; set; }

    [Required(ErrorMessage = "La fecha de cierre es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Cierre / Expiración")]
    public DateOnly FechaExpiracion { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

    [Display(Name = "Habilidades Requeridas (separadas por coma)")]
    [StringLength(400)]
    public string? HabilidadesTexto { get; set; }

    [Display(Name = "Oferta Activa")]
    public bool Activa { get; set; } = true;
}
