using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGCEA.Data;
using SGCEA.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SGCEA.Controllers
{
    [Authorize]
    public class AsistenciaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AsistenciaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _context.Asistencias
                .Include(a => a.AdultoMayor)
                .Include(a => a.Actividad)
                .OrderBy(a => a.Actividad!.Nombre)
                .ThenBy(a => a.AdultoMayor!.Apellidos)
                .ToListAsync();
            return View(lista);
        }

        public async Task<IActionResult> Registrar(int? actividadId = null)
        {
            var modelo = new AsistenciaViewModel
            {
                ActividadId = actividadId ?? 0
            };
            await CargarListas(modelo);
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(AsistenciaViewModel modelo)
        {
            if (await _context.Asistencias.AnyAsync(a =>
                a.AdultoMayorId == modelo.AdultoMayorId && a.ActividadId == modelo.ActividadId))
            {
                ModelState.AddModelError("AdultoMayorId", "Este adulto mayor ya está registrado en esa actividad.");
            }

            if (!ModelState.IsValid)
            {
                await CargarListas(modelo);
                return View(modelo);
            }

            var asistencia = new Asistencia
            {
                AdultoMayorId = modelo.AdultoMayorId,
                ActividadId = modelo.ActividadId
            };

            _context.Asistencias.Add(asistencia);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Asistencia registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int id)
        {
            var asistencia = await _context.Asistencias.FindAsync(id);
            if (asistencia == null) return NotFound();

            var modelo = new AsistenciaViewModel
            {
                Id = asistencia.Id,
                AdultoMayorId = asistencia.AdultoMayorId,
                ActividadId = asistencia.ActividadId
            };
            await CargarListas(modelo);
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, AsistenciaViewModel modelo)
        {
            if (await _context.Asistencias.AnyAsync(a =>
                a.AdultoMayorId == modelo.AdultoMayorId &&
                a.ActividadId == modelo.ActividadId &&
                a.Id != id))
            {
                ModelState.AddModelError("AdultoMayorId", "Este adulto mayor ya está registrado en esa actividad.");
            }

            if (!ModelState.IsValid)
            {
                await CargarListas(modelo);
                return View(modelo);
            }

            var asistencia = await _context.Asistencias.FindAsync(id);
            if (asistencia == null) return NotFound();

            asistencia.AdultoMayorId = modelo.AdultoMayorId;
            asistencia.ActividadId = modelo.ActividadId;

            await _context.SaveChangesAsync();

            TempData["Exito"] = "Asistencia actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detalles(int id)
        {
            var asistencia = await _context.Asistencias
                .Include(a => a.AdultoMayor)
                .Include(a => a.Actividad)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (asistencia == null) return NotFound();
            return View(asistencia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var asistencia = await _context.Asistencias.FindAsync(id);
            if (asistencia == null) return NotFound();

            _context.Asistencias.Remove(asistencia);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Asistencia eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarListas(AsistenciaViewModel modelo)
        {
            var adultos = await _context.AdultosMayores
                .Where(a => a.Activo)
                .OrderBy(a => a.Apellidos)
                .Select(a => new { a.Id, NombreCompleto = a.Nombre + " " + a.Apellidos })
                .ToListAsync();

            modelo.AdultosMayores = new SelectList(adultos, "Id", "NombreCompleto", modelo.AdultoMayorId);

            modelo.Actividades = new SelectList(
                await _context.Actividades
                    .Where(a => a.Activa)
                    .OrderBy(a => a.Nombre)
                    .ToListAsync(),
                "Id", "Nombre", modelo.ActividadId);
        }
    }
}