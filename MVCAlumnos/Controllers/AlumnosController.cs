using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCAlumnos.Data;
using MVCAlumnos.Models;

namespace MVCAlumnos.Controllers
{
    [Authorize]
    public class AlumnosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AlumnosController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Alumnos
        public async Task<IActionResult> Index(string searchNombre, string searchCarrera)
        {
            ViewData["CurrentSearchNombre"] = searchNombre;
            ViewData["CurrentSearchCarrera"] = searchCarrera;

            var alumnos = from a in _context.Alumnos select a;

            if (!String.IsNullOrEmpty(searchNombre))
            {
                alumnos = alumnos.Where(s => s.Nombre.Contains(searchNombre));
            }
            if (!String.IsNullOrEmpty(searchCarrera))
            {
                alumnos = alumnos.Where(s => s.Carrera.Contains(searchCarrera));
            }

            return View(await alumnos.ToListAsync());
        }

        // GET: Alumnos/Details/5
        public IActionResult Details(int id)
        {
            var alumnos = _context.Alumnos.FirstOrDefault(a => a.Id == id);
            if (alumnos == null) return NotFound();
            return View(alumnos);
        }

        // GET: Alumnos/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Alumnos/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Alumnos alumno)
        {
            if (ModelState.IsValid)
            {
                if (alumno.FotoArchivo != null)
                {
                    string folder = "images/";
                    string fileName = Guid.NewGuid().ToString() + "_" + alumno.FotoArchivo.FileName;
                    string serverFolder = Path.Combine(_webHostEnvironment.WebRootPath, folder);

                    if (!Directory.Exists(serverFolder)) Directory.CreateDirectory(serverFolder);

                    string filePath = Path.Combine(serverFolder, fileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await alumno.FotoArchivo.CopyToAsync(fileStream);
                    }

                    // Guardamos la ruta relativa que el navegador entiende
                    alumno.FotoUrl = "/" + folder + fileName;
                }

                _context.Alumnos.Add(alumno);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(alumno);
        }

        // GET: Alumnos/Edit/5
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var alumnos = _context.Alumnos.FirstOrDefault(a => a.Id == id);
            if (alumnos == null) return NotFound();
            return View(alumnos);
        }

        // POST: Alumnos/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Alumnos alumnos)
        {
            if (id != alumnos.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (alumnos.FotoArchivo != null)
                    {
                        string folder = "images/";
                        string fileName = Guid.NewGuid().ToString() + "_" + alumnos.FotoArchivo.FileName;
                        string serverFolder = Path.Combine(_webHostEnvironment.WebRootPath, folder);

                        if (!Directory.Exists(serverFolder)) Directory.CreateDirectory(serverFolder);

                        string filePath = Path.Combine(serverFolder, fileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await alumnos.FotoArchivo.CopyToAsync(fileStream);
                        }

                        // Borrar la foto anterior solo si era un archivo local (empieza con /images/)
                        if (!string.IsNullOrEmpty(alumnos.FotoUrl) && alumnos.FotoUrl.StartsWith("/images/"))
                        {
                            var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, alumnos.FotoUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath)) System.IO.File.Delete(oldFilePath);
                        }

                        alumnos.FotoUrl = "/" + folder + fileName;
                    }

                    _context.Alumnos.Update(alumnos);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Alumnos.Any(a => a.Id == alumnos.Id)) return NotFound();
                    else throw;
                }
            }
            return View(alumnos);
        }

        // GET: Alumnos/Delete/5
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var alumnos = _context.Alumnos.FirstOrDefault(a => a.Id == id);
            if (alumnos == null) return NotFound();
            return View(alumnos);
        }

        // POST: Alumnos/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var alumnos = _context.Alumnos.FirstOrDefault(a => a.Id == id);
            if (alumnos != null)
            {
                // Borrar foto local si existe
                if (!string.IsNullOrEmpty(alumnos.FotoUrl) && alumnos.FotoUrl.StartsWith("/images/"))
                {
                    var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, alumnos.FotoUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath)) System.IO.File.Delete(oldFilePath);
                }

                _context.Alumnos.Remove(alumnos);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}