namespace FinalSpring.Models
{
    public class Ubicacion
    {
        public int UbicacionId { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        //relacion m:1 encargado
        public int EncargadoId { get; set; }
        public Encargado? Encargado { get; set; }

        //collection equipo
        public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
    }
}
