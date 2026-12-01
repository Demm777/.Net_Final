using FinalSpring.Models.DTOs;

namespace FinalSpring.Services
{
    public interface IReporteService
    {
        Task<EquipoFichaReporteDTO?> ObtenerFichaTecnicaEquipo(int equipoId);
        Task<List<EquipoFichaReporteDTO>> ObtenerTodosLosEquiposConPartes();
        Task<List<EquipoItemDTO>> ListarTodosLosEquipos();
        Task<List<EquipoItemDTO>> ListarEquiposPorUbicacion(int ubicacionId);
        Task<List<EquipoItemDTO>> ListarEquiposPorEncargado(int encargadoId);
        Task<List<EquipoItemDTO>> ListarEquiposPorProveedor(int proveedorId);
        Task<List<EquipoItemDTO>> ListarEquiposPorTipo(string tipo);
    }
}
