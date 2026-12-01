using FinalSpring.Data;
using FinalSpring.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FinalSpring.Controllers
{
    public class ProveedorController : Controller
    {
        private readonly FinalSpringContext _context;
        public ProveedorController(FinalSpringContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var proveedores = await _context.Proveedores.ToListAsync();
            return View(proveedores);
        }

        [HttpGet]
        public IActionResult Create() 
        { 
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Proveedor proveedor)
        {
            if (!ModelState.IsValid)
            {
                return View(proveedor);
            }
            try
            {
                _context.Proveedores.Add(proveedor);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Proveedor creado con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e) 
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Proveedores_Nit"))
                    {
                        ModelState.AddModelError(nameof(proveedor.Nit), "Ya existe un Proveedor con este NIT");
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

            return View(proveedor);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id==null)
            {
                return RedirectToAction(nameof(Index));
            }
            var proveedor = await _context.Proveedores.FindAsync(id);
            if(proveedor == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(proveedor);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit (Proveedor proveedor)
        {
            if (!ModelState.IsValid)
            {
                return View(proveedor);
            }
            try
            {
                _context.Proveedores.Update(proveedor);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Proveedor Actualizado con exito";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException e)
            {
                if (e.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    if (sqlEx.Message.Contains("IX_Proveedores_Nit"))
                    {
                        ModelState.AddModelError(nameof(proveedor.Nit), "Ya existe un Proveedor con este NIT");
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

            return View(proveedor);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if(proveedor != null)
            {
                return View(proveedor);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null)
            {
                TempData["Error"] = "Proveedor no existe";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                _context.Proveedores.Remove(proveedor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
                {
                    TempData["Error"] = "El Proveedor tiene elementos activos. No se puede eliminar";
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
