using FinalSpring.Data;
using FinalSpring.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FinalSpring.Controllers
{
    public class EncargadoController : Controller
    {
        private readonly FinalSpringContext _context;

        public EncargadoController(FinalSpringContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var encargados = await _context.Encargados.ToListAsync();
            return View(encargados);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Encargado encargado)
        {
            if (!ModelState.IsValid)
            {
                return View(encargado);
            }
            try
            {
                _context.Encargados.Add(encargado);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Encargado creado con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Encargados_Correo"))
                    {
                        ModelState.AddModelError(nameof(encargado.Correo), "Ya existe un Encargado con este Correo");
                    }
                    else if (sqlEx.Message.Contains("IX_Encargados_Documento"))
                    {
                        ModelState.AddModelError(nameof(encargado.Documento), "Ya existe un Encargado con este Documento");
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

            return View(encargado);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }
            var encargado = await _context.Encargados.FindAsync(id);
            if (encargado == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(encargado);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Encargado encargado)
        {
            if (!ModelState.IsValid)
            {
                return View(encargado);
            }
            try
            {
                _context.Encargados.Update(encargado);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Encargado actualizado con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Encargados_Correo"))
                    {
                        ModelState.AddModelError(nameof(encargado.Correo), "Ya existe un Encargado con este Correo");
                    }
                    else if (sqlEx.Message.Contains("IX_Encargados_Documento"))
                    {
                        ModelState.AddModelError(nameof(encargado.Documento), "Ya existe un Encargado con este Documento");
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

            return View(encargado);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var encargado = await _context.Encargados.FindAsync(id);
            if (encargado == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(encargado);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var encargado = await _context.Encargados.FindAsync(id);
            if (encargado == null)
            {
                TempData["Error"] = "Encargado no existe";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                _context.Encargados.Remove(encargado);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
                {
                    TempData["Error"] = "El Encargado tiene elementos activos. No se puede eliminar";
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
