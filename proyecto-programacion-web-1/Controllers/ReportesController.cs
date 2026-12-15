using System.Security.Claims;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Generación de reportes dinámicos en formato PDF y Excel desacoplada mediante IOfertaRepository.
/// </summary>
[Authorize(Roles = "Administrador,Reclutador")]
public class ReportesController : Controller
{
    private readonly IOfertaRepository _ofertaRepository;

    public ReportesController(IOfertaRepository ofertaRepository)
    {
        _ofertaRepository = ofertaRepository;
    }

    [HttpGet]
    public async Task<IActionResult> EstadisticasLinq(int diasAlerta = 25, decimal salarioTope = 5000m)
    {
        int? usuarioReclutadorId = User.IsInRole("Reclutador")
            ? int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
            : null;

        var vm = new EstadisticasLinqViewModel
        {
            DiasAlerta = Math.Clamp(diasAlerta, 1, 365),
            SalarioTope = Math.Max(0, salarioTope),
            OfertasProximasACerrar = await _ofertaRepository.GetOfertasProximasACerrarAsync(diasAlerta, usuarioReclutadorId),
            CatalogoProyectado = await _ofertaRepository.GetOfertasProyectadasAsync(salarioTope, usuarioReclutadorId),
            ResumenPorCategoria = await _ofertaRepository.GetResumenPorCategoriaAsync(usuarioReclutadorId)
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> PostulantesPdf(int ofertaId)
    {
        var oferta = await _ofertaRepository.GetConPostulantesAsync(ofertaId);
        if (oferta is null) return NotFound();

        if (User.IsInRole("Reclutador"))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (oferta.Empresa?.UsuarioId != userId) return Forbid();
        }

        var postulaciones = oferta.Postulaciones
            .OrderByDescending(p => p.PorcentajeAfinidad)
            .ThenBy(p => p.FechaPostulacion)
            .ToList();

        var pdfBytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text("TarijaEmplea — Reporte de Postulantes por Vacante")
                        .FontSize(15).Bold().FontColor(Colors.Blue.Darken2);
                    col.Item().Text($"Vacante: {oferta.Titulo} | Empresa: {oferta.Empresa?.RazonSocial}")
                        .FontSize(11).SemiBold();
                    col.Item().Text($"Categoría: {oferta.Categoria?.Nombre} · Modalidad: {oferta.Modalidad} · Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(9).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(12).Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(3);
                        cols.RelativeColumn(3);
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(1.2f);
                        cols.RelativeColumn(1.8f);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Postulante").Bold();
                        header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Correo / Teléfono").Bold();
                        header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Perfil").Bold();
                        header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Afinidad").Bold();
                        header.Cell().Background(Colors.Blue.Lighten4).Padding(5).Text("Estado").Bold();
                    });

                    if (postulaciones.Count == 0)
                    {
                        table.Cell().ColumnSpan(5).Padding(10).AlignCenter().Text("No existen postulantes registrados para esta vacante.");
                    }
                    else
                    {
                        foreach (var p in postulaciones)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                .Text(p.Postulante?.Usuario?.NombreCompleto ?? "-");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                .Text($"{p.Postulante?.Usuario?.Email}\n{p.Postulante?.Telefono ?? "-"}");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                .Text($"{p.Postulante?.TituloProfesional} ({p.Postulante?.AniosExperiencia ?? 0} años)");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                .Text($"{p.PorcentajeAfinidad}%").Bold();
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                                .Text(p.Estado);
                        }
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("TarijaEmplea · Página ");
                    x.CurrentPageNumber();
                    x.Span(" de ");
                    x.TotalPages();
                });
            });
        }).GeneratePdf();

        return File(pdfBytes, "application/pdf", $"Postulantes_Oferta_{ofertaId}.pdf");
    }

    [HttpGet]
    public async Task<IActionResult> MetricasExcel()
    {
        int? usuarioReclutadorId = User.IsInRole("Reclutador")
            ? int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
            : null;

        var ofertas = (await _ofertaRepository.GetParaReportesAsync(usuarioReclutadorId)).ToList();

        using var workbook = new XLWorkbook();

        var hojaOfertas = workbook.Worksheets.Add("Resumen Ofertas");
        string[] colsOfertas = ["ID", "Título", "Empresa", "Categoría", "Modalidad", "Publicación", "Cierre", "Postulantes", "Afinidad Prom. (%)", "Estado"];
        for (int i = 0; i < colsOfertas.Length; i++)
        {
            var cell = hojaOfertas.Cell(1, i + 1);
            cell.Value = colsOfertas[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
        }

        int fila = 2;
        foreach (var o in ofertas)
        {
            var prom = o.Postulaciones.Count > 0 ? Math.Round(o.Postulaciones.Average(p => p.PorcentajeAfinidad), 1) : 0;
            hojaOfertas.Cell(fila, 1).Value = o.Id;
            hojaOfertas.Cell(fila, 2).Value = o.Titulo;
            hojaOfertas.Cell(fila, 3).Value = o.Empresa?.RazonSocial ?? "-";
            hojaOfertas.Cell(fila, 4).Value = o.Categoria?.Nombre ?? "-";
            hojaOfertas.Cell(fila, 5).Value = o.Modalidad;
            hojaOfertas.Cell(fila, 6).Value = o.FechaPublicacion.ToString("yyyy-MM-dd");
            hojaOfertas.Cell(fila, 7).Value = o.FechaExpiracion.ToString("yyyy-MM-dd");
            hojaOfertas.Cell(fila, 8).Value = o.Postulaciones.Count;
            hojaOfertas.Cell(fila, 9).Value = prom;
            hojaOfertas.Cell(fila, 10).Value = o.EstaVigente ? "Vigente" : "Cerrada";
            fila++;
        }
        hojaOfertas.Columns().AdjustToContents();

        var hojaPost = workbook.Worksheets.Add("Detalle Postulaciones");
        string[] colsPost = ["Oferta", "Empresa", "Postulante", "Correo", "Fecha", "Afinidad (%)", "Estado"];
        for (int i = 0; i < colsPost.Length; i++)
        {
            var cell = hojaPost.Cell(1, i + 1);
            cell.Value = colsPost[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
        }

        fila = 2;
        foreach (var o in ofertas)
        {
            foreach (var p in o.Postulaciones.OrderByDescending(x => x.PorcentajeAfinidad))
            {
                hojaPost.Cell(fila, 1).Value = o.Titulo;
                hojaPost.Cell(fila, 2).Value = o.Empresa?.RazonSocial ?? "-";
                hojaPost.Cell(fila, 3).Value = p.Postulante?.Usuario?.NombreCompleto ?? "-";
                hojaPost.Cell(fila, 4).Value = p.Postulante?.Usuario?.Email ?? "-";
                hojaPost.Cell(fila, 5).Value = p.FechaPostulacion.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
                hojaPost.Cell(fila, 6).Value = p.PorcentajeAfinidad;
                hojaPost.Cell(fila, 7).Value = p.Estado;
                fila++;
            }
        }
        hojaPost.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        return File(ms.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"TarijaEmplea_Metricas_{DateTime.Now:yyyyMMdd}.xlsx");
    }
}
