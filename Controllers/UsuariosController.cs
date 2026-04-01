using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Relaciones_Avanzadas.Data;
using Relaciones_Avanzadas.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Relaciones_Avanzadas.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: Usuarios (Leer Todos)
        public async Task<IActionResult> Index()
        {
            // Carga de datos relacionados (Requisito PDF 1:1)
            var usuarios = await _context.Usuarios.Include(u => u.Perfil).ToListAsync();
            return View(usuarios);
        }

        // 2. GET: Usuarios/Details/5 (Leer Uno)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios
                .Include(u => u.Perfil)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // 3. GET: Usuarios/Create (Mostrar formulario de creación)
        public IActionResult Create()
        {
            return View();
        }

        // 4. POST: Usuarios/Create (Guardar nuevo)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Email")] Usuario usuario, string direccion, string telefono, DateTime fechaNacimiento)
        {
            ModelState.Remove("Perfil");

            if (fechaNacimiento > DateTime.Now)
            {
                ModelState.AddModelError("fechaNacimiento", "La fecha no puede ser futura.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var nuevoPerfil = new Perfil
                    {
                        Direccion = direccion,
                        Telefono = telefono,
                        FechaNacimiento = fechaNacimiento
                    };

                    usuario.Perfil = nuevoPerfil;

                    _context.Add(usuario);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar en la base de datos: " + ex.Message);
                }
            }

            return View(usuario);
        }

        // 5. GET: Usuarios/Edit/5 (Mostrar formulario de edición con datos cargados)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            // Cargamos el usuario y su perfil para poder editarlos
            var usuario = await _context.Usuarios
                .Include(u => u.Perfil)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // 6. POST: Usuarios/Edit/5 (Guardar cambios de edición)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Email")] Usuario usuario, int perfilId, string direccion, string telefono, DateTime fechaNacimiento)
        {
            if (id != usuario.Id) return NotFound();

            ModelState.Remove("Perfil");

            if (fechaNacimiento > DateTime.Now)
            {
                ModelState.AddModelError("fechaNacimiento", "La fecha no puede ser futura.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Buscamos el perfil existente para actualizarlo
                    var perfilExistente = await _context.Perfiles.FindAsync(perfilId);

                    if (perfilExistente != null)
                    {
                        perfilExistente.Direccion = direccion;
                        perfilExistente.Telefono = telefono;
                        perfilExistente.FechaNacimiento = fechaNacimiento;
                        _context.Update(perfilExistente);
                    }

                    // Actualizamos los datos de la cuenta (Usuario)
                    _context.Update(usuario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuario.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // 7. GET: Usuarios/Delete/5 (Mostrar pantalla de confirmación)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios
                .Include(u => u.Perfil)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // 8. POST: Usuarios/Delete/5 (Ejecutar la eliminación)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Método auxiliar para comprobar si existe
        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}