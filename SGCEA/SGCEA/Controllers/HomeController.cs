using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGCEA.Data;
using SGCEA.Models;

namespace SGCEA.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Página de inicio — tarjetas de actividades activas
        public async Task<IActionResult> Index()
        {
            var actividades = await _context.Actividades
                .Where(a => a.Activa)
                .OrderBy(a => a.Fecha)
                .ToListAsync();

            return View(actividades);
        }

        // Dashboard — estadísticas generales
        public async Task<IActionResult> Dashboard()
        {
            var modelo = new DashboardViewModel
            {
                TotalAdultos = await _context.AdultosMayores.CountAsync(),
                AdultosActivos = await _context.AdultosMayores.CountAsync(a => a.Activo),
                TotalActividades = await _context.Actividades.CountAsync(),
                ActividadesActivas = await _context.Actividades.CountAsync(a => a.Activa),
                TotalAsistencias = await _context.Asistencias.CountAsync(),
                ProximasActividades = await _context.Actividades
                    .Where(a => a.Activa && a.Fecha >= DateTime.Today)
                    .OrderBy(a => a.Fecha)
                    .ThenBy(a => a.Hora)
                    .Take(5)
                    .ToListAsync()
            };

            return View(modelo);
        }
    }
}