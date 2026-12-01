using FinalSpring.Data;
using FinalSpring.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FinalSpring.Services
{
    public class ReporteService : IReporteService
    {
        private readonly FinalSpringContext _context;

        public ReporteService(FinalSpringContext context)
        {
            _context = context;
        }

        public async Task<EquipoFichaReporteDTO?> ObtenerFichaTecnicaEquipo(int equipoId)
        {
            return await _context.Equipos
                .Where(e => e.EquipoId == equipoId)
                .Include(e => e.Ubicacion)
                    .ThenInclude(u => u!.Encargado)
                .Include(e => e.Proveedor)
                .Include(e => e.Partes)
                    .ThenInclude(p => p.Proveedor)
                .Select(e => new EquipoFichaReporteDTO
                {
                    EquipoId = e.EquipoId,
                    CodigoEquipo = e.Codigo,
                    MarcaEquipo = e.Marca,
                    ModeloEquipo = e.Modelo,
                    TipoEquipo = e.Tipo,
                    FechaCompra = e.FechaCompra,
                    UbicacionNombre = e.Ubicacion != null ? e.Ubicacion.Nombre : "Sin asignar",
                    CuentadanteNombre = (e.Ubicacion != null && e.Ubicacion.Encargado != null)
                        ? $"{e.Ubicacion.Encargado.Nombres} {e.Ubicacion.Encargado.Apellidos}"
                        : "Sin asignar",
                    ProveedorNombre = e.Proveedor != null ? e.Proveedor.RazonSocial : "Sin asignar",
                    PartesRegistradas = e.Partes.Select(p => new ParteDetalleDTO
                    {
                        ParteId = p.ParteId,
                        CodigoParte = p.Codigo,
                        NombreParte = p.Nombre,
                        MarcaParte = p.Marca,
                        Garantia = p.Garantia,
                        ProveedorParte = p.Proveedor != null ? p.Proveedor.RazonSocial : "Sin asignar"
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<EquipoFichaReporteDTO>> ObtenerTodosLosEquiposConPartes()
        {
            return await _context.Equipos
                .Include(e => e.Ubicacion)
                    .ThenInclude(u => u!.Encargado)
                .Include(e => e.Proveedor)
                .Include(e => e.Partes)
                    .ThenInclude(p => p.Proveedor)
                .Select(e => new EquipoFichaReporteDTO
                {
                    EquipoId = e.EquipoId,
                    CodigoEquipo = e.Codigo,
                    MarcaEquipo = e.Marca,
                    ModeloEquipo = e.Modelo,
                    TipoEquipo = e.Tipo,
                    FechaCompra = e.FechaCompra,
                    UbicacionNombre = e.Ubicacion != null ? e.Ubicacion.Nombre : "Sin asignar",
                    CuentadanteNombre = (e.Ubicacion != null && e.Ubicacion.Encargado != null)
                        ? $"{e.Ubicacion.Encargado.Nombres} {e.Ubicacion.Encargado.Apellidos}"
                        : "Sin asignar",
                    ProveedorNombre = e.Proveedor != null ? e.Proveedor.RazonSocial : "Sin asignar",
                    PartesRegistradas = e.Partes.Select(p => new ParteDetalleDTO
                    {
                        ParteId = p.ParteId,
                        CodigoParte = p.Codigo,
                        NombreParte = p.Nombre,
                        MarcaParte = p.Marca,
                        Garantia = p.Garantia,
                        ProveedorParte = p.Proveedor != null ? p.Proveedor.RazonSocial : "Sin asignar"
                    }).ToList()
                })
                .ToListAsync();
        }

        private IQueryable<EquipoItemDTO> ProyectarEquipos()
        {
            return _context.Equipos
                .Include(e => e.Ubicacion)
                    .ThenInclude(u => u!.Encargado)
                .Include(e => e.Proveedor)
                .Select(e => new EquipoItemDTO
                {
                    EquipoId = e.EquipoId,
                    Codigo = e.Codigo,
                    Marca = e.Marca,
                    Modelo = e.Modelo,
                    Tipo = e.Tipo,
                    Ubicacion = e.Ubicacion != null ? e.Ubicacion.Nombre : "Sin asignar",
                    Cuentadante = (e.Ubicacion != null && e.Ubicacion.Encargado != null)
                        ? $"{e.Ubicacion.Encargado.Nombres} {e.Ubicacion.Encargado.Apellidos}"
                        : "Sin asignar",
                    Proveedor = e.Proveedor != null ? e.Proveedor.RazonSocial : "Sin asignar"
                });
        }

        public async Task<List<EquipoItemDTO>> ListarTodosLosEquipos()
            => await ProyectarEquipos().ToListAsync();

        public async Task<List<EquipoItemDTO>> ListarEquiposPorUbicacion(int ubicacionId)
            => await ProyectarEquipos()
                .Where(e => _context.Equipos.Any(x => x.EquipoId == e.EquipoId && x.UbicacionId == ubicacionId))
                .ToListAsync();

        public async Task<List<EquipoItemDTO>> ListarEquiposPorEncargado(int encargadoId)
            => await ProyectarEquipos()
                .Where(e => _context.Equipos.Any(x => x.EquipoId == e.EquipoId && x.Ubicacion != null && x.Ubicacion.EncargadoId == encargadoId))
                .ToListAsync();

        public async Task<List<EquipoItemDTO>> ListarEquiposPorProveedor(int proveedorId)
            => await ProyectarEquipos()
                .Where(e => _context.Equipos.Any(x => x.EquipoId == e.EquipoId && x.ProveedorId == proveedorId))
                .ToListAsync();

        public async Task<List<EquipoItemDTO>> ListarEquiposPorTipo(string tipo)
            => await ProyectarEquipos()
                .Where(e => e.Tipo.ToLower() == tipo.ToLower())
                .ToListAsync();
    }
}
