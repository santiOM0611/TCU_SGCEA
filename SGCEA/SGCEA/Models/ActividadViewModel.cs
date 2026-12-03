using System.ComponentModel.DataAnnotations;

namespace SGCEA.Models
{
    public class ActividadViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [MaxLength(500, ErrorMessage = "La descripción no puede superar 500 caracteres")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "La hora es obligatoria")]
        [DataType(DataType.Time)]
        [Display(Name = "Hora")]
        public TimeSpan? Hora { get; set; }

        [Required(ErrorMessage = "El lugar es obligatorio")]
        [MaxLength(150, ErrorMessage = "El lugar no puede superar 150 caracteres")]
        [Display(Name = "Lugar")]
        public string Lugar { get; set; }

        [Required(ErrorMessage = "El instructor es obligatorio")]
        [MaxLength(100, ErrorMessage = "El instructor no puede superar 100 caracteres")]
        [Display(Name = "Instructor")]
        public string Instructor { get; set; }

        [Display(Name = "Imagen")]
        public IFormFile? Imagen { get; set; }

        public string? ImagenRuta { get; set; }

        [Display(Name = "Estado")]
        public bool Activa { get; set; } = true;
    }
}