using System.ComponentModel.DataAnnotations;

namespace proyecto_programacion_web_1.ViewModels;

public class OfertaFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Empresa")]
    public int EmpresaId { get; set; }

    [Required(ErrorMessage = "Seleccione una categoría.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría válida.")]
    [Display(Name = "Categoría Profesional")]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El título del puesto es obligatorio.")]
    [StringLength(140, MinimumLength = 3, ErrorMessage = "El título debe tener entre 3 y 140 caracteres.")]
    [Display(Name = "Título del Puesto")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(1500, MinimumLength = 10, ErrorMessage = "La descripción debe tener al menos 10 caracteres.")]
    [Display(Name = "Descripción y Responsabilidades")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione una modalidad.")]
    [Display(Name = "Modalidad")]
    public string Modalidad { get; set; } = "Presencial";

    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "La ubicación debe tener entre 3 y 100 caracteres.")]
    [Display(Name = "Ubicación")]
    public string Ubicacion { get; set; } = "Tarija - Cercado";

    [Required(ErrorMessage = "El salario mínimo es obligatorio.")]
    [Range(0.01, 100000, ErrorMessage = "El salario mínimo debe ser un valor positivo (Bs.).")]
    [Display(Name = "Salario Mínimo (Bs.)")]
    public decimal SalarioMin { get; set; }

    [Required(ErrorMessage = "El salario máximo es obligatorio.")]
    [Range(0.01, 100000, ErrorMessage = "El salario máximo debe ser un valor positivo (Bs.).")]
    [Display(Name = "Salario Máximo (Bs.)")]
    public decimal SalarioMax { get; set; }

    [Range(0, 30, ErrorMessage = "La experiencia mínima debe estar entre 0 y 30 años.")]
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
