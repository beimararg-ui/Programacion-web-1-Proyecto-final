using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace proyecto_programacion_web_1.Models;

/// <summary>
/// Habilidad técnica o blanda asociada a un postulante o requerida por una oferta laboral.
/// </summaryssssss
[Table("Habilidades")]
public class Habilidad
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la habilidad es obligatorio.")]
    [StringLength(60)]
    [Display(Name = "Habilidad")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "Nivel")]
    public string Nivel { get; set; } = "Intermedio";

    public int? PostulanteId { get; set; }
    public virtual Postulante? Postulante { get; set; }

    public int? OfertaId { get; set; }
    public virtual Oferta? Oferta { get; set; }
}
