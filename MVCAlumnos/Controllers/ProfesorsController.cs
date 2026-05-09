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
    public class ProfesorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfesorsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Profesor
        public async Task<IActionResult> Index()
        {
            return View(await _context.Profesores.ToListAsync());
        }

        // GET: Profesor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var profesor = await _context.Profesores.FirstOrDefaultAsync(m => m.Id == id);
            if (profesor == null) return NotFound();

            return View(profesor);
        }

        // GET: Profesor/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Profesor/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Profesor profesor)
        {
            if (ModelState.IsValid)
            {
                if (profesor.FotoArchivo != null)
                {
                    string folder = "images/";
                    string fileName = Guid.NewGuid().ToString() + "_" + profesor.FotoArchivo.FileName;
                    string serverFolder = Path.Combine(_webHostEnvironment.WebRootPath, folder);

                    if (!Directory.Exists(serverFolder)) Directory.CreateDirectory(serverFolder);

                    string filePath = Path.Combine(serverFolder, fileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await profesor.FotoArchivo.CopyToAsync(fileStream);
                    }

                    // Guardamos la ruta relativa
                    profesor.FotoUrl = "/" + folder + fileName;
                }

                _context.Add(profesor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(profesor);
        }

        // GET: Profesor/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var profesor = await _context.Profesores.FindAsync(id);
            if (profesor == null) return NotFound();

            return View(profesor);
        }

        // POST: Profesor/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Profesor profesor)
        {
            if (id != profesor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (profesor.FotoArchivo != null)
                    {
                        string folder = "images/";
                        string fileName = Guid.NewGuid().ToString() + "_" + profesor.FotoArchivo.FileName;
                        string serverFolder = Path.Combine(_webHostEnvironment.WebRootPath, folder);

                        if (!Directory.Exists(serverFolder)) Directory.CreateDirectory(serverFolder);

                        string filePath = Path.Combine(serverFolder, fileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await profesor.FotoArchivo.CopyToAsync(fileStream);
                        }

                        // Borrar la foto anterior solo si era un archivo local
                        if (!string.IsNullOrEmpty(profesor.FotoUrl) && profesor.FotoUrl.StartsWith("/images/"))
                        {
                            var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, profesor.FotoUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath)) System.IO.File.Delete(oldFilePath);
                        }

                        profesor.FotoUrl = "/" + folder + fileName;
                    }

                    _context.Update(profesor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProfesorExists(profesor.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(profesor);
        }

        // GET: Profesor/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var profesor = await _context.Profesores.FirstOrDefaultAsync(m => m.Id == id);
            if (profesor == null) return NotFound();

            return View(profesor);
        }

        // POST: Profesor/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var profesor = await _context.Profesores.FindAsync(id);
            if (profesor != null)
            {
                // Borrar foto local si existe
                if (!string.IsNullOrEmpty(profesor.FotoUrl) && profesor.FotoUrl.StartsWith("/images/"))
                {
                    var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, profesor.FotoUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath)) System.IO.File.Delete(oldFilePath);
                }

                _context.Profesores.Remove(profesor);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProfesorExists(int id)
        {
            return _context.Profesores.Any(e => e.Id == id);
        }
    }
}