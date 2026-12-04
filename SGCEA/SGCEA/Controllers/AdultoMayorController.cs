using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGCEA.Data;
using SGCEA.Models;

namespace SGCEA.Controllers
{
    [Authorize]
    public class AdultoMayorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdultoMayorController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _context.AdultosMayores
                .OrderBy(a => a.Apellidos)
                .ToListAsync();
            return View(lista);
        }

        public IActionResult Crear()
        {
            return View(new AdultoMayorViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(AdultoMayorViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            if (await _context.AdultosMayores.AnyAsync(a => a.Cedula == modelo.Cedula))
            {
                ModelState.AddModelError("Cedula", "Ya existe un adulto mayor registrado con esa cédula.");
                return View(modelo);
            }

            var adulto = new AdultoMayor
            {
                Cedula = modelo.Cedula,
                Nombre = modelo.Nombre,
                Apellidos = modelo.Apellidos,
                FechaNacimiento = modelo.FechaNacimiento,
                Telefono = modelo.Telefono,
                Direccion = modelo.Direccion,
                ContactoEmergencia = modelo.ContactoEmergencia,
                TelefonoEmergencia = modelo.TelefonoEmergencia,
                Activo = modelo.Activo
            };

            _context.AdultosMayores.Add(adulto);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Adulto mayor registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int id)
        {
            var adulto = await _context.AdultosMayores.FindAsync(id);
            if (adulto == null)
                return NotFound();

            var modelo = new AdultoMayorViewModel
            {
                Id = adulto.Id,
                Cedula = adulto.Cedula,
                Nombre = adulto.Nombre,
                Apellidos = adulto.Apellidos,
                FechaNacimiento = adulto.FechaNacimiento,
                Telefono = adulto.Telefono,
                Direccion = adulto.Direccion,
                ContactoEmergencia = adulto.ContactoEmergencia,
                TelefonoEmergencia = adulto.TelefonoEmergencia,
                Activo = adulto.Activo
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, AdultoMayorViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            if (await _context.AdultosMayores.AnyAsync(a => a.Cedula == modelo.Cedula && a.Id != id))
            {
                ModelState.AddModelError("Cedula", "Ya existe otro adulto mayor registrado con esa cédula.");
                return View(modelo);
            }

            var adulto = await _context.AdultosMayores.FindAsync(id);
            if (adulto == null)
                return NotFound();

            // Bloquear desactivación si tiene asistencias
            if (!modelo.Activo && adulto.Activo)
            {
                if (await _context.Asistencias.AnyAsync(a => a.AdultoMayorId == id))
                {
                    TempData["Error"] = "No se puede desactivar el adulto mayor porque está registrado en una o más actividades.";
                    return RedirectToAction(nameof(Index));
                }
            }

            adulto.Cedula = modelo.Cedula;
            adulto.Nombre = modelo.Nombre;
            adulto.Apellidos = modelo.Apellidos;
            adulto.FechaNacimiento = modelo.FechaNacimiento;
            adulto.Telefono = modelo.Telefono;
            adulto.Direccion = modelo.Direccion;
            adulto.ContactoEmergencia = modelo.ContactoEmergencia;
            adulto.TelefonoEmergencia = modelo.TelefonoEmergencia;
            adulto.Activo = modelo.Activo;

            await _context.SaveChangesAsync();

            TempData["Exito"] = "Adulto mayor actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detalles(int id)
        {
            var adulto = await _context.AdultosMayores.FindAsync(id);
            if (adulto == null)
                return NotFound();

            return View(adulto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (await _context.Asistencias.AnyAsync(a => a.AdultoMayorId == id))
            {
                TempData["Error"] = "No se puede eliminar el adulto mayor porque está registrado en una o más actividades.";
                return RedirectToAction(nameof(Index));
            }

            var adulto = await _context.AdultosMayores.FindAsync(id);
            if (adulto == null) return NotFound();

            _context.AdultosMayores.Remove(adulto);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Adulto mayor eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}