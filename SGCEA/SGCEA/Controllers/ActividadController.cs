using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGCEA.Data;
using SGCEA.Models;

namespace SGCEA.Controllers
{
    [Authorize]
    public class ActividadController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ActividadController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Actividad
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Actividades
                .OrderByDescending(a => a.Fecha)
                .ToListAsync();
            return View(lista);
        }

        // GET: Actividad/Crear
        public IActionResult Crear()
        {
            return View(new ActividadViewModel());
        }

        // POST: Actividad/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ActividadViewModel modelo)
        {
            if (ModelState.ContainsKey("Hora") && modelo.Hora == null)
            {
                var horaStr = Request.Form["Hora"].ToString();
                if (TimeSpan.TryParse(horaStr, out var horaParsed))
                {
                    modelo.Hora = horaParsed;
                    ModelState.Remove("Hora");
                }
            }

            if (!ModelState.IsValid)
                return View(modelo);

            // Verificar que la fecha no sea anterior a hoy
            if (modelo.Fecha.HasValue && modelo.Fecha.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError("Fecha", "La fecha no puede ser anterior a hoy.");
                return View(modelo);
            }

            // Verificar nombre duplicado
            if (await _context.Actividades.AnyAsync(a => a.Nombre == modelo.Nombre))
            {
                ModelState.AddModelError("Nombre", "Ya existe una actividad con ese nombre.");
                return View(modelo);
            }

            // Verificar misma fecha y hora
            if (await _context.Actividades.AnyAsync(a => a.Fecha == modelo.Fecha && a.Hora == modelo.Hora))
            {
                ModelState.AddModelError("Hora", "Ya existe una actividad programada para esa fecha y hora.");
                return View(modelo);
            }

            string? imagenRuta = null;

            if (modelo.Imagen != null)
            {
                var extension = Path.GetExtension(modelo.Imagen.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                {
                    ModelState.AddModelError("Imagen", "Solo se permiten imágenes JPG o PNG.");
                    return View(modelo);
                }
                if (modelo.Imagen.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("Imagen", "La imagen no puede superar 2 MB.");
                    return View(modelo);
                }

                var nombreArchivo = $"{Guid.NewGuid()}{extension}";
                var carpeta = Path.Combine(_env.WebRootPath, "img", "actividades");
                var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await modelo.Imagen.CopyToAsync(stream);
                }

                imagenRuta = $"/img/actividades/{nombreArchivo}";
            }

            var actividad = new Actividad
            {
                Nombre = modelo.Nombre,
                Descripcion = modelo.Descripcion,
                Fecha = modelo.Fecha,
                Hora = modelo.Hora,
                Lugar = modelo.Lugar,
                Instructor = modelo.Instructor,
                ImagenRuta = imagenRuta,
                Activa = modelo.Activa
            };

            _context.Actividades.Add(actividad);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Actividad registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Actividad/Editar/5
        public async Task<IActionResult> Editar(int id)
        {
            var actividad = await _context.Actividades.FindAsync(id);
            if (actividad == null)
                return NotFound();

            var modelo = new ActividadViewModel
            {
                Id = actividad.Id,
                Nombre = actividad.Nombre,
                Descripcion = actividad.Descripcion,
                Fecha = actividad.Fecha,
                Hora = actividad.Hora,
                Lugar = actividad.Lugar,
                Instructor = actividad.Instructor,
                ImagenRuta = actividad.ImagenRuta,
                Activa = actividad.Activa
            };

            return View(modelo);
        }

        // POST: Actividad/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ActividadViewModel modelo)
        {
            if (ModelState.ContainsKey("Hora") && modelo.Hora == null)
            {
                var horaStr = Request.Form["Hora"].ToString();
                if (TimeSpan.TryParse(horaStr, out var horaParsed))
                {
                    modelo.Hora = horaParsed;
                    ModelState.Remove("Hora");
                }
            }

            if (!ModelState.IsValid)
                return View(modelo);

            // Verificar que la fecha no sea anterior a hoy
            if (modelo.Fecha.HasValue && modelo.Fecha.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError("Fecha", "La fecha no puede ser anterior a hoy.");
                return View(modelo);
            }

            // Verificar nombre duplicado excluyendo el registro actual
            if (await _context.Actividades.AnyAsync(a => a.Nombre == modelo.Nombre && a.Id != id))
            {
                ModelState.AddModelError("Nombre", "Ya existe una actividad con ese nombre.");
                return View(modelo);
            }

            // Verificar misma fecha y hora excluyendo el registro actual
            if (await _context.Actividades.AnyAsync(a => a.Fecha == modelo.Fecha && a.Hora == modelo.Hora && a.Id != id))
            {
                ModelState.AddModelError("Hora", "Ya existe una actividad programada para esa fecha y hora.");
                return View(modelo);
            }

            var actividad = await _context.Actividades.FindAsync(id);
            if (actividad == null)
                return NotFound();

            if (modelo.Imagen != null)
            {
                var extension = Path.GetExtension(modelo.Imagen.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                {
                    ModelState.AddModelError("Imagen", "Solo se permiten imágenes JPG o PNG.");
                    return View(modelo);
                }
                if (modelo.Imagen.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("Imagen", "La imagen no puede superar 2 MB.");
                    return View(modelo);
                }

                if (!string.IsNullOrEmpty(actividad.ImagenRuta))
                {
                    var rutaAnterior = Path.Combine(_env.WebRootPath, actividad.ImagenRuta.TrimStart('/'));
                    if (System.IO.File.Exists(rutaAnterior))
                        System.IO.File.Delete(rutaAnterior);
                }

                var nombreArchivo = $"{Guid.NewGuid()}{extension}";
                var carpeta = Path.Combine(_env.WebRootPath, "img", "actividades");
                var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await modelo.Imagen.CopyToAsync(stream);
                }

                actividad.ImagenRuta = $"/img/actividades/{nombreArchivo}";
            }

            actividad.Nombre = modelo.Nombre;
            actividad.Descripcion = modelo.Descripcion;
            actividad.Fecha = modelo.Fecha;
            actividad.Hora = modelo.Hora;
            actividad.Lugar = modelo.Lugar;
            actividad.Instructor = modelo.Instructor;
            actividad.Activa = modelo.Activa;

            await _context.SaveChangesAsync();

            TempData["Exito"] = "Actividad actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Actividad/Detalles/5
        public async Task<IActionResult> Detalles(int id)
        {
            var actividad = await _context.Actividades.FindAsync(id);
            if (actividad == null)
                return NotFound();

            return View(actividad);
        }

        // POST: Actividad/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var actividad = await _context.Actividades.FindAsync(id);
            if (actividad == null)
                return NotFound();

            // Verificar si tiene asistencias registradas
            if (await _context.Asistencias.AnyAsync(a => a.ActividadId == id))
            {
                TempData["Error"] = "No se puede eliminar la actividad porque tiene adultos mayores registrados.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrEmpty(actividad.ImagenRuta))
            {
                var ruta = Path.Combine(_env.WebRootPath, actividad.ImagenRuta.TrimStart('/'));
                if (System.IO.File.Exists(ruta))
                    System.IO.File.Delete(ruta);
            }

            _context.Actividades.Remove(actividad);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Actividad eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}