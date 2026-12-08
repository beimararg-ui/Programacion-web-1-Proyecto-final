using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace proyecto_programacion_web_1.Models;

/// <summary>
/// Postulación de un candidato a una oferta laboral con seguimiento de etapa y porcentaje de afinidad.
/// </summary>
[Table("Postulaciones")]
public class Postulacion
{
    public int Id { get; set; }

    [Required]
    public int OfertaId { get; set; }
    public virtual Oferta? Oferta { get; set; }

    [Required]
    public int PostulanteId { get; set; }
    public virtual Postulante? Postulante { get; set; }

    [Display(Name = "Fecha de Postulación")]
    public DateTime FechaPostulacion { get; set; } = DateTime.UtcNow;

    [Required]
    [StringLength(30)]
    [Display(Name = "Estado")]
    public string Estado { get; set; } = "Recibido";

    [Range(0, 100)]
    [Display(Name = "Afinidad (%)")]
    public int PorcentajeAfinidad { get; set; }

    [StringLength(300)]
    [Display(Name = "Observación del Reclutador")]
    public string? NotaReclutador { get; set; }
}
