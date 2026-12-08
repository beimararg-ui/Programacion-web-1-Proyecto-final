using System.Globalization;
using System.Text;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Services;

/// <summary>
/// Servicio de cálculo de porcentaje de afinidad/compatibilidad entre ofertas y postulantes.
/// </summary>
public static class AfinidadService
{
    private static readonly Dictionary<string, int> PesosNivel = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Básico"] = 1,
        ["Intermedio"] = 2,
        ["Avanzado"] = 3
    };

    /// <summary>
    /// Calcula un puntaje entre 0 y 100 combinando coincidencia de habilidades/niveles (75%) y experiencia (25%).
    /// </summary>
    public static int CalcularAfinidad(Oferta oferta, Postulante postulante)
    {
        var reqs = oferta.HabilidadesRequeridas?.ToList() ?? new List<Habilidad>();
        var skills = postulante.Habilidades?.ToList() ?? new List<Habilidad>();

        double puntajeHabilidades;
        if (reqs.Count == 0)
        {
            puntajeHabilidades = skills.Count > 0 ? 1.0 : 0.7;
        }
        else
        {
            var mapaCandidato = skills
                .GroupBy(s => Normalizar(s.Nombre))
                .ToDictionary(g => g.Key, g => g.Max(x => ObtenerPesoNivel(x.Nivel)));

            double sumaLograda = 0;
            foreach (var req in reqs)
            {
                var clave = Normalizar(req.Nombre);
                if (mapaCandidato.TryGetValue(clave, out var nivelCandidato))
                {
                    var nivelRequerido = ObtenerPesoNivel(req.Nivel);
                    // Cumplir o superar el nivel otorga 1.0; un nivel menor otorga proporción parcial.
                    sumaLograda += Math.Min(1.0, (double)nivelCandidato / nivelRequerido);
                }
                else
                {
                    // Coincidencia parcial por subcadena (ej. "SQL" vs "PostgreSQL").
                    var parcial = mapaCandidato.Keys.Any(k => k.Contains(clave) || clave.Contains(k));
                    if (parcial)
                    {
                        sumaLograda += 0.6;
                    }
                }
            }

            puntajeHabilidades = sumaLograda / reqs.Count;
        }

        double puntajeExperiencia;
        if (oferta.ExperienciaMinimaAnios <= 0)
        {
            puntajeExperiencia = 1.0;
        }
        else
        {
            puntajeExperiencia = Math.Min(1.0, (double)postulante.AniosExperiencia / oferta.ExperienciaMinimaAnios);
        }

        var total = (puntajeHabilidades * 0.75) + (puntajeExperiencia * 0.25);
        return (int)Math.Round(Math.Clamp(total * 100.0, 0, 100));
    }

    private static int ObtenerPesoNivel(string? nivel) =>
        nivel is not null && PesosNivel.TryGetValue(nivel.Trim(), out var peso) ? peso : 2;

    private static string Normalizar(string texto)
    {
        var sinAcentos = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(sinAcentos.Length);
        foreach (var ch in sinAcentos)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
