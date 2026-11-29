namespace FinalSpring.Models
{
    public class Encargado
    {
        public int EncargadoId { get; set; }
        public string Documento { get; set; } = "";
        public string Nombres { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public string NombreCompleto => $"{Nombres} {Apellidos}";
        public string Celular { get; set; } = "";
        public string Correo { get; set; } = "";

        //icollection
        public ICollection<Ubicacion> Ubicaciones { get; set; } = new List<Ubicacion>();
    }
}
