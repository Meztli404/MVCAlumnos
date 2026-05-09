using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCAlumnos.Data;
using MVCAlumnos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCAlumnos.Controllers
{
    [Authorize]
    public class AlumnoMateriasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AlumnoMateriasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AlumnoMaterias
        // ✅ CORRECCIÓN: Este es el ÚNICO método Index que debe existir aquí
        public async Task<IActionResult> Index(int? filterMateriaId, string searchAlumno)
        {
            var query = _context.AlumnoMaterias
                .Include(a => a.Alumno)
                .Include(a => a.Materia)
                .AsQueryable();

            // 1. Filtro por Dropdown de Materia
            if (filterMateriaId.HasValue)
            {
                query = query.Where(am => am.MateriaId == filterMateriaId.Value);
            }

            // 2. Filtro por Búsqueda de Alumno (Nombre)
            if (!string.IsNullOrEmpty(searchAlumno))
            {
                query = query.Where(am => am.Alumno.Nombre.Contains(searchAlumno));
            }

            // Guardar valores en ViewData para mantener los filtros seleccionados en la vista
            ViewData["MateriasList"] = new SelectList(_context.Materias, "Id", "Nombre", filterMateriaId);
            ViewData["CurrentSearchAlumno"] = searchAlumno;

            return View(await query.ToListAsync());
        }

        // GET: AlumnoMaterias/Details
        public async Task<IActionResult> Details(int? alumnoId, int? materiaId)
        {
            if (alumnoId == null || materiaId == null)
            {
                return NotFound();
            }

            var alumnoMateria = await _context.AlumnoMaterias
                .Include(a => a.Alumno)
                .Include(a => a.Materia)
                .FirstOrDefaultAsync(m => m.AlumnoId == alumnoId && m.MateriaId == materiaId);

            if (alumnoMateria == null)
            {
                return NotFound();
            }

            return View(alumnoMateria);
        }

        // GET: AlumnoMaterias/Create
        public IActionResult Create()
        {
            ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Nombre");
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Nombre");
            return View();
        }

        // POST: AlumnoMaterias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AlumnoId,MateriaId")] AlumnoMateria alumnoMateria)
        {
            if (ModelState.IsValid)
            {
                bool existe = _context.AlumnoMaterias.Any(am => am.AlumnoId == alumnoMateria.AlumnoId && am.MateriaId == alumnoMateria.MateriaId);
                if (existe)
                {
                    ModelState.AddModelError("", "El alumno ya está inscrito en esta materia.");
                }
                else
                {
                    _context.Add(alumnoMateria);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Nombre", alumnoMateria.AlumnoId);
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Nombre", alumnoMateria.MateriaId);
            return View(alumnoMateria);
        }

        // GET: AlumnoMaterias/Edit
        public async Task<IActionResult> Edit(int? alumnoId, int? materiaId)
        {
            if (alumnoId == null || materiaId == null)
            {
                return NotFound();
            }

            var alumnoMateria = await _context.AlumnoMaterias.FindAsync(alumnoId, materiaId);
            if (alumnoMateria == null)
            {
                return NotFound();
            }

            // Pasamos los IDs originales a la vista usando ViewBag para saber qué registro modificar
            ViewBag.OriginalAlumnoId = alumnoId;
            ViewBag.OriginalMateriaId = materiaId;

            ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Nombre", alumnoMateria.AlumnoId);
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Nombre", alumnoMateria.MateriaId);
            return View(alumnoMateria);
        }

        // POST: AlumnoMaterias/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int originalAlumnoId, int originalMateriaId, [Bind("AlumnoId,MateriaId")] AlumnoMateria alumnoMateria)
        {
            if (ModelState.IsValid)
            {
                // 1. Verificamos si realmente hubo un cambio en las llaves
                if (originalAlumnoId != alumnoMateria.AlumnoId || originalMateriaId != alumnoMateria.MateriaId)
                {
                    // 2. Verificamos que la nueva combinación no exista ya
                    bool nuevaCombinacionExiste = _context.AlumnoMaterias.Any(am => am.AlumnoId == alumnoMateria.AlumnoId && am.MateriaId == alumnoMateria.MateriaId);

                    if (nuevaCombinacionExiste)
                    {
                        ModelState.AddModelError("", "La relación que intentas crear ya existe (el alumno ya tiene esa materia).");

                        // Recargamos los ViewBags para que la vista no explote al volver a cargar
                        ViewBag.OriginalAlumnoId = originalAlumnoId;
                        ViewBag.OriginalMateriaId = originalMateriaId;
                        ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Nombre", alumnoMateria.AlumnoId);
                        ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Nombre", alumnoMateria.MateriaId);
                        return View(alumnoMateria);
                    }

                    // 3. Buscamos el registro viejo y lo eliminamos
                    var registroViejo = await _context.AlumnoMaterias.FindAsync(originalAlumnoId, originalMateriaId);
                    if (registroViejo != null)
                    {
                        _context.AlumnoMaterias.Remove(registroViejo);
                        await _context.SaveChangesAsync(); // Guardamos el borrado
                    }

                    // 4. Agregamos el registro nuevo
                    _context.Add(alumnoMateria);
                }

                // Guardamos los cambios finales (ya sea el nuevo registro, o nada si no cambiaron nada)
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.OriginalAlumnoId = originalAlumnoId;
            ViewBag.OriginalMateriaId = originalMateriaId;
            ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Nombre", alumnoMateria.AlumnoId);
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Nombre", alumnoMateria.MateriaId);
            return View(alumnoMateria);
        }

        // GET: AlumnoMaterias/Delete
        public async Task<IActionResult> Delete(int? alumnoId, int? materiaId)
        {
            if (alumnoId == null || materiaId == null)
            {
                return NotFound();
            }

            var alumnoMateria = await _context.AlumnoMaterias
                .Include(a => a.Alumno)
                .Include(a => a.Materia)
                .FirstOrDefaultAsync(m => m.AlumnoId == alumnoId && m.MateriaId == materiaId);

            if (alumnoMateria == null)
            {
                return NotFound();
            }

            return View(alumnoMateria);
        }

        // POST: AlumnoMaterias/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int alumnoId, int materiaId)
        {
            var alumnoMateria = await _context.AlumnoMaterias.FindAsync(alumnoId, materiaId);
            if (alumnoMateria != null)
            {
                _context.AlumnoMaterias.Remove(alumnoMateria);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}