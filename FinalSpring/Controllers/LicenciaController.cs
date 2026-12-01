using FinalSpring.Data;
using FinalSpring.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FinalSpring.Controllers
{
    public class LicenciaController : Controller
    {
        private readonly FinalSpringContext _context;

        public LicenciaController(FinalSpringContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Licencia> licencias = await _context.Licencias
                .Include(part => part.Equipo)
                .Include(part => part.Proveedor)
                .ToListAsync();
            return View(licencias);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca");
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial");
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Licencia licencia)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca");
                ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial");
                return View(licencia);
            }
            try
            {
                _context.Licencias.Add(licencia);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Licencia creado con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Licencias_Codigo"))
                    {
                        ModelState.AddModelError(nameof(licencia.Codigo), "Ya existe una Licencia con este Codigo");
                    }
                    else if (sqlEx.Message.Contains("IX_Licencias_ProveedorId"))
                    {
                        ModelState.AddModelError(nameof(licencia.ProveedorId), "Ya existe una Licencia con este Proveedor");
                    }
                    else if (sqlEx.Message.Contains("IX_Licencias_LlaveId"))
                    {
                        ModelState.AddModelError(nameof(licencia.Llave), "Ya existe una Licencia con esta Llave");
                    }
                    else if (sqlEx.Message.Contains("IX_Licencias_EquipoId"))
                    {
                        ModelState.AddModelError(nameof(licencia.EquipoId), "Ya existe una Licencia con esta Ubicacion");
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
            ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca");
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial");
            return View(licencia);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) 
            {
                return RedirectToAction(nameof(Index));
            }
            var licencia = await _context.Licencias.FindAsync(id);
            if (licencia == null)
            {
                return RedirectToAction(nameof(Index));
            }
            ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca", licencia.EquipoId);
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", licencia.ProveedorId);
            return View(licencia);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Licencia licencia)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca");
                ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial");
                return View(licencia);
            }
            try
            {
                _context.Licencias.Update(licencia);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Licencia actualizada con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Licencias_Codigo"))
                    {
                        ModelState.AddModelError(nameof(licencia.Codigo), "Ya existe una Licencia con este Codigo");
                    }
                    else if (sqlEx.Message.Contains("IX_Licencias_ProveedorId"))
                    {
                        ModelState.AddModelError(nameof(licencia.ProveedorId), "Ya existe una Licencia con este Proveedor");
                    }
                    else if (sqlEx.Message.Contains("IX_Licencias_LlaveId"))
                    {
                        ModelState.AddModelError(nameof(licencia.Llave), "Ya existe una Licencia con esta Llave");
                    }
                    else if (sqlEx.Message.Contains("IX_Licencias_EquipoId"))
                    {
                        ModelState.AddModelError(nameof(licencia.EquipoId), "Ya existe una Licencia con esta Ubicacion");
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
            ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca", licencia.EquipoId);
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", licencia.ProveedorId);
            return View(licencia);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var licencia = await _context.Licencias.FindAsync(id);
            if (licencia == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(licencia);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var licencia = await _context.Licencias.FindAsync(id);
            if (licencia == null)
            {
                TempData["Error"] = "Licencia no existe";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                _context.Licencias.Remove(licencia);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
                {
                    TempData["Error"] = "Le Parte tiene elementos activos. No se puede eliminar";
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
