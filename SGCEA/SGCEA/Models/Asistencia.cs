using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGCEA.Models
{
    public class Asistencia
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Adulto Mayor")]
        public int AdultoMayorId { get; set; }

        [ForeignKey("AdultoMayorId")]
        public AdultoMayor? AdultoMayor { get; set; }

        [Required]
        [Display(Name = "Actividad")]
        public int ActividadId { get; set; }

        [ForeignKey("ActividadId")]
        public Actividad? Actividad { get; set; }
    }
}