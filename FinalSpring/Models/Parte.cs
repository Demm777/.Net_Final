namespace FinalSpring.Models
{
    public class Parte
    {
        public int ParteId { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Marca { get; set; } = "";
        public DateOnly FechaCompra { get; set; }
        public string Garantia { get; set; } = "";
        //m:1 equipo
        public int EquipoId { get; set; }
        public Equipo? Equipo { get; set; }
        //m:1 proveedor
        public int ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }

    }
}
