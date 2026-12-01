namespace FinalSpring.Models.DTOs
{
    public class ParteDetalleDTO
    {
        public int ParteId { get; set; }
        public string CodigoParte { get; set; } = "";
        public string NombreParte { get; set; } = "";
        public string MarcaParte { get; set; } = "";
        public string Garantia { get; set; } = "";
        public string ProveedorParte { get; set; } = "Sin asignar";
    }
}
