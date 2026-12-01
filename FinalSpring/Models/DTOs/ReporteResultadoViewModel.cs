namespace FinalSpring.Models.DTOs
{
    public class ReporteResultadoViewModel
    {
        public string TipoReporte { get; set; } = "";
        public string TituloReporte { get; set; } = "";
        public int? IdUbicacion { get; set; }
        public int? IdEncargado { get; set; }
        public int? IdProveedor { get; set; }
        public string? TipoEquipo { get; set; }
        public int? IdEquipoFicha { get; set; }

        public List<EquiposListaReporteDTO>? ListaEquipos { get; set; }
        public EquipoFichaReporteDTO? FichaTecnica { get; set; }
    }
}
