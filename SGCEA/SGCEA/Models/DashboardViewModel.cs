namespace SGCEA.Models
{
    public class DashboardViewModel
    {
        public int TotalAdultos { get; set; }
        public int AdultosActivos { get; set; }
        public int TotalActividades { get; set; }
        public int ActividadesActivas { get; set; }
        public int TotalAsistencias { get; set; }
        public List<Actividad> ProximasActividades { get; set; } = new();
    }
}