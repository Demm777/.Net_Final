using FinalSpring.Data;
using FinalSpring.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FinalSpring.Controllers
{
    public class UbicacionController : Controller
    {
        private readonly FinalSpringContext _context;

        public UbicacionController(FinalSpringContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Ubicacion> ubicaciones = await _context.Ubicaciones.Include(ubi=>ubi.Encargado).ToListAsync();
            return View(ubicaciones);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.EncargadoId=new SelectList(await _context.Encargados.ToListAsync(),"EncargadoId","NombreCompleto");
            return View();
        }
            
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ubicacion ubicacion)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EncargadoId = new SelectList(await _context.Encargados.ToListAsync(), "EncargadoId", "NombreCompleto", ubicacion.EncargadoId);
                return View(ubicacion);
            }
            try
            {
                _context.Ubicaciones.Add(ubicacion);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Ubicacion creada con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Ubicaciones_Codigo"))
                    {
                        ModelState.AddModelError(nameof(ubicacion.Codigo), "Ya existe una Ubicacion con este Codigo");
                    }
                    else if (sqlEx.Message.Contains("IX_Ubicaciones_EncargadoId"))
                    {
                        ModelState.AddModelError(nameof(ubicacion.EncargadoId), "Ya existe un Ubicacion con este Encargado");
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
            ViewBag.EncargadoId = new SelectList(await _context.Encargados.ToListAsync(), "EncargadoId", "NombreCompleto", ubicacion.EncargadoId);
            return View(ubicacion);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }
            var ubicacion = await _context.Ubicaciones.FindAsync(id);
            if (ubicacion == null)
            {
                return RedirectToAction(nameof(Index));
            }
            ViewBag.EncargadoId = new SelectList(await _context.Encargados.ToListAsync(), "EncargadoId", "NombreCompleto", ubicacion.EncargadoId);
            return View(ubicacion);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Ubicacion ubicacion)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.EncargadoId = new SelectList(await _context.Encargados.ToListAsync(), "EncargadoId", "NombreCompleto", ubicacion.EncargadoId);
                return View(ubicacion);
            }
            try
            {
                _context.Ubicaciones.Update(ubicacion);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Ubicacion actualizada con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Ubicaciones_Codigo"))
                    {
                        ModelState.AddModelError(nameof(ubicacion.Codigo), "Ya existe una Ubicacion con este Codigo");
                    }
                    else if (sqlEx.Message.Contains("IX_Ubicaciones_EncargadoId"))
                    {
                        ModelState.AddModelError(nameof(ubicacion.EncargadoId), "Ya existe un Ubicacion con este Encargado");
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
            ViewBag.EncargadoId = new SelectList(await _context.Encargados.ToListAsync(), "EncargadoId", "NombreCompleto", ubicacion.EncargadoId);
            return View(ubicacion);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var ubicacion = await _context.Ubicaciones.FindAsync(id);
            if (ubicacion == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(ubicacion);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ubicacion = await _context.Ubicaciones.FindAsync(id);
            if (ubicacion == null)
            {
                TempData["Error"] = "Ubicacion no existe";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                _context.Ubicaciones.Remove(ubicacion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
                {
                    TempData["Error"] = "La Ubicacion tiene elementos activos. No se puede eliminar";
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
