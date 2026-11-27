using FinalSpring.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalSpring.Controllers
{
    public class ProveedorController : Controller
    {
        private readonly FinalSpringContext _context;
        public ProveedorController (FinalSpringContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var proveedores = await _context.Proveedores.ToListAsync();
            return View(proveedores);
        }


    }
}
