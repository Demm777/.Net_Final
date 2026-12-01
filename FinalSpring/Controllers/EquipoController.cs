using FinalSpring.Data;
using FinalSpring.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FinalSpring.Controllers
{
    public class EquipoController : Controller
    {
        private readonly FinalSpringContext _context;

        public EquipoController(FinalSpringContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Equipo> equipos = await _context.Equipos
                .Include(equi=>equi.Ubicacion)
                .Include(equi=>equi.Proveedor)
                .ToListAsync();
            return View(equipos);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.UbicacionId = new SelectList(await _context.Ubicaciones.ToListAsync(), "UbicacionId", "Nombre");
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial");
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Equipo equipo)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.UbicacionId = new SelectList(await _context.Ubicaciones.ToListAsync(), "UbicacionId", "Nombre", equipo.UbicacionId);
                ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", equipo.ProveedorId);
                return View(equipo);
            }
            try
            {
                _context.Equipos.Add(equipo);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Equipo creado con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Ubicaciones_Codigo"))
                    {
                        ModelState.AddModelError(nameof(equipo.Codigo), "Ya existe un Equipo con este Codigo");
                    }
                    else if (sqlEx.Message.Contains("IX_Ubicacions_ProveedorId"))
                    {
                        ModelState.AddModelError(nameof(equipo.ProveedorId), "Ya existe un Equipo con este Proveedor");
                    }
                    else if (sqlEx.Message.Contains("IX_Ubicacions_UbicacionId"))
                    {
                        ModelState.AddModelError(nameof(equipo.UbicacionId), "Ya existe un Equipo con esta Ubicacion");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Ocurrio un error en la base de datos");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Ocurrio un error inesperado");
                }
            }
            ViewBag.UbicacionId = new SelectList(await _context.Ubicaciones.ToListAsync(), "UbicacionId", "Nombre", equipo.UbicacionId);
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", equipo.ProveedorId);
            return View(equipo);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
            {
                return RedirectToAction(nameof(Index));
            }
            ViewBag.UbicacionId = new SelectList(await _context.Ubicaciones.ToListAsync(), "UbicacionId", "Nombre", equipo.UbicacionId);
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", equipo.ProveedorId);
            return View(equipo);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Equipo equipo)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.UbicacionId = new SelectList(await _context.Ubicaciones.ToListAsync(), "UbicacionId", "Nombre", equipo.UbicacionId);
                ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", equipo.ProveedorId);
                return View(equipo);
            }
            try
            {
                _context.Equipos.Update(equipo);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Equipo actualizado con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Ubicaciones_Codigo"))
                    {
                        ModelState.AddModelError(nameof(equipo.Codigo), "Ya existe un Equipo con este Codigo");
                    }
                    else if (sqlEx.Message.Contains("IX_Ubicacions_ProveedorId"))
                    {
                        ModelState.AddModelError(nameof(equipo.ProveedorId), "Ya existe un Equipo con este Proveedor");
                    }
                    else if (sqlEx.Message.Contains("IX_Ubicacions_UbicacionId"))
                    {
                        ModelState.AddModelError(nameof(equipo.UbicacionId), "Ya existe un Equipo con esta Ubicacion");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Ocurrio un error en la base de datos");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Ocurrio un error inesperado");
                }
            }
            ViewBag.UbicacionId = new SelectList(await _context.Ubicaciones.ToListAsync(), "UbicacionId", "Nombre", equipo.UbicacionId);
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", equipo.ProveedorId);
            return View(equipo);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(equipo);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
            {
                TempData["Error"] = "Equipo no existe";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                _context.Equipos.Remove(equipo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
                {
                    TempData["Error"] = "Le Equipo tiene elementos activos. No se puede eliminar";
                }
                else
                {
                    TempData["Error"] = "No se puede eliminar, Error inesperado";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
