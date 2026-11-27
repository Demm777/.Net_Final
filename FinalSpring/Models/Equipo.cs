namespace FinalSpring.Models
{
    public class Equipo
    {
        public int EquipoId { get; set; }
        public string Codigo { get; set; } = "";
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public string Tipo { get; set; } = "";
        public DateOnly FechaCompra { get; set; }
        // m:1 ubicacion
        public int UbicacionId { get; set; }
        public Ubicacion? Ubicacion { get; set; }
        // m:1 proveedor
        public int ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }
        //collection
        public ICollection<Parte> Partes { get; set; } = new List<Parte>();
        public ICollection<Licencia> Licencias { get; set; } = new List<Licencia>();
    }
}
