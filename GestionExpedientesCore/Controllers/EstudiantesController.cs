using Microsoft.AspNetCore.Mvc;
using GestionExpedientesCore.Data;
using GestionExpedientesCore.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionExpedientesCore.Controllers
{
    public class EstudiantesController(ApplicationDbContext context) : Controller
    {
        private readonly ApplicationDbContext _context = context;

        // ===============================
        // LISTAR
        // ===============================
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Estudiantes.ToListAsync();
            return View(lista);
        }

        // ===============================
        // CREAR (GET)
        // ===============================
        public IActionResult Create()
        {
            return View();
        }

        // ===============================
        // CREAR (POST)
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Estudiante estudiante)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estudiante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(estudiante);
        }

        // ===============================
        // EDITAR (GET)
        // ===============================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var estudiante = await _context.Estudiantes.FindAsync(id);

            if (estudiante == null)
                return NotFound();

            return View(estudiante);
        }

        // ===============================
        // EDITAR (POST)
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Estudiante estudiante)
        {
            if (id != estudiante.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(estudiante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(estudiante);
        }

        // ===============================
        // ELIMINAR (GET)
        // ===============================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(m => m.Id == id);

            if (estudiante == null)
                return NotFound();

            return View(estudiante);
        }

        // ===============================
        // ELIMINAR (POST)
        // ===============================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);

            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}