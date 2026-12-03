using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SGCEA.Models
{
    public class AsistenciaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Seleccione un adulto mayor.")]
        [Display(Name = "Adulto Mayor")]
        public int AdultoMayorId { get; set; }

        [Required(ErrorMessage = "Seleccione una actividad.")]
        [Display(Name = "Actividad")]
        public int ActividadId { get; set; }

        public SelectList? AdultosMayores { get; set; }
        public SelectList? Actividades { get; set; }
    }
}