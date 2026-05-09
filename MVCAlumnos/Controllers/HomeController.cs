using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCAlumnos.Data;
using MVCAlumnos.Models;
using System.Diagnostics;
using System.Threading.Tasks;

namespace MVCAlumnos.Controllers
{
    
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inyectamos la base de datos al HomeController
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Consultamos los totales para los "Botones Grandes"
            ViewBag.TotalAlumnos = await _context.Alumnos.CountAsync();
            ViewBag.TotalMaterias = await _context.Materias.CountAsync();
            ViewBag.TotalProfesores = await _context.Profesores.CountAsync();
            ViewBag.TotalInscripciones = await _context.AlumnoMaterias.CountAsync();

            // Consultamos las listas para los paneles scrolleables
            ViewBag.Alumnos = await _context.Alumnos.ToListAsync();
            ViewBag.Materias = await _context.Materias.Include(m => m.Profesor).ToListAsync();
            ViewBag.Profesores = await _context.Profesores.ToListAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}