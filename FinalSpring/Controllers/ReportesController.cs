using FinalSpring.Data;
using FinalSpring.Models.DTOs;
using FinalSpring.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace FinalSpring.Controllers
{
    public class ReportesController:Controller
    {
        private readonly IReporteService _reporteService;
        private readonly FinalSpringContext _context;

        public ReportesController(IReporteService reporteService, FinalSpringContext context)
        {
            _reporteService = reporteService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.EquiposList = await _context.Equipos
                .Select(e => new
                {
                    e.EquipoId,
                    Descripcion = $"{e.Codigo} - {e.Marca} {e.Modelo}"
                })
                .ToListAsync();

            ViewBag.UbicacionesList = await _context.Ubicaciones.ToListAsync();
            ViewBag.EncargadosList = await _context.Encargados.ToListAsync();
            ViewBag.ProveedoresList = await _context.Proveedores.ToListAsync();
            ViewBag.TiposList = await _context.Equipos
                .Select(e => e.Tipo)
                .Where(t => t != "")
                .Distinct()
                .ToListAsync();

            return View();
        }

        public async Task<IActionResult> FichaEquipo(int id)
        {
            var reporteDTO = await _reporteService.ObtenerFichaTecnicaEquipo(id);
            if (reporteDTO == null)
            {
                TempData["Error"] = "No se encontró el Equipo especificado";
                return RedirectToAction(nameof(Index));
            }
            return View(reporteDTO);
        }

        public async Task<IActionResult> ExportarExcelFichaEquipo(int id)
        {
            var reporteDto = await _reporteService.ObtenerFichaTecnicaEquipo(id);
            if (reporteDto == null)
            {
                TempData["Error"] = "No se encontró el Equipo especificado";
                return RedirectToAction(nameof(Index));
            }

            var builder = new StringBuilder();
            builder.AppendLine($"EQUIPO:;\"{reporteDto.CodigoEquipo}\"");
            builder.AppendLine($"MARCA / MODELO:;\"{reporteDto.MarcaEquipo} {reporteDto.ModeloEquipo}\"");
            builder.AppendLine($"TIPO:;\"{reporteDto.TipoEquipo}\"");
            builder.AppendLine($"UBICACION:;\"{reporteDto.UbicacionNombre}\"");
            builder.AppendLine($"CUENTADANTE:;\"{reporteDto.CuentadanteNombre}\"");
            builder.AppendLine($"PROVEEDOR:;\"{reporteDto.ProveedorNombre}\"");

            builder.AppendLine("ID Parte;Codigo Parte;Nombre Parte;Marca;Garantia;Proveedor");

            foreach (var parte in reporteDto.PartesRegistradas)
            {
                builder.AppendLine($"{parte.ParteId};\"{parte.CodigoParte}\";\"{parte.NombreParte}\";\"{parte.MarcaParte}\";\"{parte.Garantia}\";\"{parte.ProveedorParte}\"");
            }

            var preamble = Encoding.UTF8.GetPreamble();
            var bodyBytes = Encoding.UTF8.GetBytes(builder.ToString());
            var fileBytes = preamble.Concat(bodyBytes).ToArray();

            string filename = $"Ficha_Equipo_{id}_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            return File(fileBytes, "text/csv", filename);
        }

        public async Task<IActionResult> ListadoEquipos(string tipoReporte, int? idFiltro, string? textoFiltro)
        {
            var vm = new EquiposListaReporteDTO
            {
                TipoReporte = tipoReporte,
                FiltroId = idFiltro,
                FiltroTexto = textoFiltro
            };

            switch (tipoReporte)
            {
                case "todos_equipos":
                    vm.Equipos = await _reporteService.ListarTodosLosEquipos();
                    vm.TituloReporte = $"Listado General de Equipos (Total: {vm.Equipos.Count})";
                    break;

                case "equipos_por_ubicacion":
                    if (idFiltro == null) { TempData["Error"] = "Debe seleccionar una Ubicación."; return RedirectToAction(nameof(Index)); }
                    vm.Equipos = await _reporteService.ListarEquiposPorUbicacion(idFiltro.Value);
                    vm.TituloReporte = $"Equipos por Ubicación ({vm.Equipos.Count})";
                    break;

                case "equipos_por_encargado":
                    if (idFiltro == null) { TempData["Error"] = "Debe seleccionar un Encargado."; return RedirectToAction(nameof(Index)); }
                    vm.Equipos = await _reporteService.ListarEquiposPorEncargado(idFiltro.Value);
                    vm.TituloReporte = $"Equipos por Encargado ({vm.Equipos.Count})";
                    break;

                case "equipos_por_proveedor":
                    if (idFiltro == null) { TempData["Error"] = "Debe seleccionar un Proveedor."; return RedirectToAction(nameof(Index)); }
                    vm.Equipos = await _reporteService.ListarEquiposPorProveedor(idFiltro.Value);
                    vm.TituloReporte = $"Equipos por Proveedor ({vm.Equipos.Count})";
                    break;

                case "equipos_por_tipo":
                    if (string.IsNullOrWhiteSpace(textoFiltro)) { TempData["Error"] = "Debe seleccionar un Tipo de Equipo."; return RedirectToAction(nameof(Index)); }
                    vm.Equipos = await _reporteService.ListarEquiposPorTipo(textoFiltro.Trim());
                    vm.TituloReporte = $"Equipos por Tipo: {textoFiltro.Trim()} ({vm.Equipos.Count})";
                    break;

                default:
                    TempData["Error"] = "Seleccione un reporte válido.";
                    return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }

        public async Task<IActionResult> ExportarExcelListadoEquipos(string tipoReporte, int? idFiltro, string? textoFiltro)
        {
            List<EquipoItemDTO> lista;
            string titulo;

            switch (tipoReporte)
            {
                case "equipos_por_ubicacion" when idFiltro != null:
                    lista = await _reporteService.ListarEquiposPorUbicacion(idFiltro.Value);
                    titulo = "EQUIPOS POR UBICACION";
                    break;
                case "equipos_por_encargado" when idFiltro != null:
                    lista = await _reporteService.ListarEquiposPorEncargado(idFiltro.Value);
                    titulo = "EQUIPOS POR ENCARGADO";
                    break;
                case "equipos_por_proveedor" when idFiltro != null:
                    lista = await _reporteService.ListarEquiposPorProveedor(idFiltro.Value);
                    titulo = "EQUIPOS POR PROVEEDOR";
                    break;
                case "equipos_por_tipo" when !string.IsNullOrWhiteSpace(textoFiltro):
                    lista = await _reporteService.ListarEquiposPorTipo(textoFiltro.Trim());
                    titulo = $"EQUIPOS POR TIPO: {textoFiltro.Trim()}";
                    break;
                default:
                    lista = await _reporteService.ListarTodosLosEquipos();
                    titulo = "LISTADO GENERAL DE EQUIPOS";
                    break;
            }

            var builder = new StringBuilder();
            builder.AppendLine($"REPORTE:;\"{titulo}\"");
            builder.AppendLine($"TOTAL:;{lista.Count}");
            builder.AppendLine("ID Equipo;Codigo;Marca;Modelo;Tipo;Ubicacion;Cuentadante;Proveedor");

            foreach (var e in lista)
            {
                builder.AppendLine($"{e.EquipoId};\"{e.Codigo}\";\"{e.Marca}\";\"{e.Modelo}\";\"{e.Tipo}\";\"{e.Ubicacion}\";\"{e.Cuentadante}\";\"{e.Proveedor}\"");
            }

            var preamble = Encoding.UTF8.GetPreamble();
            var bodyBytes = Encoding.UTF8.GetBytes(builder.ToString());
            var fileBytes = preamble.Concat(bodyBytes).ToArray();

            string filename = $"Reporte_{tipoReporte}_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            return File(fileBytes, "text/csv", filename);
        }
    }
}
