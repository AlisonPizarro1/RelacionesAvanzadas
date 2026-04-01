using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Relaciones_Avanzadas.Data;
using Relaciones_Avanzadas.Models;

namespace Relaciones_Avanzadas.Controllers
{
    public class InscripcionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InscripcionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Inscripcion
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Inscripciones.Include(i => i.Curso).Include(i => i.Estudiante);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Inscripcion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscripcion = await _context.Inscripciones
                .Include(i => i.Curso)
                .Include(i => i.Estudiante)
                .FirstOrDefaultAsync(m => m.EstudianteId == id);
            if (inscripcion == null)
            {
                return NotFound();
            }

            return View(inscripcion);
        }

        // GET: Inscripcion/Create
        public IActionResult Create()
        {
            ViewData["CursoId"] = new SelectList(_context.Cursos, "Id", "Nombre");
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre");
            return View();
        }

        // POST: Inscripcion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstudianteId,CursoId,Estado")] Inscripcion inscripcion)
        {
            // ESTO SOLUCIONA EL FALLO SILENCIOSO AL INSCRIBIR
            ModelState.Remove("Estudiante");
            ModelState.Remove("Curso");

            if (ModelState.IsValid)
            {
                // Asignamos la fecha actual automáticamente (Requisito Avanzado PDF)
                inscripcion.FechaInscripcion = DateTime.Now;

                _context.Add(inscripcion);
                await _context.SaveChangesAsync();

                // Redirigimos a la lista de estudiantes para ver el resultado en su Kardex
                return RedirectToAction("Index", "Estudiantes");
            }
            ViewData["CursoId"] = new SelectList(_context.Cursos, "Id", "Nombre", inscripcion.CursoId);
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", inscripcion.EstudianteId);
            return View(inscripcion);
        }

        // GET: Inscripcion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscripcion = await _context.Inscripciones.FindAsync(id);
            if (inscripcion == null)
            {
                return NotFound();
            }
            ViewData["CursoId"] = new SelectList(_context.Cursos, "Id", "Nombre", inscripcion.CursoId);
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", inscripcion.EstudianteId);
            return View(inscripcion);
        }

        // POST: Inscripcion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EstudianteId,CursoId,FechaInscripcion,Estado")] Inscripcion inscripcion)
        {
            if (id != inscripcion.EstudianteId)
            {
                return NotFound();
            }

            // También removemos validaciones extrañas aquí por si necesitan editar después
            ModelState.Remove("Estudiante");
            ModelState.Remove("Curso");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inscripcion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InscripcionExists(inscripcion.EstudianteId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CursoId"] = new SelectList(_context.Cursos, "Id", "Nombre", inscripcion.CursoId);
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", inscripcion.EstudianteId);
            return View(inscripcion);
        }

        // GET: Inscripcion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inscripcion = await _context.Inscripciones
                .Include(i => i.Curso)
                .Include(i => i.Estudiante)
                .FirstOrDefaultAsync(m => m.EstudianteId == id);
            if (inscripcion == null)
            {
                return NotFound();
            }

            return View(inscripcion);
        }

        // POST: Inscripcion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inscripcion = await _context.Inscripciones.FindAsync(id);
            if (inscripcion != null)
            {
                _context.Inscripciones.Remove(inscripcion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InscripcionExists(int id)
        {
            return _context.Inscripciones.Any(e => e.EstudianteId == id);
        }
    }
}