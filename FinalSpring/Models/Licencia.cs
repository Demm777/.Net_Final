namespace FinalSpring.Models
{
    public class Licencia
    {
        public int LicenciaId { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Llave { get; set; } = "";
        public DateOnly FechaCompra { get; set; }
        public DateOnly FechaVencimiento { get; set; }

        public int EquipoId { get; set; }
        public Equipo? Equipo { get; set; }
        public int ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }
    }
}
