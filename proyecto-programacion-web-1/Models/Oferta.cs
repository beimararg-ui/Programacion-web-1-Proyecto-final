using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace proyecto_programacion_web_1.Models;

/// <summary>
/// Vacante laboral publicada por una empresa reclutadora.
/// </summary>
[Table("Ofertas")]
public class Oferta
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Empresa")]
    public int EmpresaId { get; set; }
    public virtual Empresa? Empresa { get; set; }

    [Required(ErrorMessage = "Seleccione una categoría profesional.")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }
    public virtual Categoria? Categoria { get; set; }

    [Required(ErrorMessage = "El título del puesto es obligatorio.")]
    [StringLength(140)]
    [Display(Name = "Título del Puesto")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción del puesto es obligatoria.")]
    [StringLength(1500)]
    [Display(Name = "Descripción del Puesto")]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    [Display(Name = "Modalidad")]
    public string Modalidad { get; set; } = "Presencial";

    [Required(ErrorMessage = "La ubicación es obligatoria.")]
    [StringLength(100)]
    [Display(Name = "Ubicación")]
    public string Ubicacion { get; set; } = "Tarija - Cercado";

    [Range(0, 100000, ErrorMessage = "Salario mínimo inválido.")]
    [Display(Name = "Salario Mínimo (Bs.)")]
    public decimal SalarioMin { get; set; }

    [Range(0, 100000, ErrorMessage = "Salario máximo inválido.")]
    [Display(Name = "Salario Máximo (Bs.)")]
    public decimal SalarioMax { get; set; }

    [Range(0, 30)]
    [Display(Name = "Experiencia Mínima (años)")]
    public int ExperienciaMinimaAnios { get; set; }

    [Display(Name = "Fecha de Publicación")]
    public DateOnly FechaPublicacion { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "La fecha de expiración es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Cierre / Expiración")]
    public DateOnly FechaExpiracion { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(30));

    [Display(Name = "Oferta Activa")]
    public bool Activa { get; set; } = true;

    public virtual ICollection<Habilidad> HabilidadesRequeridas { get; set; } = new HashSet<Habilidad>();
    public virtual ICollection<Postulacion> Postulaciones { get; set; } = new HashSet<Postulacion>();

    [NotMapped]
    public bool EstaVigente => Activa && FechaExpiracion >= DateOnly.FromDateTime(DateTime.Today);
}
