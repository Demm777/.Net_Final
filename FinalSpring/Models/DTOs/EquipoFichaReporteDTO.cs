namespace FinalSpring.Models.DTOs
{
    public class EquipoFichaReporteDTO
    {
        public int EquipoId { get; set; }
        public string CodigoEquipo { get; set; } = "";
        public string MarcaEquipo { get; set; } = "";
        public string ModeloEquipo { get; set; } = "";
        public string TipoEquipo { get; set; } = "";
        public DateOnly FechaCompra { get; set; }
        public string UbicacionNombre { get; set; } = "Sin asignar";
        public string CuentadanteNombre { get; set; } = "Sin asignar";
        public string ProveedorNombre { get; set; } = "Sin asignar";
        public List<ParteDetalleDTO> PartesRegistradas { get; set; } = new();
    }
}
