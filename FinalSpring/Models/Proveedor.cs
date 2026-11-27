namespace FinalSpring.Models
{
    public class Proveedor
    {
        public int ProveedorId { get; set; }
        public string Nit { get; set; } = "";
        public string RazonSocial { get; set; } = "";
        public string Direccion { get; set; } = "";
        public string Telefono { get; set; } = "";

        //relaciones
        //1:m licencia
        public ICollection<Licencia> Licencias { get; set; } =new List<Licencia>();
        //1:m parte
        public ICollection<Parte> Partes { get; set; } = new List<Parte>();
        //1:m equipo
        public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
    }
}
