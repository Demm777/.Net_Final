namespace FinalSpring.Models.DTOs
{
        public class EquipoItemDTO
        {
            public int EquipoId { get; set; }
            public string Codigo { get; set; } = "";
            public string Marca { get; set; } = "";
            public string Modelo { get; set; } = "";
            public string Tipo { get; set; } = "";
            public string Ubicacion { get; set; } = "Sin asignar";
            public string Cuentadante { get; set; } = "Sin asignar";
            public string Proveedor { get; set; } = "Sin asignar";
        }

        public class EquiposListaReporteDTO
        {
            public string TipoReporte { get; set; } = "";
            public string TituloReporte { get; set; } = "";
            public int? FiltroId { get; set; }
            public string? FiltroTexto { get; set; }
            public List<EquipoItemDTO> Equipos { get; set; } = new();
        }
}
