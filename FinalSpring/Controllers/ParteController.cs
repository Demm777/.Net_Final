using FinalSpring.Data;
using FinalSpring.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FinalSpring.Controllers
{
    public class ParteController : Controller
    {
        private readonly FinalSpringContext _context;

        public ParteController(FinalSpringContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Parte> partes = await _context.Partes
                .Include(part => part.Equipo)
                .Include(part => part.Proveedor)
                .ToListAsync();
            return View(partes);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca");
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Parte parte)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca", parte.EquipoId);
                ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", parte.ProveedorId);
                return View(parte);
            }
            try
            {
                _context.Partes.Add(parte);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Parte creado con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Partes_Codigo"))
                    {
                        ModelState.AddModelError(nameof(parte.Codigo), "Ya existe una Parte con este Codigo");
                    }
                    else if (sqlEx.Message.Contains("IX_Partes_ProveedorId"))
                    {
                        ModelState.AddModelError(nameof(parte.ProveedorId), "Ya existe una Parte con este Proveedor");
                    }
                    else if (sqlEx.Message.Contains("IX_Partes_EquipoId"))
                    {
                        ModelState.AddModelError(nameof(parte.EquipoId), "Ya existe una Parte con esta Ubicacion");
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
            ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca", parte.EquipoId);
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", parte.ProveedorId);
            return View(parte);
        }

        [HttpGet]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }
            var parte = await _context.Partes.FindAsync(id);
            if (parte == null)
            {
                return RedirectToAction(nameof(Index));
            }
            ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca", parte.EquipoId);
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", parte.ProveedorId);
            return View(parte);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Parte parte)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca", parte.EquipoId);
                ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", parte.ProveedorId);
                return View(parte);
            }
            try
            {
                _context.Partes.Update(parte);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Parte actualizada con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Partes_Codigo"))
                    {
                        ModelState.AddModelError(nameof(parte.Codigo), "Ya existe una Parte con este Codigo");
                    }
                    else if (sqlEx.Message.Contains("IX_Partes_ProveedorId"))
                    {
                        ModelState.AddModelError(nameof(parte.ProveedorId), "Ya existe una Parte con este Proveedor");
                    }
                    else if (sqlEx.Message.Contains("IX_Partes_EquipoId"))
                    {
                        ModelState.AddModelError(nameof(parte.EquipoId), "Ya existe una Parte con esta Ubicacion");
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
            ViewBag.EquipoId = new SelectList(await _context.Equipos.ToListAsync(), "EquipoId", "Marca", parte.EquipoId);
            ViewBag.ProveedorId = new SelectList(await _context.Proveedores.ToListAsync(), "ProveedorId", "RazonSocial", parte.ProveedorId);
            return View(parte);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var parte = await _context.Partes.FindAsync(id);
            if (parte == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(parte);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var parte = await _context.Partes.FindAsync(id);
            if (parte == null)
            {
                TempData["Error"] = "Equipo no existe";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                _context.Partes.Remove(parte);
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
