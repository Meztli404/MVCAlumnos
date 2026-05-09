using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCAlumnos.Data;
using MVCAlumnos.Helpers;
using MVCAlumnos.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace MVCAlumnos.Controllers
{
    [Authorize] // Bloquea a usuarios no logueados
    public class MateriasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MateriasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Materias
        public async Task<IActionResult> Index(string searchString, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;
            var materias = _context.Materias.Include(m => m.Profesor).AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                materias = materias.Where(m => m.Nombre.Contains(searchString));
            }

            materias = materias.OrderBy(m => m.Nombre);
            int pageSize = 5;

            return View(await PaginatedList<Materia>.CreateAsync(materias.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        // GET: Materias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            // Incluimos al profesor para poder ver su nombre en los detalles
            var materia = await _context.Materias
                .Include(m => m.Profesor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (materia == null) return NotFound();

            return View(materia);
        }

        // GET: Materias/Create
        [Authorize(Roles = "Admin")] // Solo Admins pueden crear
        public IActionResult Create()
        {
            ViewData["ProfesorId"] = new SelectList(_context.Profesores, "Id", "Nombre");
            return View();
        }

        // POST: Materias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Creditos,ProfesorId")] Materia materia)
        {
            if (ModelState.IsValid)
            {
                _context.Add(materia);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProfesorId"] = new SelectList(_context.Profesores, "Id", "Nombre", materia.ProfesorId);
            return View(materia);
        }

        // GET: Materias/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var materia = await _context.Materias.FindAsync(id);
            if (materia == null) return NotFound();

            ViewData["ProfesorId"] = new SelectList(_context.Profesores, "Id", "Nombre", materia.ProfesorId);
            return View(materia);
        }

        // POST: Materias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Creditos,ProfesorId")] Materia materia)
        {
            if (id != materia.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(materia);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProfesorId"] = new SelectList(_context.Profesores, "Id", "Nombre", materia.ProfesorId);
            return View(materia);
        }

        // GET: Materias/Delete/5
        [Authorize(Roles = "Admin")] // Solo Admins pueden borrar
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var materia = await _context.Materias
                .Include(m => m.Profesor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (materia == null) return NotFound();

            return View(materia);
        }

        // POST: Materias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var materia = await _context.Materias.FindAsync(id);
            if (materia != null)
            {
                _context.Materias.Remove(materia);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}